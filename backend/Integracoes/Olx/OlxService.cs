using System.Net;
using backend.Models;
using backend.Utils;

namespace backend.Integracoes.Olx
{
    public interface IOlxService
    {
        /// <summary>Lê todos os anúncios da fonte configurada (página da OLX ou feed XML).</summary>
        Task<List<AnuncioOlx>> ObterAnunciosAsync(Configuracao config, CancellationToken ct = default);

        /// <summary>Lê um único anúncio a partir da URL dele na OLX.</summary>
        Task<AnuncioOlx> ObterAnuncioPorUrlAsync(string url, CancellationToken ct = default);
    }

    /// <summary>
    /// Acesso HTTP à OLX. Faz pausas entre as requisições para não sobrecarregar o site.
    /// </summary>
    public class OlxService : IOlxService
    {
        public const string NomeHttpClient = "olx";
        private static readonly TimeSpan PausaEntrePaginas = TimeSpan.FromMilliseconds(1500);
        private static readonly TimeSpan PausaEntreAnuncios = TimeSpan.FromMilliseconds(1000);

        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<OlxService> _logger;

        public OlxService(IHttpClientFactory httpClientFactory, ILogger<OlxService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public async Task<List<AnuncioOlx>> ObterAnunciosAsync(Configuracao config, CancellationToken ct = default)
        {
            return config.TipoFonte switch
            {
                TipoFonteOlx.FeedXml => await LerFeedXmlAsync(config, ct),
                TipoFonteOlx.Navegador => throw new RegraNegocioException(
                    "A fonte configurada é o botão no navegador: abra a página da imobiliária na ZAP Imóveis e clique no favorito \"Enviar ao painel\"."),
                _ => await LerPaginaOlxAsync(config, ct)
            };
        }

        public async Task<AnuncioOlx> ObterAnuncioPorUrlAsync(string url, CancellationToken ct = default)
        {
            ValidarUrlOlx(url);
            var html = await BaixarAsync(url, ct);
            var anuncios = OlxPaginaParser.ExtrairAnuncios(html);
            var codigoUrl = OlxPaginaParser.CodigoDaUrl(url);

            var anuncio = anuncios.FirstOrDefault(a => a.Codigo == codigoUrl)
                          ?? anuncios.OrderByDescending(a => (a.Descricao?.Length ?? 0) + a.Imagens.Count * 100).FirstOrDefault();

            if (anuncio == null)
                throw new RegraNegocioException("Não foi possível ler os dados do anúncio nessa página da OLX.");

            if (string.IsNullOrWhiteSpace(anuncio.Url)) anuncio.Url = url;
            return anuncio;
        }

        private async Task<List<AnuncioOlx>> LerFeedXmlAsync(Configuracao config, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(config.FeedXmlUrl))
                throw new RegraNegocioException("Informe a URL do feed XML nas configurações.");

            var xml = await BaixarAsync(config.FeedXmlUrl, ct);
            try
            {
                return VrSyncFeedParser.Parse(xml);
            }
            catch (System.Xml.XmlException ex)
            {
                throw new RegraNegocioException($"O feed XML é inválido: {ex.Message}");
            }
        }

        private async Task<List<AnuncioOlx>> LerPaginaOlxAsync(Configuracao config, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(config.OlxUrl))
                throw new RegraNegocioException("Informe a URL do perfil/busca da OLX nas configurações.");
            ValidarUrlOlx(config.OlxUrl);

            var anuncios = new Dictionary<string, AnuncioOlx>();

            for (var pagina = 1; pagina <= Math.Max(1, config.MaxPaginas); pagina++)
            {
                if (pagina > 1) await Task.Delay(PausaEntrePaginas, ct);

                var url = UrlDaPagina(config.OlxUrl, pagina);
                var html = await BaixarAsync(url, ct);
                var encontrados = OlxPaginaParser.ExtrairAnuncios(html);
                var novos = 0;

                foreach (var a in encontrados)
                {
                    if (anuncios.TryGetValue(a.Codigo, out var existente))
                        existente.Completar(a);
                    else
                    {
                        anuncios[a.Codigo] = a;
                        novos++;
                    }
                }

                _logger.LogInformation("OLX página {Pagina}: {Encontrados} anúncios ({Novos} novos)", pagina, encontrados.Count, novos);
                if (novos == 0) break;
            }

            if (config.BuscarDetalhes)
                await CompletarDetalhesAsync(anuncios.Values, ct);

            return anuncios.Values.ToList();
        }

        /// <summary>
        /// A listagem traz só o resumo do anúncio. Abre cada anúncio para pegar descrição e todas as fotos.
        /// </summary>
        private async Task CompletarDetalhesAsync(IEnumerable<AnuncioOlx> anuncios, CancellationToken ct)
        {
            foreach (var anuncio in anuncios)
            {
                if (!EhUrlOlx(anuncio.Url)) continue;
                if (!string.IsNullOrWhiteSpace(anuncio.Descricao) && anuncio.Imagens.Count > 1) continue;

                try
                {
                    await Task.Delay(PausaEntreAnuncios, ct);
                    var html = await BaixarAsync(anuncio.Url, ct);
                    var detalhe = OlxPaginaParser.ExtrairAnuncios(html).FirstOrDefault(a => a.Codigo == anuncio.Codigo);
                    if (detalhe == null) continue;

                    // Os dados da página do anúncio são mais completos
                    if (!string.IsNullOrWhiteSpace(detalhe.Descricao)) anuncio.Descricao = detalhe.Descricao;
                    anuncio.Completar(detalhe);
                }
                catch (OperationCanceledException) { throw; }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Não foi possível ler os detalhes do anúncio {Codigo}", anuncio.Codigo);
                }
            }
        }

        private async Task<string> BaixarAsync(string url, CancellationToken ct)
        {
            var client = _httpClientFactory.CreateClient(NomeHttpClient);
            using var resposta = await client.GetAsync(url, ct);

            if (resposta.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.TooManyRequests)
                throw new RegraNegocioException(
                    $"A OLX bloqueou a leitura automática ({(int)resposta.StatusCode}). " +
                    "Aguarde alguns minutos e tente de novo, reduza o número de páginas, " +
                    "ou use a opção de feed XML do Canal Pro.");

            if (!resposta.IsSuccessStatusCode)
                throw new RegraNegocioException($"Erro ao acessar {url}: HTTP {(int)resposta.StatusCode}.");

            return await resposta.Content.ReadAsStringAsync(ct);
        }

        /// <summary>Adiciona/substitui o parâmetro de página "o" usado pela OLX.</summary>
        public static string UrlDaPagina(string url, int pagina)
        {
            if (pagina <= 1) return url;

            var builder = new UriBuilder(url);
            var parametros = System.Web.HttpUtility.ParseQueryString(builder.Query);
            parametros["o"] = pagina.ToString();
            builder.Query = parametros.ToString();
            return builder.Uri.ToString();
        }

        public static bool EhUrlOlx(string? url) =>
            Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
            uri.Scheme == Uri.UriSchemeHttps &&
            (uri.Host == "olx.com.br" || uri.Host.EndsWith(".olx.com.br"));

        private static void ValidarUrlOlx(string url)
        {
            if (!EhUrlOlx(url))
            {
                throw new RegraNegocioException("A URL precisa ser um endereço https da OLX (olx.com.br).");
            }
        }
    }
}
