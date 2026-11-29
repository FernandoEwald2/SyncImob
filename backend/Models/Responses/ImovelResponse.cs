namespace backend.Models.Responses
{
    public class ImovelResponse
    {
        public Guid Id { get; set; }
        public string CodigoOlx { get; set; } = string.Empty;
        public string RetailerId { get; set; } = string.Empty;
        public string? RetailerIdVinculado { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public decimal? Preco { get; set; }
        public string? TipoNegocio { get; set; }
        public string? TipoImovel { get; set; }
        public string? Cidade { get; set; }
        public string? Bairro { get; set; }
        public string? Uf { get; set; }
        public int? Quartos { get; set; }
        public int? Banheiros { get; set; }
        public int? Vagas { get; set; }
        public decimal? AreaM2 { get; set; }
        public string UrlAnuncio { get; set; } = string.Empty;
        public List<string> Imagens { get; set; } = new();
        public string? TituloPersonalizado { get; set; }
        public string? DescricaoPersonalizada { get; set; }
        public decimal? PrecoPersonalizado { get; set; }
        public string TituloEfetivo { get; set; } = string.Empty;
        public decimal? PrecoEfetivo { get; set; }
        public bool SincronizarNoCatalogo { get; set; }
        public bool ConfirmadoNovo { get; set; }
        public bool RemovidoNaOlx { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime? UltimaImportacaoEm { get; set; }
        public DateTime? UltimaSincronizacaoEm { get; set; }
        public string? UltimoErro { get; set; }
        public DateTime CriadoEm { get; set; }
    }
}
