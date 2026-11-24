using System.Xml.Linq;
using backend.Utils;

namespace backend.Integracoes.Olx
{
    /// <summary>
    /// Lê um feed XML no padrão VRSync — o formato usado pelo Canal Pro
    /// (Grupo OLX / ZAP / Viva Real) e exportado pela maioria dos CRMs imobiliários.
    /// O namespace do XML é ignorado para aceitar variações do padrão.
    /// </summary>
    public static class VrSyncFeedParser
    {
        public static List<AnuncioOlx> Parse(string xml)
        {
            var doc = XDocument.Parse(xml);
            var anuncios = new List<AnuncioOlx>();

            foreach (var listing in doc.Descendants().Where(e => e.Name.LocalName == "Listing"))
            {
                var codigo = Texto(listing, "ListingID");
                if (string.IsNullOrWhiteSpace(codigo)) continue;

                var details = Filho(listing, "Details");
                var location = Filho(listing, "Location");
                var transacao = Texto(listing, "TransactionType") ?? string.Empty;

                var precoVenda = ConversorValores.ParaDecimal(Texto(details, "ListPrice"));
                var precoAluguel = ConversorValores.ParaDecimal(Texto(details, "RentalPrice"));
                var ehAluguel = transacao.Contains("Rent", StringComparison.OrdinalIgnoreCase) && !precoVenda.HasValue;

                var anuncio = new AnuncioOlx
                {
                    Codigo = codigo.Trim(),
                    Titulo = (Texto(listing, "Title") ?? $"Imóvel {codigo}").Trim(),
                    Descricao = Texto(details, "Description")?.Trim(),
                    Url = Texto(listing, "DetailViewUrl") ?? string.Empty,
                    TipoNegocio = ehAluguel ? "Aluguel" : "Venda",
                    Preco = ehAluguel ? precoAluguel : (precoVenda ?? precoAluguel),
                    TipoImovel = TraduzirTipo(Texto(details, "PropertyType")),
                    Quartos = ConversorValores.ParaInteiro(Texto(details, "Bedrooms")),
                    Banheiros = ConversorValores.ParaInteiro(Texto(details, "Bathrooms")),
                    Vagas = ConversorValores.ParaInteiro(Texto(details, "Garage")),
                    AreaM2 = ConversorValores.ParaDecimal(Texto(details, "LivingArea") ?? Texto(details, "LotArea")),
                    Cidade = Texto(location, "City"),
                    Bairro = Texto(location, "Neighborhood"),
                    Uf = Filho(location, "State")?.Attribute("abbreviation")?.Value ?? Texto(location, "State"),
                };

                var media = Filho(listing, "Media");
                if (media != null)
                {
                    anuncio.Imagens = media.Elements()
                        .Where(i => i.Name.LocalName == "Item" &&
                                    (i.Attribute("medium")?.Value ?? "image").Equals("image", StringComparison.OrdinalIgnoreCase))
                        .OrderByDescending(i => i.Attribute("primary")?.Value == "true")
                        .Select(i => i.Value.Trim())
                        .Where(u => u.StartsWith("http"))
                        .Distinct()
                        .ToList();
                }

                if (anuncio.Uf is { Length: > 2 }) anuncio.Uf = null;
                anuncios.Add(anuncio);
            }

            return anuncios;
        }

        private static string? TraduzirTipo(string? tipo)
        {
            if (string.IsNullOrWhiteSpace(tipo)) return null;
            // Ex.: "Residential / Apartment"
            var t = tipo.ToLowerInvariant();
            if (t.Contains("apartment") || t.Contains("flat")) return "Apartamento";
            if (t.Contains("condo")) return "Casa de condomínio";
            if (t.Contains("home") || t.Contains("house")) return "Casa";
            if (t.Contains("land") || t.Contains("lot")) return "Terreno";
            if (t.Contains("commercial") || t.Contains("office")) return "Comercial";
            if (t.Contains("farm") || t.Contains("ranch")) return "Rural";
            return tipo;
        }

        private static XElement? Filho(XElement? pai, string nome) =>
            pai?.Elements().FirstOrDefault(e => e.Name.LocalName == nome);

        private static string? Texto(XElement? pai, string nome)
        {
            var valor = Filho(pai, nome)?.Value;
            return string.IsNullOrWhiteSpace(valor) ? null : valor;
        }
    }
}
