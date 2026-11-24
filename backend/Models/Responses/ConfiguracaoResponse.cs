namespace backend.Models.Responses
{
    /// <summary>
    /// Configuração exibida no painel. O token nunca é devolvido inteiro.
    /// </summary>
    public class ConfiguracaoResponse
    {
        public string? MetaCatalogoId { get; set; }
        public bool TokenConfigurado { get; set; }
        public string? TokenFinal { get; set; }
        public string MetaApiVersao { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string TipoFonte { get; set; } = string.Empty;
        public string? OlxUrl { get; set; }
        public string? FeedXmlUrl { get; set; }
        public int MaxPaginas { get; set; }
        public bool BuscarDetalhes { get; set; }
        public bool SincronizacaoAutomatica { get; set; }
        public int IntervaloMinutos { get; set; }
        public DateTime? UltimaExecucaoAutomaticaEm { get; set; }
        public DateTime? AtualizadoEm { get; set; }
    }
}
