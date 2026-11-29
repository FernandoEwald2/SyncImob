using System.ComponentModel.DataAnnotations;

namespace backend.Models.Requests
{
    /// <summary>Vários vínculos imóvel → produto existente de uma vez (tela de conferência).</summary>
    public class VincularLoteRequest
    {
        [Required, MinLength(1), MaxLength(1000)]
        public List<VinculoItem> Itens { get; set; } = new();
    }

    public class VinculoItem
    {
        [Required] public Guid ImovelId { get; set; }
        [Required, MaxLength(100)] public string RetailerId { get; set; } = string.Empty;
    }
}
