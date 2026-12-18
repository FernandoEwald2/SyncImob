using System.Net.Http.Headers;
using System.Text.Json;
using backend.Models;
using backend.Models.Responses;
using backend.Utils;

namespace backend.Integracoes.Meta
{
    public interface IMetaCatalogoClient
    {
        Task<CatalogoInfoResponse> ObterInfoAsync(Configuracao config, CancellationToken ct = default);
        Task<List<ProdutoCatalogoMeta>> ListarProdutosAsync(Configuracao config, CancellationToken ct = default);
        /// <summary>Envia operações em lotes de até 1000 itens. Retorna os handles dos lotes.</summary>
        Task<List<string>> EnviarLoteAsync(Configuracao config, IReadOnlyList<ItemLoteMeta> itens, CancellationToken ct = default);
        Task<StatusLoteMeta> VerificarLoteAsync(Configuracao config, string handle, CancellationToken ct = default);
    }

    /// <summary>
    /// Cliente da Graph API da Meta para o catálogo de produtos (Commerce Manager),
    /// que é o catálogo exibido no WhatsApp Business. Uso gratuito.
    /// Docs: https://developers.facebook.com/docs/marketing-api/catalog
    /// </summary>
    public class MetaCatalogoClient : IMetaCatalogoClient
    {
        public const string NomeHttpClient = "meta";
        private const int TamanhoLote = 1000;
        private const int MaxProdutosListagem = 5000;

        private readonly IHttpClientFactory _httpClientFactory;

        public MetaCatalogoClient(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<CatalogoInfoResponse> ObterInfoAsync(Configuracao config, CancellationToken ct = default)
        {
            var json = await GetAsync(config, $"{Base(config)}?fields=id,name,product_count", ct);
            return new CatalogoInfoResponse
            {
                Id = json.TryGetProperty("id", out var id) ? id.GetString() ?? "" : "",
                Nome = json.TryGetProperty("name", out var nome) ? nome.GetString() : null,
                QuantidadeProdutos = json.TryGetProperty("product_count", out var qtd) && qtd.ValueKind == JsonValueKind.Number
                    ? qtd.GetInt32()
                    : null,
            };
        }

        public async Task<List<ProdutoCatalogoMeta>> ListarProdutosAsync(Configuracao config, CancellationToken ct = default)
        {
            var produtos = new List<ProdutoCatalogoMeta>();
            string? url = $"{Base(config)}/products?fields=id,retailer_id,name,price,availability,image_url,url,review_status,visibility&limit=100";

            while (url != null && produtos.Count < MaxProdutosListagem)
            {
                var json = await GetAsync(config, url, ct);
                if (json.TryGetProperty("data", out var data))
                    produtos.AddRange(data.Deserialize<List<ProdutoCatalogoMeta>>() ?? new());

                url = json.TryGetProperty("paging", out var paging) && paging.TryGetProperty("next", out var next)
                    ? next.GetString()?.StartsWith("https://graph.facebook.com/") == true ? next.GetString() : null
                    : null;
            }

            return produtos;
        }

        public async Task<List<string>> EnviarLoteAsync(Configuracao config, IReadOnlyList<ItemLoteMeta> itens, CancellationToken ct = default)
        {
            var handles = new List<string>();
            var client = CriarClient(config);

            foreach (var parte in itens.Chunk(TamanhoLote))
            {
                // Formulário com "requests" em JSON, como na documentação da Meta. JSON enviado com
                // PostAsJsonAsync vai sem Content-Length (chunked) e a Graph API não lê o corpo:
                // responde "(#100) The parameter requests is required".
                using var corpo = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["item_type"] = "PRODUCT_ITEM",
                    ["allow_upsert"] = "true",
                    ["requests"] = JsonSerializer.Serialize(parte),
                });

                using var resposta = await client.PostAsync($"{Base(config)}/items_batch", corpo, ct);
                var json = await LerRespostaAsync(resposta, ct);

                if (json.TryGetProperty("handles", out var hs))
                    handles.AddRange(hs.EnumerateArray().Select(h => h.GetString()).OfType<string>());
            }

            return handles;
        }

        public async Task<StatusLoteMeta> VerificarLoteAsync(Configuracao config, string handle, CancellationToken ct = default)
        {
            var json = await GetAsync(config,
                $"{Base(config)}/check_batch_request_status?handle={Uri.EscapeDataString(handle)}&load_ids_of_invalid_requests=true", ct);

            var status = new StatusLoteMeta { Handle = handle };
            if (!json.TryGetProperty("data", out var data) || data.GetArrayLength() == 0) return status;

            var item = data[0];
            status.Status = item.TryGetProperty("status", out var s) ? s.GetString() ?? "" : "";
            status.TotalErros = item.TryGetProperty("errors_total_count", out var t) && t.ValueKind == JsonValueKind.Number ? t.GetInt32() : 0;
            status.Erros = LerErros(item, "errors");
            status.Avisos = LerErros(item, "warnings");
            return status;
        }

        private static List<ErroItemLoteMeta> LerErros(JsonElement item, string chave)
        {
            var lista = new List<ErroItemLoteMeta>();
            if (!item.TryGetProperty(chave, out var erros) || erros.ValueKind != JsonValueKind.Array) return lista;

            foreach (var e in erros.EnumerateArray())
            {
                lista.Add(new ErroItemLoteMeta
                {
                    RetailerId = e.TryGetProperty("id", out var id) ? id.ToString() : null,
                    Mensagem = e.TryGetProperty("message", out var m) ? m.GetString() ?? "" : e.ToString(),
                });
            }
            return lista;
        }

        private async Task<JsonElement> GetAsync(Configuracao config, string url, CancellationToken ct)
        {
            var client = CriarClient(config);
            using var resposta = await client.GetAsync(url, ct);
            return await LerRespostaAsync(resposta, ct);
        }

        private static async Task<JsonElement> LerRespostaAsync(HttpResponseMessage resposta, CancellationToken ct)
        {
            var texto = await resposta.Content.ReadAsStringAsync(ct);
            JsonElement json;
            try
            {
                json = JsonDocument.Parse(string.IsNullOrWhiteSpace(texto) ? "{}" : texto).RootElement.Clone();
            }
            catch (JsonException)
            {
                throw new RegraNegocioException($"Resposta inesperada da Meta (HTTP {(int)resposta.StatusCode}).");
            }

            if (json.TryGetProperty("error", out var erro))
            {
                var mensagem = erro.TryGetProperty("message", out var m) ? m.GetString() : "erro desconhecido";
                var codigo = erro.TryGetProperty("code", out var c) ? c.ToString() : "";
                var dica = codigo == "190" ? " Verifique se o token de acesso é válido e não expirou." : "";
                throw new RegraNegocioException($"Meta: {mensagem} (código {codigo}).{dica}");
            }

            if (!resposta.IsSuccessStatusCode)
                throw new RegraNegocioException($"Meta respondeu HTTP {(int)resposta.StatusCode}.");

            return json;
        }

        private HttpClient CriarClient(Configuracao config)
        {
            if (string.IsNullOrWhiteSpace(config.MetaAccessToken) || string.IsNullOrWhiteSpace(config.MetaCatalogoId))
                throw new RegraNegocioException("Configure o ID do catálogo e o token de acesso da Meta antes de continuar.");

            var client = _httpClientFactory.CreateClient(NomeHttpClient);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", config.MetaAccessToken);
            return client;
        }

        private static string Base(Configuracao config) =>
            $"https://graph.facebook.com/{config.MetaApiVersao}/{Uri.EscapeDataString(config.MetaCatalogoId ?? "")}";
    }
}
