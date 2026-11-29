namespace backend.Utils
{
    public static class EmailHelper
    {
        /// <summary>E-mail em minúsculas e sem espaços; vazio vira null.</summary>
        public static string? Normalizar(string? email)
        {
            var normalizado = email?.Trim().ToLowerInvariant();
            return string.IsNullOrEmpty(normalizado) ? null : normalizado;
        }
    }
}
