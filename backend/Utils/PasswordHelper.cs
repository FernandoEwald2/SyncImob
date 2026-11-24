namespace backend.Utils
{
    /// <summary>
    /// Hash de senhas com BCrypt.
    /// </summary>
    public static class PasswordHelper
    {
        public static string Hash(string senha) => BCrypt.Net.BCrypt.HashPassword(senha);

        public static bool Verificar(string senha, string hash)
        {
            try { return BCrypt.Net.BCrypt.Verify(senha, hash); }
            catch { return false; }
        }
    }
}
