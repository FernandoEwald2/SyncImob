using backend.Integracoes.Meta;
using backend.Models;
using backend.Services;

namespace backend.Tests
{
    public class ConciliacaoRegrasTests
    {
        private static Imovel Imovel(string codigo, string titulo, decimal preco, string bairro, decimal? area = null) => new()
        {
            Id = Guid.NewGuid(),
            CodigoOlx = codigo,
            Titulo = titulo,
            Preco = preco,
            Bairro = bairro,
            Cidade = "Guarapari",
            AreaM2 = area,
        };

        private static ProdutoCatalogoMeta Produto(string id, string nome, string preco, string? retailerId = null, string? url = null) => new()
        {
            Id = id,
            Nome = nome,
            Preco = preco,
            RetailerId = retailerId ?? id,
            Url = url,
        };

        [Theory]
        [InlineData("R$385.000,00", 385000)]
        [InlineData("R$ 2.300,50", 2300.50)]
        [InlineData("BRL385,000.00", 385000)]
        [InlineData("385000 BRL", 385000)]
        [InlineData("1800", 1800)]
        public void LePrecoNosFormatosDaMeta(string texto, decimal esperado) =>
            Assert.Equal(esperado, ConciliacaoRegras.PrecoDoProduto(texto));

        [Fact]
        public void CodigoDoAnuncioNoLink_EhOMesmoImovel()
        {
            var imovel = Imovel("2560056401", "Apartamento para comprar com 78 m²", 550000, "Praia do Morro");
            var produto = Produto("1", "Apto frente mar", "R$1,00", url: "https://www.zapimoveis.com.br/imovel/venda-apto-id-2560056401/");

            var (pontos, motivos) = ConciliacaoRegras.Pontuar(imovel, produto);

            Assert.Equal(100, pontos);
            Assert.Contains("mesmo código do anúncio", motivos);
        }

        [Fact]
        public void MesmoPrecoNomeEBairro_EhSugerido()
        {
            var imovel = Imovel("2560056401", "Apartamento para comprar com 78 m², 2 quartos, 2 vagas em Praia do Morro, Guarapari", 550000, "Praia do Morro", 78);
            var produto = Produto("10", "Apartamento 2 quartos Praia do Morro 78m²", "R$550.000,00");

            var sugestoes = ConciliacaoRegras.Sugerir(new[] { imovel }, new[] { produto });

            var s = Assert.Single(sugestoes);
            Assert.True(s.Pontuacao >= 80, $"pontuação {s.Pontuacao}");
            Assert.Contains("mesmo preço", s.Motivos);
            Assert.Contains("mesma área", s.Motivos);
            Assert.Contains("mesmo bairro", s.Motivos);
        }

        [Fact]
        public void ImovelDiferente_NaoEhSugerido()
        {
            var imovel = Imovel("2574094943", "Lote/Terreno para comprar com 420 m² em Nova Guarapari, Guarapari", 399000, "Nova Guarapari", 420);
            var produto = Produto("10", "Cobertura 4 suítes Praia do Morro", "R$1.900.000,00");

            Assert.Empty(ConciliacaoRegras.Sugerir(new[] { imovel }, new[] { produto }));
        }

        [Fact]
        public void CadaProdutoEhSugeridoParaUmImovelSo()
        {
            var a = Imovel("1111111", "Casa 3 quartos em Centro, Guarapari", 500000, "Centro");
            var b = Imovel("2222222", "Casa 3 quartos com piscina em Centro, Guarapari", 500000, "Centro");
            var produto = Produto("10", "Casa 3 quartos com piscina Centro", "R$500.000,00");

            var sugestoes = ConciliacaoRegras.Sugerir(new[] { a, b }, new[] { produto });

            var s = Assert.Single(sugestoes);
            Assert.Equal(b.Id, s.Imovel.Id);
        }
    }
}
