using backend.Models;
using backend.Models.Responses;

namespace backend.Mapeadores
{
    /// <summary>
    /// Conversão Imovel → DTO de resposta.
    /// </summary>
    public static class ImovelMapeador
    {
        public static ImovelResponse ParaResponse(this Imovel i) => new()
        {
            Id = i.Id,
            CodigoOlx = i.CodigoOlx,
            RetailerId = i.RetailerId,
            RetailerIdVinculado = i.RetailerIdVinculado,
            Titulo = i.Titulo,
            Descricao = i.Descricao,
            Preco = i.Preco,
            TipoNegocio = i.TipoNegocio,
            TipoImovel = i.TipoImovel,
            Cidade = i.Cidade,
            Bairro = i.Bairro,
            Uf = i.Uf,
            Quartos = i.Quartos,
            Banheiros = i.Banheiros,
            Vagas = i.Vagas,
            AreaM2 = i.AreaM2,
            UrlAnuncio = i.UrlAnuncio,
            Imagens = i.Imagens.ToList(),
            TituloPersonalizado = i.TituloPersonalizado,
            DescricaoPersonalizada = i.DescricaoPersonalizada,
            PrecoPersonalizado = i.PrecoPersonalizado,
            TituloEfetivo = i.TituloEfetivo,
            PrecoEfetivo = i.PrecoEfetivo,
            SincronizarNoCatalogo = i.SincronizarNoCatalogo,
            ConfirmadoNovo = i.ConfirmadoNovo,
            RemovidoNaOlx = i.RemovidoNaOlx,
            Status = i.Status.ToString(),
            UltimaImportacaoEm = i.UltimaImportacaoEm,
            UltimaSincronizacaoEm = i.UltimaSincronizacaoEm,
            UltimoErro = i.UltimoErro,
            CriadoEm = i.CriadoEm,
        };
    }
}
