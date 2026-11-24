namespace backend.Models.Requests
{
    /// <summary>
    /// Parâmetros de paginação para listagens.
    /// </summary>
    public class PaginationRequest
    {
        private int _pageSize = 20;

        /// <summary>Número da página (começa em 1).</summary>
        public int Page { get; set; } = 1;

        /// <summary>Itens por página (máximo 100).</summary>
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = Math.Clamp(value, 1, 100);
        }
    }
}
