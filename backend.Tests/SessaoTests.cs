using System.IdentityModel.Tokens.Jwt;
using backend.Models;
using backend.Services;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace backend.Tests
{
    public class SessaoTests
    {
        private static IConfiguration Config(string? minutos) => new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["JWT_SECRET"] = new string('x', 40),
                ["SESSAO_MINUTOS"] = minutos,
            })
            .Build();

        private static readonly Usuario Usuario = new() { Id = Guid.NewGuid(), Nome = "Teste", Login = "teste" };

        [Theory]
        [InlineData(null, 15)]
        [InlineData("30", 30)]
        [InlineData("1", 5)]      // mínimo
        [InlineData("9999", 720)] // máximo
        public void Token_ValePeloTempoDeInatividade(string? configurado, int minutosEsperados)
        {
            var antes = DateTime.UtcNow;
            var (token, expira) = new JwtTokenService(Config(configurado)).Gerar(Usuario);

            var minutos = (expira - antes).TotalMinutes;
            Assert.InRange(minutos, minutosEsperados - 0.1, minutosEsperados + 0.1);
            var lido = new JwtSecurityTokenHandler().ReadJwtToken(token);
            Assert.InRange((lido.ValidTo - antes).TotalMinutes, minutosEsperados - 0.1, minutosEsperados + 0.1);
        }
    }
}
