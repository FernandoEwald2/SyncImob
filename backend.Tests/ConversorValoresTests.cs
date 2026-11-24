using backend.Utils;

namespace backend.Tests
{
    public class ConversorValoresTests
    {
        [Theory]
        [InlineData("R$ 350.000", 350000)]
        [InlineData("R$ 1.200.000", 1200000)]
        [InlineData("R$ 2.500,50", 2500.50)]
        [InlineData("80m²", 80)]
        [InlineData("80.5", 80.5)]
        public void ParaDecimal_ConverteFormatoBrasileiro(string texto, double esperado)
        {
            Assert.Equal((decimal)esperado, ConversorValores.ParaDecimal(texto));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("Consulte")]
        public void ParaDecimal_RetornaNuloSemNumero(string? texto)
        {
            Assert.Null(ConversorValores.ParaDecimal(texto));
        }

        [Fact]
        public void ParaInteiro_PegaPrimeiroNumero()
        {
            Assert.Equal(5, ConversorValores.ParaInteiro("5 ou mais"));
        }
    }
}
