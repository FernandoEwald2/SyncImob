using System.Text.Json;
using System.Text.RegularExpressions;
using backend.Utils;

namespace backend.Integracoes.Olx
{
    /// <summary>
    /// Lê os anúncios dos dados estruturados (JSON-LD do schema.org) que a ZAP Imóveis e o
    /// Viva Real publicam nas páginas da imobiliária. Os anúncios são os mesmos do Canal Pro.
    ///
    /// O mesmo anúncio aparece em pedaços diferentes do JSON (um "Product" com preço e um
    /// "Apartment"/"House" com quartos e banheiros). Os pedaços são juntados pelo "@id".
    /// </summary>
    public static partial class ZapJsonLdParser
    {
        /// <param name="json">Conteúdo de um script application/ld+json.</param>
        /// <param name="transacao">"venda" ou "aluguel", conforme o filtro da página lida (opcional).</param>
        public static List<AnuncioOlx> Extrair(string json, string? transacao = null)
        {
            var anuncios = new Dictionary<string, AnuncioOlx>();
            try
            {
                using var doc = JsonDocument.Parse(json);
                Percorrer(doc.RootElement, anuncios, transacao, 0);
            }
            catch (JsonException)
            {
                // Script que não é JSON válido: ignora
            }
            return anuncios.Values.Where(a => !string.IsNullOrWhiteSpace(a.Titulo)).ToList();
        }

        private static void Percorrer(JsonElement elemento, Dictionary<string, AnuncioOlx> anuncios, string? transacao, int profundidade)
        {
            if (profundidade > 30) return;

            if (elemento.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in elemento.EnumerateArray())
                    Percorrer(item, anuncios, transacao, profundidade + 1);
                return;
            }
            if (elemento.ValueKind != JsonValueKind.Object) return;

            var anuncio = TentarLerAnuncio(elemento, transacao);
            if (anuncio != null)
            {
                if (anuncios.TryGetValue(anuncio.Codigo, out var existente))
                    existente.Completar(anuncio);
                else
                    anuncios[anuncio.Codigo] = anuncio;
                return;
            }

            foreach (var prop in elemento.EnumerateObject())
                Percorrer(prop.Value, anuncios, transacao, profundidade + 1);
        }

        private static AnuncioOlx? TentarLerAnuncio(JsonElement obj, string? transacao)
        {
            var codigo = Texto(obj, "@id");
            var url = Texto(obj, "url");
            if (codigo == null || !codigo.All(char.IsDigit) || url == null || !url.Contains("/imovel/")) return null;

            var nome = EspacosRepetidos().Replace(Texto(obj, "name") ?? string.Empty, " ").Trim();
            var anuncio = new AnuncioOlx
            {
                Codigo = codigo,
                Titulo = nome.Trim(),
                Descricao = Texto(obj, "description")?.Trim(),
                Url = url.Split('?')[0],
                TipoNegocio = TipoNegocio(transacao, url),
                TipoImovel = TipoImovel(nome),
                Quartos = ConversorValores.ParaInteiro(Texto(obj, "numberOfBedrooms") ?? Texto(obj, "numberOfRooms")),
                Banheiros = ConversorValores.ParaInteiro(Texto(obj, "numberOfBathroomsTotal")),
                Vagas = Vagas(nome),
                Imagens = Imagens(obj),
            };

            if (obj.TryGetProperty("offers", out var oferta) && oferta.ValueKind == JsonValueKind.Object)
                anuncio.Preco = ConversorValores.ParaDecimal(Texto(oferta, "price"));

            if (obj.TryGetProperty("floorSize", out var area) && area.ValueKind == JsonValueKind.Object)
                anuncio.AreaM2 = ConversorValores.ParaDecimal(Texto(area, "value"));

            if (obj.TryGetProperty("address", out var endereco) && endereco.ValueKind == JsonValueKind.Object)
            {
                anuncio.Cidade = Texto(endereco, "addressLocality");
                var uf = Texto(endereco, "addressRegion");
                anuncio.Uf = uf is { Length: 2 } ? uf.ToUpperInvariant() : null;
            }

            // O nome termina com "em {Bairro}, {Cidade}"
            var local = BairroCidade().Match(nome);
            if (local.Success)
            {
                anuncio.Bairro = local.Groups[1].Value.Trim();
                anuncio.Cidade ??= local.Groups[2].Value.Trim();
            }

            return anuncio;
        }

        /// <summary>
        /// A ZAP serve as fotos em .webp pequenas. A Meta exige JPEG/PNG, então pede a mesma
        /// foto em .jpg e maior (o servidor de imagens da ZAP converte pela extensão).
        /// </summary>
        public static string ParaJpgGrande(string url)
        {
            var m = ImagemZap().Match(url);
            return m.Success ? $"{m.Groups[1].Value}.jpg?action=fit-in&dimension=1080x1080" : url;
        }

        private static List<string> Imagens(JsonElement obj)
        {
            var imagens = new List<string>();
            if (!obj.TryGetProperty("image", out var lista)) return imagens;

            IEnumerable<JsonElement> itens = lista.ValueKind == JsonValueKind.Array ? lista.EnumerateArray() : new[] { lista };
            foreach (var img in itens)
            {
                var url = img.ValueKind switch
                {
                    JsonValueKind.String => img.GetString(),
                    JsonValueKind.Object => Texto(img, "url") ?? Texto(img, "contentUrl"),
                    _ => null
                };
                if (string.IsNullOrWhiteSpace(url) || !url.StartsWith("https://")) continue;
                url = ParaJpgGrande(url);
                if (!imagens.Contains(url)) imagens.Add(url);
            }
            return imagens;
        }

        private static string? TipoNegocio(string? transacao, string url)
        {
            var t = transacao?.ToLowerInvariant();
            if (t == "aluguel") return "Aluguel";
            if (t == "venda") return "Venda";

            var slug = url.Split("/imovel/").LastOrDefault() ?? string.Empty;
            if (slug.StartsWith("aluguel")) return "Aluguel";
            if (slug.StartsWith("venda")) return "Venda";
            return null;
        }

        /// <summary>Ex.: "Lote/Terreno para comprar com 420 m²..." → "Lote/Terreno".</summary>
        private static string? TipoImovel(string nome)
        {
            var i = nome.IndexOf(" para ", StringComparison.OrdinalIgnoreCase);
            return i > 0 ? nome[..i].Trim() : null;
        }

        private static int? Vagas(string nome)
        {
            var m = VagasNoNome().Match(nome);
            return m.Success ? int.Parse(m.Groups[1].Value) : null;
        }

        private static string? Texto(JsonElement obj, string chave)
        {
            if (!obj.TryGetProperty(chave, out var v)) return null;
            return v.ValueKind switch
            {
                JsonValueKind.String => string.IsNullOrWhiteSpace(v.GetString()) ? null : v.GetString(),
                JsonValueKind.Number => v.GetRawText(),
                _ => null
            };
        }

        [GeneratedRegex(@"\s{2,}")]
        private static partial Regex EspacosRepetidos();

        [GeneratedRegex(@"\sem\s+([^,]+),\s*([^,]+)$")]
        private static partial Regex BairroCidade();

        [GeneratedRegex(@"(\d+)\s+vagas?\b", RegexOptions.IgnoreCase)]
        private static partial Regex VagasNoNome();

        [GeneratedRegex(@"^(https://resizedimgs\.[a-z.]+/img/[^?]+?)\.(?:webp|jpe?g|png)(?:\?.*)?$", RegexOptions.IgnoreCase)]
        private static partial Regex ImagemZap();
    }
}
