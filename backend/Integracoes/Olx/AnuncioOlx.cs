namespace backend.Integracoes.Olx
{
    /// <summary>
    /// Anúncio lido da OLX (página pública ou feed XML), antes de virar um Imovel.
    /// </summary>
    public class AnuncioOlx
    {
        public string Codigo { get; set; } = string.Empty;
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
        public string Url { get; set; } = string.Empty;
        public List<string> Imagens { get; set; } = new();

        /// <summary>Completa os campos vazios deste anúncio com os de outro (mesmo código).</summary>
        public void Completar(AnuncioOlx outro)
        {
            if (string.IsNullOrWhiteSpace(Titulo)) Titulo = outro.Titulo;
            if (string.IsNullOrWhiteSpace(Descricao)) Descricao = outro.Descricao;
            Preco ??= outro.Preco;
            TipoNegocio ??= outro.TipoNegocio;
            TipoImovel ??= outro.TipoImovel;
            Cidade ??= outro.Cidade;
            Bairro ??= outro.Bairro;
            Uf ??= outro.Uf;
            Quartos ??= outro.Quartos;
            Banheiros ??= outro.Banheiros;
            Vagas ??= outro.Vagas;
            AreaM2 ??= outro.AreaM2;
            if (string.IsNullOrWhiteSpace(Url)) Url = outro.Url;
            if (outro.Imagens.Count > Imagens.Count) Imagens = outro.Imagens.ToList();
        }
    }
}
