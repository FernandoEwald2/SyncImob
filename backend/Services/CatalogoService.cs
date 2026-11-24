using backend.Integracoes.Meta;
using backend.Models.Responses;
using backend.Repositories;

namespace backend.Services
{
    /// <summary>
    /// Leitura do catálogo do WhatsApp Business, cruzando cada produto com os imóveis da OLX.
    /// </summary>
    public class CatalogoService : ICatalogoService
    {
        private readonly IMetaCatalogoClient _meta;
        private readonly IConfiguracaoRepository _configuracao;
        private readonly IImovelRepository _imoveis;

        public CatalogoService(IMetaCatalogoClient meta, IConfiguracaoRepository configuracao, IImovelRepository imoveis)
        {
            _meta = meta;
            _configuracao = configuracao;
            _imoveis = imoveis;
        }

        public async Task<CatalogoInfoResponse> ObterInfoAsync() =>
            await _meta.ObterInfoAsync(await _configuracao.ObterAsync());

        public async Task<List<ProdutoCatalogoResponse>> ListarProdutosAsync()
        {
            var config = await _configuracao.ObterAsync();
            var produtos = await _meta.ListarProdutosAsync(config);
            var mapa = await _imoveis.GetMapaRetailerIdsAsync();

            return produtos.Select(p =>
            {
                var imovel = p.RetailerId != null && mapa.TryGetValue(p.RetailerId, out var i) ? i : null;
                return new ProdutoCatalogoResponse
                {
                    Id = p.Id,
                    RetailerId = p.RetailerId,
                    Nome = p.Nome,
                    Preco = p.Preco,
                    Disponibilidade = p.Disponibilidade,
                    ImagemUrl = p.ImagemUrl,
                    Url = p.Url,
                    StatusRevisao = p.StatusRevisao,
                    Visibilidade = p.Visibilidade,
                    VinculadoOlx = imovel != null,
                    ImovelId = imovel?.Id,
                    ImovelTitulo = imovel?.TituloEfetivo,
                };
            }).ToList();
        }
    }
}
