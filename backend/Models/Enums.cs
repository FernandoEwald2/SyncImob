namespace backend.Models
{
    /// <summary>
    /// Situação do imóvel em relação ao catálogo do WhatsApp Business.
    /// </summary>
    public enum StatusImovel
    {
        /// <summary>Precisa ser enviado (novo, alterado ou removido).</summary>
        Pendente,
        /// <summary>Catálogo está igual ao anúncio.</summary>
        Sincronizado,
        /// <summary>Último envio falhou (ver UltimoErro).</summary>
        Erro,
        /// <summary>Foi retirado do catálogo.</summary>
        RemovidoDoCatalogo,
        /// <summary>Não deve ir para o catálogo.</summary>
        Ignorado
    }

    /// <summary>
    /// De onde os anúncios da OLX são lidos.
    /// </summary>
    public enum TipoFonteOlx
    {
        /// <summary>Página pública da OLX (perfil do anunciante ou busca filtrada).</summary>
        PaginaOlx,
        /// <summary>Feed XML no padrão VRSync (Canal Pro / CRMs imobiliários).</summary>
        FeedXml
    }

    /// <summary>
    /// Tipo de execução registrada no histórico.
    /// </summary>
    public enum TipoSincronizacao
    {
        ImportacaoOlx,
        EnvioCatalogo
    }
}
