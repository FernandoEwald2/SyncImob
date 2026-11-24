namespace backend.Models.Responses
{
    /// <summary>
    /// Produto lido diretamente do catálogo da Meta (WhatsApp Business).
    /// </summary>
    public class ProdutoCatalogoResponse
    {
        public string Id { get; set; } = string.Empty;
        public string? RetailerId { get; set; }
        public string? Nome { get; set; }
        public string? Preco { get; set; }
        public string? Disponibilidade { get; set; }
        public string? ImagemUrl { get; set; }
        public string? Url { get; set; }
        public string? StatusRevisao { get; set; }
        public string? Visibilidade { get; set; }
        /// <summary>Se o produto corresponde a um imóvel importado da OLX.</summary>
        public bool VinculadoOlx { get; set; }
        public Guid? ImovelId { get; set; }
        public string? ImovelTitulo { get; set; }
    }
}
