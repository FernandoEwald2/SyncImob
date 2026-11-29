using backend.Utils;
using Xunit;

namespace backend.Tests
{
    public class RecuperacaoSenhaTests
    {
        [Fact]
        public void TokenDoLink_HashConfereComODoBanco()
        {
            var (token, hash) = TokenLink.Gerar();
            Assert.Equal(43, token.Length); // 32 bytes em base64url, sem "="
            Assert.DoesNotContain('+', token);
            Assert.DoesNotContain('/', token);
            Assert.Equal(hash, TokenLink.Hash(token));
        }

        [Fact]
        public void TokensSaoDiferentesACadaPedido() => Assert.NotEqual(TokenLink.Gerar().Token, TokenLink.Gerar().Token);

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("abc")]
        [InlineData("isso-nao-e-um-token-valido!!")]
        public void TokenInvalido_NaoGeraHash(string? token) => Assert.Null(TokenLink.Hash(token));

        [Theory]
        [InlineData("  Maria@Exemplo.COM.br ", "maria@exemplo.com.br")]
        [InlineData("   ", null)]
        [InlineData(null, null)]
        public void Email_NormalizadoEmMinusculas(string? informado, string? esperado) =>
            Assert.Equal(esperado, EmailHelper.Normalizar(informado));
    }
}
