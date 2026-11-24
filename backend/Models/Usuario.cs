namespace backend.Models
{
    /// <summary>
    /// Usuário com acesso ao painel.
    /// </summary>
    public class Usuario : EntityBase
    {
        public string Nome { get; set; } = string.Empty;
        public string Login { get; set; } = string.Empty;
        public string SenhaHash { get; set; } = string.Empty;
    }
}
