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

        public Guid PerfilId { get; set; }
        public Perfil? Perfil { get; set; }
    }
}
