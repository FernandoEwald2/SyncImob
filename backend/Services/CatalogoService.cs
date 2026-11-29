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
        private readonly IImovelService _imovelService;

        public CatalogoService(IMetaCatalogoClient meta, IConfiguracaoRepository configuracao, IImovelRepository imoveis, IImovelService imovelService)
        {
            _meta = meta;
            _configuracao = configuracao;
            _imoveis = imoveis;
            _imovelService = imovelService;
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

        public async Task<ConferenciaCatalogoResponse> ConferirAsync()
        {
            var config = await _configuracao.ObterAsync();
            var produtos = await _meta.ListarProdutosAsync(config);
            var mapa = await _imoveis.GetMapaRetailerIdsAsync();
            var semProduto = await _imoveis.GetSemProdutoNoCatalogoAsync();

            // Produtos que ainda não correspondem a nenhum imóvel do sistema
            var produtosLivres = produtos.Where(p => p.RetailerId == null || !mapa.ContainsKey(p.RetailerId)).ToList();
            var sugestoes = ConciliacaoRegras.Sugerir(semProduto, produtosLivres);

            return new ConferenciaCatalogoResponse
            {
                TotalProdutosCatalogo = produtos.Count,
                ProdutosVinculados = produtos.Count - produtosLivres.Count,
                ImoveisNovos = semProduto.Count - sugestoes.Count,
                Sugestoes = sugestoes.Select(s => new SugestaoVinculoResponse
                {
                    ImovelId = s.Imovel.Id,
                    ImovelCodigo = s.Imovel.CodigoOlx,
                    ImovelTitulo = s.Imovel.TituloEfetivo,
                    ImovelPreco = s.Imovel.PrecoEfetivo,
                    ImovelImagem = s.Imovel.Imagens.FirstOrDefault(),
                    ImovelLocal = string.Join(", ", new[] { s.Imovel.Bairro, s.Imovel.Cidade }.Where(x => !string.IsNullOrWhiteSpace(x))),
                    ProdutoId = s.Produto.Id,
                    ProdutoRetailerId = s.Produto.RetailerId,
                    ProdutoNome = s.Produto.Nome,
                    ProdutoPreco = s.Produto.Preco,
                    ProdutoImagem = s.Produto.ImagemUrl,
                    Pontuacao = s.Pontuacao,
                    Motivos = s.Motivos,
                }).ToList(),
            };
        }

        public async Task<int> VincularLoteAsync(Models.Requests.VincularLoteRequest request)
        {
            var total = 0;
            foreach (var item in request.Itens)
            {
                var resultado = await _imovelService.VincularProdutoAsync(item.ImovelId,
                    new Models.Requests.VincularProdutoRequest { RetailerId = item.RetailerId });
                if (resultado != null) total++;
            }
            return total;
        }
    }
}
