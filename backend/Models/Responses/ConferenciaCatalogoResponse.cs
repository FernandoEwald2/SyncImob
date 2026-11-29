namespace backend.Models.Responses
{
    /// <summary>
    /// Resultado da conferência entre os imóveis lidos dos portais e os produtos que já
    /// estão no catálogo do WhatsApp (para não cadastrar o mesmo imóvel duas vezes).
    /// </summary>
    public class ConferenciaCatalogoResponse
    {
        public int TotalProdutosCatalogo { get; set; }
        /// <summary>Produtos do catálogo que já correspondem a um imóvel do sistema.</summary>
        public int ProdutosVinculados { get; set; }
        /// <summary>Imóveis ainda sem produto no catálogo e sem duplicado provável.</summary>
        public int ImoveisNovos { get; set; }
        public List<SugestaoVinculoResponse> Sugestoes { get; set; } = new();
    }

    public class SugestaoVinculoResponse
    {
        public Guid ImovelId { get; set; }
        public string ImovelCodigo { get; set; } = string.Empty;
        public string ImovelTitulo { get; set; } = string.Empty;
        public decimal? ImovelPreco { get; set; }
        public string? ImovelImagem { get; set; }
        public string? ImovelLocal { get; set; }

        public string ProdutoId { get; set; } = string.Empty;
        public string? ProdutoRetailerId { get; set; }
        public string? ProdutoNome { get; set; }
        public string? ProdutoPreco { get; set; }
        public string? ProdutoImagem { get; set; }

        /// <summary>0 a 100: quanto maior, mais provável que seja o mesmo imóvel.</summary>
        public int Pontuacao { get; set; }
        public List<string> Motivos { get; set; } = new();
    }
}
