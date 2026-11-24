using System.ComponentModel.DataAnnotations;

namespace backend.Models.Requests
{
    public class ConfiguracaoUpdateRequest
    {
        [MaxLength(50)] public string? MetaCatalogoId { get; set; }
        /// <summary>Deixe vazio para manter o token já salvo.</summary>
        public string? MetaAccessToken { get; set; }
        [Required, MaxLength(10)] public string MetaApiVersao { get; set; } = "v23.0";
        [Required, MaxLength(100)] public string Marca { get; set; } = "Imóveis";
        public TipoFonteOlx TipoFonte { get; set; }
        [MaxLength(500)] public string? OlxUrl { get; set; }
        [MaxLength(500)] public string? FeedXmlUrl { get; set; }
        [Range(1, 50)] public int MaxPaginas { get; set; } = 10;
        public bool BuscarDetalhes { get; set; } = true;
        public bool SincronizacaoAutomatica { get; set; }
        [Range(15, 1440)] public int IntervaloMinutos { get; set; } = 60;
    }
}
