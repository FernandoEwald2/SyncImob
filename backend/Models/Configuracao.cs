namespace backend.Models
{
    /// <summary>
    /// Configuração única do sistema (uma linha só).
    /// </summary>
    public class Configuracao : EntityBase
    {
        // --- Meta / WhatsApp Business ---
        public string? MetaCatalogoId { get; set; }
        public string? MetaAccessToken { get; set; }
        public string MetaApiVersao { get; set; } = "v23.0";
        /// <summary>Valor do campo "brand" exigido pela Meta (ex.: nome da imobiliária).</summary>
        public string Marca { get; set; } = "Imóveis";

        // --- OLX ---
        public TipoFonteOlx TipoFonte { get; set; } = TipoFonteOlx.PaginaOlx;
        /// <summary>URL do perfil do anunciante ou de uma busca da OLX.</summary>
        public string? OlxUrl { get; set; }
        /// <summary>URL do feed XML (VRSync).</summary>
        public string? FeedXmlUrl { get; set; }
        public int MaxPaginas { get; set; } = 10;
        /// <summary>Abre cada anúncio para buscar descrição e todas as fotos.</summary>
        public bool BuscarDetalhes { get; set; } = true;

        // --- Automação ---
        public bool SincronizacaoAutomatica { get; set; }
        public int IntervaloMinutos { get; set; } = 60;
        public DateTime? UltimaExecucaoAutomaticaEm { get; set; }
        public DateTime? AtualizadoEm { get; set; }
    }
}
