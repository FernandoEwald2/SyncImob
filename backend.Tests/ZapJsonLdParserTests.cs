using backend.Integracoes.Olx;
using backend.Models.Requests;

namespace backend.Tests
{
    public class ZapJsonLdParserTests
    {
        // Mesmo formato dos dados estruturados da página da imobiliária na ZAP Imóveis
        private const string ItemList = """
        {"@context":"https://schema.org","@type":"ItemList","numberOfItems":"2","itemListElement":[
          {"@type":"ListItem","position":1,"item":{"@type":"Product","@id":"2560056401",
            "name":"Apartamento para comprar com 78 m², 2 quartos, 2 banheiros, 2 vagas em  Praia do Morro, Guarapari",
            "url":"https://www.zapimoveis.com.br/imovel/venda-apartamento-2-quartos-praia-do-morro-guarapari-es-78m2-id-2560056401/?source=ranking",
            "image":["https://resizedimgs.zapimoveis.com.br/img/vr-listing/3e74/apartamento.webp?action=fit-in&dimension=614x297",
                     "https://resizedimgs.zapimoveis.com.br/img/vr-listing/742a/apartamento.webp?action=fit-in&dimension=614x297&seo=false"],
            "description":"Excelente apartamento.",
            "address":{"@type":"PostalAddress","streetAddress":"Avenida Oceânica","addressLocality":"Guarapari","addressRegion":"ES","addressCountry":"BR"},
            "floorSize":{"@type":"QuantitativeValue","value":78,"unitCode":"M2"},
            "offers":{"@type":"Offer","price":550000,"priceCurrency":"BRL"}}},
          {"@type":"ListItem","position":2,"item":{"@type":"Product","@id":"2871692782",
            "name":"Apartamento para alugar com 60 m², 2 quartos em Centro, Guarapari",
            "url":"https://www.zapimoveis.com.br/imovel/aluguel-apartamento-2-quartos-centro-guarapari-es-60m2-id-2871692782/",
            "image":["https://resizedimgs.zapimoveis.com.br/img/vr-listing/aaaa/apto.webp?action=fit-in&dimension=614x297"],
            "offers":{"@type":"Offer","price":1800,"priceCurrency":"BRL"}}}
        ]}
        """;

        private const string Detalhes = """
        [{"@context":"https://schema.org","@type":"Apartment","@id":"2560056401",
          "name":"Apartamento para comprar com 78 m², 2 quartos, 2 banheiros, 2 vagas em Praia do Morro, Guarapari",
          "url":"https://www.zapimoveis.com.br/imovel/venda-apartamento-2-quartos-praia-do-morro-guarapari-es-78m2-id-2560056401/",
          "numberOfBedrooms":"2","numberOfBathroomsTotal":"2","floorLevel":"6"}]
        """;

        [Fact]
        public void LeAnunciosDaListaDaImobiliaria()
        {
            var anuncios = ZapJsonLdParser.Extrair(ItemList);

            Assert.Equal(2, anuncios.Count);
            var apto = anuncios.Single(a => a.Codigo == "2560056401");
            Assert.Equal(550000m, apto.Preco);
            Assert.Equal("Venda", apto.TipoNegocio);
            Assert.Equal("Apartamento", apto.TipoImovel);
            Assert.Equal("Praia do Morro", apto.Bairro);
            Assert.Equal("Guarapari", apto.Cidade);
            Assert.Equal("ES", apto.Uf);
            Assert.Equal(78m, apto.AreaM2);
            Assert.Equal(2, apto.Vagas);
            Assert.Equal("https://www.zapimoveis.com.br/imovel/venda-apartamento-2-quartos-praia-do-morro-guarapari-es-78m2-id-2560056401/", apto.Url);

            var aluguel = anuncios.Single(a => a.Codigo == "2871692782");
            Assert.Equal("Aluguel", aluguel.TipoNegocio);
            Assert.Equal(1800m, aluguel.Preco);
        }

        [Fact]
        public void FotosViramJpgGrande_ParaAMeta()
        {
            var apto = ZapJsonLdParser.Extrair(ItemList).Single(a => a.Codigo == "2560056401");

            Assert.Equal(2, apto.Imagens.Count);
            Assert.Equal("https://resizedimgs.zapimoveis.com.br/img/vr-listing/3e74/apartamento.jpg?action=fit-in&dimension=1080x1080", apto.Imagens[0]);
        }

        [Fact]
        public void JuntaQuartosEBanheiros_DeOutroBlocoDaPagina()
        {
            var request = new ImportarNavegadorRequest
            {
                Origem = "https://www.zapimoveis.com.br/imobiliaria/94880/",
                Paginas = { new PaginaNavegador { Transacao = "venda", Jsons = { ItemList, Detalhes } } },
            };

            var apto = LeitorNavegador.Extrair(request).Single(a => a.Codigo == "2560056401");

            Assert.Equal(2, apto.Quartos);
            Assert.Equal(2, apto.Banheiros);
            Assert.Equal(550000m, apto.Preco);
        }

        [Fact]
        public void ImovelDeVendaQueTambemApareceNoAluguel_MantemOPrecoDeVenda()
        {
            const string paginaAluguel = """
            {"@type":"ItemList","itemListElement":[{"item":{"@type":"Product","@id":"2560056401","name":"Apartamento para comprar com 78 m² em Praia do Morro, Guarapari",
              "url":"https://www.zapimoveis.com.br/imovel/venda-apartamento-id-2560056401/","offers":{"price":4700}}}]}
            """;
            var request = new ImportarNavegadorRequest
            {
                Origem = "https://www.zapimoveis.com.br/imobiliaria/94880/",
                Paginas =
                {
                    new PaginaNavegador { Transacao = "venda", Jsons = { ItemList } },
                    new PaginaNavegador { Transacao = "aluguel", Jsons = { paginaAluguel } },
                },
            };

            var apto = LeitorNavegador.Extrair(request).Single(a => a.Codigo == "2560056401");

            Assert.Equal(550000m, apto.Preco);
            Assert.Equal("Venda", apto.TipoNegocio);
        }

        [Theory]
        [InlineData("https://www.zapimoveis.com.br/imobiliaria/94880/", true)]
        [InlineData("https://www.vivareal.com.br/imobiliaria/94880/", true)]
        [InlineData("https://es.olx.com.br/perfil/abc", true)]
        [InlineData("http://www.zapimoveis.com.br/imobiliaria/94880/", false)]
        [InlineData("https://zapimoveis.com.br.golpe.com/", false)]
        public void SoAceitaPaginasDosPortais(string url, bool esperado) =>
            Assert.Equal(esperado, LeitorNavegador.OrigemPermitida(url));
    }
}
