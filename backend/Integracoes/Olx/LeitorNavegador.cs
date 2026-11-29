using backend.Models.Requests;

namespace backend.Integracoes.Olx
{
    /// <summary>
    /// Junta os anúncios enviados pelo botão do navegador (várias páginas, vários blocos de JSON).
    /// </summary>
    public static class LeitorNavegador
    {
        private static readonly string[] Dominios = { "zapimoveis.com.br", "vivareal.com.br", "olx.com.br" };

        public static bool OrigemPermitida(string? url) =>
            Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
            uri.Scheme == Uri.UriSchemeHttps &&
            Dominios.Any(d => uri.Host == d || uri.Host.EndsWith("." + d));

        public static List<AnuncioOlx> Extrair(ImportarNavegadorRequest request)
        {
            var anuncios = new Dictionary<string, AnuncioOlx>();

            // As páginas de venda vêm antes das de aluguel: o primeiro preço lido prevalece
            foreach (var pagina in request.Paginas)
            {
                foreach (var json in pagina.Jsons)
                {
                    var lidos = ZapJsonLdParser.Extrair(json, pagina.Transacao);
                    if (lidos.Count == 0) lidos = OlxPaginaParser.ExtrairDeJson(json);

                    foreach (var a in lidos)
                    {
                        if (anuncios.TryGetValue(a.Codigo, out var existente))
                            existente.Completar(a);
                        else
                            anuncios[a.Codigo] = a;
                    }
                }
            }

            return anuncios.Values.ToList();
        }
    }
}
