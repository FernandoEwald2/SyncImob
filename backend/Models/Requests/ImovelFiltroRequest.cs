namespace backend.Models.Requests
{
    /// <summary>
    /// Filtros da listagem de imóveis.
    /// </summary>
    public class ImovelFiltroRequest : PaginationRequest
    {
        /// <summary>Busca por título, código, bairro ou cidade.</summary>
        public string? Busca { get; set; }
        public StatusImovel? Status { get; set; }
        public bool? SincronizarNoCatalogo { get; set; }
        public bool IncluirRemovidos { get; set; }
    }
}
