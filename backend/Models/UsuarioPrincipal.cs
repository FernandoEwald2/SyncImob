namespace backend.Models
{
    /// <summary>
    /// O usuário criado na instalação (ADMIN_LOGIN, padrão "admin"): o "super usuário" do painel. Não pode ser
    /// desativado nem sair do perfil Administrador, para sempre existir alguém com acesso total.
    /// </summary>
    public sealed record UsuarioPrincipal(string Login)
    {
        public static UsuarioPrincipal Ler(IConfiguration configuration) =>
            new((configuration["ADMIN_LOGIN"] ?? "admin").Trim().ToLowerInvariant());

        public bool Eh(Usuario usuario) => string.Equals(usuario.Login, Login, StringComparison.OrdinalIgnoreCase);
    }
}
