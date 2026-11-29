using System.Text.Json;
using System.Text.RegularExpressions;
using AngleSharp.Html.Parser;
using backend.Utils;

namespace backend.Integracoes.Olx
{
    /// <summary>
    /// Extrai anúncios do HTML das páginas públicas da OLX.
    ///
    /// A OLX embute os dados dos anúncios como JSON dentro da página
    /// (script "__NEXT_DATA__" nas listagens e "initial-data" na página do anúncio).
    /// Em vez de depender de um caminho fixo nesse JSON (que muda com frequência),
    /// o parser percorre todo o JSON procurando objetos com cara de anúncio:
    /// possuem um código (listId) e um título (subject/title).
    /// </summary>
    public static partial class OlxPaginaParser
    {
        private static readonly string[] ChavesCodigo = { "listId", "listID", "list_id", "adId" };
        private static readonly string[] ChavesTitulo = { "subject", "title" };

        public static List<AnuncioOlx> ExtrairAnuncios(string html)
        {
            var anuncios = new Dictionary<string, AnuncioOlx>();

            foreach (var json in ExtrairJsonsEmbutidos(html))
            {
                try
                {
                    using var doc = JsonDocument.Parse(json);
                    Percorrer(doc.RootElement, anuncios, 0);
                }
                catch (JsonException)
                {
                    // Script que não é JSON válido: ignora
                }
            }

            return anuncios.Values.Where(a => !string.IsNullOrWhiteSpace(a.Titulo)).ToList();
        }

        /// <summary>
        /// Extrai anúncios de um JSON já separado da página (ex.: o "__NEXT_DATA__" enviado pelo navegador).
        /// </summary>
        public static List<AnuncioOlx> ExtrairDeJson(string json)
        {
            var anuncios = new Dictionary<string, AnuncioOlx>();
            try
            {
                using var doc = JsonDocument.Parse(json);
                Percorrer(doc.RootElement, anuncios, 0);
            }
            catch (JsonException)
            {
                // Não é JSON válido: ignora
            }
            return anuncios.Values.Where(a => !string.IsNullOrWhiteSpace(a.Titulo)).ToList();
        }

        /// <summary>
        /// Extrai o código do anúncio a partir da URL (a OLX termina as URLs com "-{codigo}").
        /// </summary>
        public static string? CodigoDaUrl(string url)
        {
            var m = CodigoNaUrl().Match(url.Split('?')[0]);
            return m.Success ? m.Groups[1].Value : null;
        }

        private static IEnumerable<string> ExtrairJsonsEmbutidos(string html)
        {
            var parser = new HtmlParser();
            var documento = parser.ParseDocument(html);

            var nextData = documento.QuerySelector("script#__NEXT_DATA__");
            if (nextData != null && !string.IsNullOrWhiteSpace(nextData.TextContent))
                yield return nextData.TextContent;

            foreach (var elemento in documento.QuerySelectorAll("[data-json]"))
            {
                var valor = elemento.GetAttribute("data-json");
                if (!string.IsNullOrWhiteSpace(valor))
                    yield return valor;
            }

            foreach (var script in documento.QuerySelectorAll("script[type='application/json']"))
            {
                if (script.Id != "__NEXT_DATA__" && !string.IsNullOrWhiteSpace(script.TextContent))
                    yield return script.TextContent;
            }
        }

        private static void Percorrer(JsonElement elemento, Dictionary<string, AnuncioOlx> anuncios, int profundidade)
        {
            if (profundidade > 40) return;

            switch (elemento.ValueKind)
            {
                case JsonValueKind.Object:
                    var anuncio = TentarLerAnuncio(elemento);
                    if (anuncio != null)
                    {
                        if (anuncios.TryGetValue(anuncio.Codigo, out var existente))
                            existente.Completar(anuncio);
                        else
                            anuncios[anuncio.Codigo] = anuncio;
                    }

                    foreach (var prop in elemento.EnumerateObject())
                        Percorrer(prop.Value, anuncios, profundidade + 1);
                    break;

                case JsonValueKind.Array:
                    foreach (var item in elemento.EnumerateArray())
                        Percorrer(item, anuncios, profundidade + 1);
                    break;
            }
        }

        private static AnuncioOlx? TentarLerAnuncio(JsonElement obj)
        {
            var codigo = LerTexto(obj, ChavesCodigo);
            var titulo = LerTexto(obj, ChavesTitulo);
            if (string.IsNullOrWhiteSpace(codigo) || string.IsNullOrWhiteSpace(titulo)) return null;
            if (!codigo.All(char.IsDigit)) return null;

            var anuncio = new AnuncioOlx
            {
                Codigo = codigo,
                Titulo = titulo.Trim(),
                Descricao = LerTexto(obj, "body", "description")?.Trim(),
                Url = LerTexto(obj, "url", "friendlyUrl", "adUrl") ?? string.Empty,
                Preco = LerPreco(obj),
            };

            LerLocalizacao(obj, anuncio);
            LerPropriedades(obj, anuncio);
            anuncio.Imagens = LerImagens(obj);

            var categoria = LerTexto(obj, "category", "categoryName", "listingCategoryName");
            anuncio.TipoNegocio ??= DeduzirTipoNegocio(categoria, anuncio.Url);
            if (anuncio.TipoImovel == null && categoria != null && !categoria.All(char.IsDigit))
                anuncio.TipoImovel = categoria;

            return anuncio;
        }

        private static decimal? LerPreco(JsonElement obj)
        {
            foreach (var chave in new[] { "priceValue", "price" })
            {
                if (!obj.TryGetProperty(chave, out var valor)) continue;
                switch (valor.ValueKind)
                {
                    case JsonValueKind.Number:
                        return valor.GetDecimal();
                    case JsonValueKind.String:
                        var preco = ConversorValores.ParaDecimal(valor.GetString());
                        if (preco.HasValue) return preco;
                        break;
                    case JsonValueKind.Object:
                        var interno = LerTexto(valor, "value", "amount");
                        if (interno != null) return ConversorValores.ParaDecimal(interno);
                        break;
                }
            }
            return null;
        }

        private static void LerLocalizacao(JsonElement obj, AnuncioOlx anuncio)
        {
            foreach (var chave in new[] { "locationDetails", "location", "locationProperties" })
            {
                if (!obj.TryGetProperty(chave, out var loc)) continue;

                if (loc.ValueKind == JsonValueKind.Object)
                {
                    anuncio.Cidade ??= LerTexto(loc, "municipality", "city");
                    anuncio.Bairro ??= LerTexto(loc, "neighbourhood", "neighborhood", "zone");
                    anuncio.Uf ??= LerTexto(loc, "uf", "state")?.ToUpperInvariant();
                }
                else if (loc.ValueKind == JsonValueKind.String)
                {
                    // Ex.: "São Paulo, Vila Mariana" ou "Vila Mariana, São Paulo - SP"
                    var texto = loc.GetString() ?? string.Empty;
                    var partes = texto.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                    if (partes.Length >= 2)
                    {
                        var ufMatch = UfNoFinal().Match(texto);
                        if (ufMatch.Success)
                        {
                            anuncio.Uf ??= ufMatch.Groups[1].Value;
                            anuncio.Bairro ??= partes[0];
                            anuncio.Cidade ??= UfNoFinal().Replace(partes[1], "").Trim();
                        }
                        else
                        {
                            anuncio.Cidade ??= partes[0];
                            anuncio.Bairro ??= partes[1];
                        }
                    }
                }
            }
        }

        private static void LerPropriedades(JsonElement obj, AnuncioOlx anuncio)
        {
            if (!obj.TryGetProperty("properties", out var props) || props.ValueKind != JsonValueKind.Array)
                return;

            foreach (var p in props.EnumerateArray())
            {
                if (p.ValueKind != JsonValueKind.Object) continue;
                var nome = (LerTexto(p, "name") ?? string.Empty).ToLowerInvariant();
                var rotulo = (LerTexto(p, "label") ?? string.Empty).ToLowerInvariant();
                var valor = LerTexto(p, "value");
                if (valor == null) continue;

                bool E(params string[] termos) => termos.Any(t => nome == t || rotulo.Contains(t));

                if (E("rooms", "quartos")) anuncio.Quartos ??= ConversorValores.ParaInteiro(valor);
                else if (E("bathrooms", "banheiros")) anuncio.Banheiros ??= ConversorValores.ParaInteiro(valor);
                else if (E("garage_spaces", "vagas")) anuncio.Vagas ??= ConversorValores.ParaInteiro(valor);
                else if (E("size", "área", "area")) anuncio.AreaM2 ??= ConversorValores.ParaDecimal(valor);
                else if (E("real_estate_type", "tipo")) anuncio.TipoImovel ??= valor;
                else if (E("category", "categoria")) anuncio.TipoNegocio ??= DeduzirTipoNegocio(valor, null);
            }
        }

        private static List<string> LerImagens(JsonElement obj)
        {
            var imagens = new List<string>();

            foreach (var chave in new[] { "images", "pictures", "photos" })
            {
                if (!obj.TryGetProperty(chave, out var lista) || lista.ValueKind != JsonValueKind.Array) continue;
                foreach (var img in lista.EnumerateArray())
                {
                    var url = img.ValueKind switch
                    {
                        JsonValueKind.String => img.GetString(),
                        JsonValueKind.Object => LerTexto(img, "original", "originalImage", "url", "src", "originalWebp"),
                        _ => null
                    };
                    if (!string.IsNullOrWhiteSpace(url) && url.StartsWith("http") && !imagens.Contains(url))
                        imagens.Add(url);
                }
            }

            if (imagens.Count == 0)
            {
                var thumb = LerTexto(obj, "thumbnail", "image");
                if (!string.IsNullOrWhiteSpace(thumb) && thumb.StartsWith("http")) imagens.Add(thumb);
            }

            return imagens;
        }

        private static string? DeduzirTipoNegocio(string? texto, string? url)
        {
            var t = $"{texto} {url}".ToLowerInvariant();
            if (t.Contains("aluguel") || t.Contains("alugar") || t.Contains("rent")) return "Aluguel";
            if (t.Contains("venda") || t.Contains("vender") || t.Contains("sale")) return "Venda";
            return null;
        }

        private static string? LerTexto(JsonElement obj, params string[] chaves)
        {
            foreach (var chave in chaves)
            {
                if (!obj.TryGetProperty(chave, out var v)) continue;
                switch (v.ValueKind)
                {
                    case JsonValueKind.String:
                        var s = v.GetString();
                        if (!string.IsNullOrWhiteSpace(s)) return s;
                        break;
                    case JsonValueKind.Number:
                        return v.GetRawText();
                }
            }
            return null;
        }

        [GeneratedRegex(@"-(\d{6,})/?$")]
        private static partial Regex CodigoNaUrl();

        [GeneratedRegex(@"-\s*([A-Z]{2})\s*$")]
        private static partial Regex UfNoFinal();
    }
}
