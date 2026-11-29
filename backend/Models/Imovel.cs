namespace backend.Models
{
    /// <summary>
    /// Imóvel lido da OLX e espelhado no catálogo do WhatsApp Business.
    /// </summary>
    public class Imovel : EntityBase
    {
        /// <summary>Código do anúncio na OLX (listId / ListingID).</summary>
        public string CodigoOlx { get; set; } = string.Empty;
        public string Titulo { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public decimal? Preco { get; set; }
        /// <summary>Venda ou Aluguel.</summary>
        public string? TipoNegocio { get; set; }
        /// <summary>Apartamento, Casa, Terreno...</summary>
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

        // Ajustes manuais feitos no painel (têm prioridade sobre os dados da OLX)
        public string? TituloPersonalizado { get; set; }
        public string? DescricaoPersonalizada { get; set; }
        public decimal? PrecoPersonalizado { get; set; }

        public bool SincronizarNoCatalogo { get; set; } = true;
        public bool RemovidoNaOlx { get; set; }
        public StatusImovel Status { get; set; } = StatusImovel.Pendente;

        /// <summary>Hash do conteúdo atual (dados da OLX + ajustes).</summary>
        public string? HashConteudo { get; set; }
        /// <summary>Hash do conteúdo que foi enviado ao catálogo pela última vez.</summary>
        public string? HashEnviado { get; set; }

        public DateTime? UltimaImportacaoEm { get; set; }
        public DateTime? UltimaSincronizacaoEm { get; set; }
        public string? UltimoErro { get; set; }
        public DateTime? AtualizadoEm { get; set; }

        /// <summary>
        /// retailer_id de um produto que já existia no catálogo e foi vinculado a este anúncio.
        /// Quando vazio, o produto é criado como "olx-{CodigoOlx}".
        /// </summary>
        public string? RetailerIdVinculado { get; set; }
        /// <summary>retailer_id antigo que precisa ser apagado do catálogo no próximo envio.</summary>
        public string? RetailerIdAnterior { get; set; }
        /// <summary>
        /// O usuário confirmou que este imóvel ainda não está no catálogo (não é duplicado de
        /// nenhum produto cadastrado à mão), então pode ser criado como produto novo.
        /// </summary>
        public bool ConfirmadoNovo { get; set; }

        /// <summary>Identificador do produto no catálogo da Meta (retailer_id).</summary>
        public string RetailerId => string.IsNullOrWhiteSpace(RetailerIdVinculado) ? $"olx-{CodigoOlx}" : RetailerIdVinculado!;

        public string TituloEfetivo => string.IsNullOrWhiteSpace(TituloPersonalizado) ? Titulo : TituloPersonalizado!;
        public string? DescricaoEfetiva => string.IsNullOrWhiteSpace(DescricaoPersonalizada) ? Descricao : DescricaoPersonalizada;
        public decimal? PrecoEfetivo => PrecoPersonalizado ?? Preco;
    }
}
