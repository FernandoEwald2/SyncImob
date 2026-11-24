namespace backend.Models
{
    /// <summary>
    /// Classe base para todas as entidades persistidas.
    /// </summary>
    public abstract class EntityBase
    {
        public Guid Id { get; set; }
        public bool Ativo { get; set; } = true;
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    }
}
