using backend.Integracoes.Olx;

namespace backend.Tests
{
    public class OlxPaginaParserTests
    {
        private const string PaginaListagem = """
            <html><body>
            <script id="__NEXT_DATA__" type="application/json">
            {"props":{"pageProps":{"ads":[
              {"listId":1234567890,"subject":"Apartamento 2 quartos Vila Mariana","price":"R$ 650.000",
               "url":"https://sp.olx.com.br/sao-paulo-e-regiao/imoveis/apartamento-1234567890",
               "location":"São Paulo, Vila Mariana",
               "images":[{"original":"https://img.olx.com.br/images/1.jpg"},{"original":"https://img.olx.com.br/images/2.jpg"}],
               "properties":[{"name":"rooms","label":"Quartos","value":"2"},{"name":"size","label":"Área","value":"68m²"},
                             {"name":"garage_spaces","label":"Vagas","value":"1"},{"name":"category","label":"Categoria","value":"Apartamentos para venda"}]},
              {"listId":"9876543210","subject":"Casa para alugar","price":"R$ 2.500",
               "url":"https://sp.olx.com.br/imoveis/aluguel/casa-9876543210",
               "locationDetails":{"municipality":"Santos","neighbourhood":"Gonzaga","uf":"SP"}},
              {"listId":1234567890,"subject":"Apartamento 2 quartos Vila Mariana","body":"Descrição completa"}
            ]}}}
            </script></body></html>
            """;

        [Fact]
        public void ExtrairAnuncios_LeListagemNextData()
        {
            var anuncios = OlxPaginaParser.ExtrairAnuncios(PaginaListagem);

            Assert.Equal(2, anuncios.Count);

            var apto = anuncios.Single(a => a.Codigo == "1234567890");
            Assert.Equal(650000m, apto.Preco);
            Assert.Equal("São Paulo", apto.Cidade);
            Assert.Equal("Vila Mariana", apto.Bairro);
            Assert.Equal(2, apto.Quartos);
            Assert.Equal(1, apto.Vagas);
            Assert.Equal(68m, apto.AreaM2);
            Assert.Equal(2, apto.Imagens.Count);
            Assert.Equal("Venda", apto.TipoNegocio);
            Assert.Equal("Descrição completa", apto.Descricao); // mesclado do objeto duplicado

            var casa = anuncios.Single(a => a.Codigo == "9876543210");
            Assert.Equal("Aluguel", casa.TipoNegocio);
            Assert.Equal("Santos", casa.Cidade);
            Assert.Equal("SP", casa.Uf);
        }

        [Fact]
        public void ExtrairAnuncios_LePaginaDoAnuncioComDataJson()
        {
            var json = System.Net.WebUtility.HtmlEncode(
                """{"ad":{"listId":555666777,"subject":"Terreno 300m²","body":"Ótimo terreno","priceValue":"R$ 120.000","images":[{"original":"https://img.olx.com.br/t.jpg"}],"location":{"municipality":"Campinas","neighbourhood":"Centro","uf":"SP"}}}""");
            var html = $"<html><body><script id=\"initial-data\" data-json=\"{json}\"></script></body></html>";

            var anuncio = Assert.Single(OlxPaginaParser.ExtrairAnuncios(html));
            Assert.Equal("555666777", anuncio.Codigo);
            Assert.Equal("Ótimo terreno", anuncio.Descricao);
            Assert.Equal(120000m, anuncio.Preco);
            Assert.Equal("Campinas", anuncio.Cidade);
        }

        [Theory]
        [InlineData("https://sp.olx.com.br/imoveis/apartamento-1234567890", "1234567890")]
        [InlineData("https://sp.olx.com.br/imoveis/apartamento-1234567890?lis=home", "1234567890")]
        [InlineData("https://www.olx.com.br/imoveis", null)]
        public void CodigoDaUrl(string url, string? esperado)
        {
            Assert.Equal(esperado, OlxPaginaParser.CodigoDaUrl(url));
        }

        [Fact]
        public void UrlDaPagina_AdicionaParametroO()
        {
            Assert.Equal("https://www.olx.com.br/imoveis/estado-sp?q=casa&o=3",
                OlxService.UrlDaPagina("https://www.olx.com.br/imoveis/estado-sp?q=casa", 3));
            Assert.Equal("https://www.olx.com.br/x", OlxService.UrlDaPagina("https://www.olx.com.br/x", 1));
        }

        [Theory]
        [InlineData("https://www.olx.com.br/perfil/abc", true)]
        [InlineData("https://sp.olx.com.br/x", true)]
        [InlineData("http://www.olx.com.br/x", false)]
        [InlineData("https://olx.com.br.evil.com/x", false)]
        public void EhUrlOlx(string url, bool esperado) => Assert.Equal(esperado, OlxService.EhUrlOlx(url));
    }
}
