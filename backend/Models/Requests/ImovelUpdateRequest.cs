using System.ComponentModel.DataAnnotations;

namespace backend.Models.Requests
{
    /// <summary>
    /// Ajustes manuais de um imóvel antes de ir para o catálogo.
    /// Campos vazios voltam a usar o valor da OLX.
    /// </summary>
    public class ImovelUpdateRequest
    {
        public bool SincronizarNoCatalogo { get; set; } = true;
        [MaxLength(200)] public string? TituloPersonalizado { get; set; }
        [MaxLength(9000)] public string? DescricaoPersonalizada { get; set; }
        [Range(0, 999999999)] public decimal? PrecoPersonalizado { get; set; }
    }
}
