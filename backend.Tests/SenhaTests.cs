using backend.Utils;
using Xunit;

namespace backend.Tests
{
    public class SenhaTests
    {
        [Theory]
        [InlineData("", "d41d8cd98f00b204e9800998ecf8427e")]
        [InlineData("abc", "900150983cd24fb0d6963f7d28e17f72")]
        public void Md5_IgualAoDoNavegador(string texto, string esperado)
        {
            Assert.Equal(esperado, HashHelper.Md5(texto));
        }

        [Fact]
        public void SenhaDigitada_ConfereComMd5EnviadoPeloPainel()
        {
            var hash = PasswordHelper.HashDeSenhaDigitada("minha-senha");
            var md5DoPainel = HashHelper.Md5("minha-senha");

            Assert.True(PasswordHelper.Verificar(md5DoPainel, hash));
            Assert.True(PasswordHelper.Verificar(md5DoPainel.ToUpperInvariant(), hash));
            Assert.False(PasswordHelper.Verificar("minha-senha", hash));
            Assert.False(PasswordHelper.Verificar(HashHelper.Md5("outra"), hash));
            Assert.DoesNotContain(md5DoPainel, hash);
        }
    }
}
