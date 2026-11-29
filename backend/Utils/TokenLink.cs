using System.Security.Cryptography;

namespace backend.Utils
{
    /// <summary>
    /// Token dos links enviados por e-mail (redefinição de senha): 32 bytes aleatórios em base64url.
    /// Só o SHA-256 vai para o banco; quem lê o banco não consegue montar um link válido.
    /// </summary>
    public static class TokenLink
    {
        private const int Tamanho = 32;

        /// <summary>Gera um token novo: o texto vai no link, o hash vai para o banco.</summary>
        public static (string Token, byte[] Hash) Gerar()
        {
            var bytes = RandomNumberGenerator.GetBytes(Tamanho);
            var texto = Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
            return (texto, SHA256.HashData(bytes));
        }

        /// <summary>Hash do token recebido, para procurar no banco. Nulo se o texto não for um token válido.</summary>
        public static byte[]? Hash(string? token)
        {
            if (string.IsNullOrWhiteSpace(token) || token.Length > 100) return null;

            var base64 = token.Trim().Replace('-', '+').Replace('_', '/');
            base64 += new string('=', (4 - base64.Length % 4) % 4);
            var buffer = new byte[base64.Length];
            return Convert.TryFromBase64String(base64, buffer, out var lidos) && lidos == Tamanho
                ? SHA256.HashData(buffer.AsSpan(0, lidos))
                : null;
        }
    }
}
