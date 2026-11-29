namespace backend.Utils
{
    /// <summary>
    /// Hash de senhas com BCrypt. A senha chega do painel já em MD5; o banco guarda o BCrypt desse MD5
    /// (nunca a senha nem o MD5 puro).
    /// </summary>
    public static class PasswordHelper
    {
        /// <param name="senhaMd5">MD5 da senha, em hexadecimal.</param>
        public static string Hash(string senhaMd5) => BCrypt.Net.BCrypt.HashPassword(senhaMd5.ToLowerInvariant());

        /// <param name="senhaMd5">MD5 da senha, em hexadecimal.</param>
        public static bool Verificar(string senhaMd5, string hash)
        {
            try { return BCrypt.Net.BCrypt.Verify(senhaMd5.ToLowerInvariant(), hash); }
            catch { return false; }
        }

        /// <summary>Para senhas digitadas fora do painel (ADMIN_SENHA do .env): aplica o mesmo MD5 do navegador.</summary>
        public static string HashDeSenhaDigitada(string senha) => Hash(HashHelper.Md5(senha));
    }
}
