namespace backend.Models
{
    /// <summary>
    /// Usuário com acesso ao painel. O que ele pode ver depende do <see cref="Perfil"/>.
    /// </summary>
    public class Usuario : EntityBase
    {
        public string Nome { get; set; } = string.Empty;
        public string Login { get; set; } = string.Empty;
        public string SenhaHash { get; set; } = string.Empty;

        /// <summary>E-mail para receber o link de "Esqueci minha senha" (opcional, único, minúsculo).</summary>
        public string? Email { get; set; }

        /// <summary>SHA-256 do token do link de redefinição de senha (o token em si só vai no e-mail).</summary>
        public byte[]? TokenRecuperacaoHash { get; set; }
        public DateTime? TokenRecuperacaoExpiraEm { get; set; }

        /// <summary>
        /// Sobe quando a senha é redefinida (pelo link do e-mail ou por quem administra os usuários). Vai dentro do
        /// token de acesso: tokens emitidos antes deixam de valer, derrubando sessões abertas com a senha antiga.
        /// </summary>
        public int VersaoSessao { get; set; }

        public Guid PerfilId { get; set; }
        public Perfil? Perfil { get; set; }
    }
}
