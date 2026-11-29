using backend.Mapeadores;
using backend.Integracoes.Olx;
using backend.Models;
using backend.Models.Requests;
using backend.Models.Responses;
using backend.Repositories;
using backend.Utils;

namespace backend.Services
{
    public class ImovelService : IImovelService
    {
        private readonly IImovelRepository _repository;
        private readonly IOlxService _olx;

        public ImovelService(IImovelRepository repository, IOlxService olx)
        {
            _repository = repository;
            _olx = olx;
        }

        public async Task<PagedResponse<ImovelResponse>> GetPagedAsync(ImovelFiltroRequest filtro)
        {
            var (itens, total) = await _repository.GetPagedAsync(filtro);
            return new PagedResponse<ImovelResponse>
            {
                Items = itens.Select(i => i.ParaResponse()).ToList(),
                Page = filtro.Page,
                PageSize = filtro.PageSize,
                TotalItems = total
            };
        }

        public async Task<ImovelResponse?> GetByIdAsync(Guid id)
        {
            var imovel = await _repository.GetByIdAsync(id);
            return imovel == null ? null : imovel.ParaResponse();
        }

        public async Task<ImovelResponse?> UpdateAsync(Guid id, ImovelUpdateRequest request)
        {
            var imovel = await _repository.GetByIdAsync(id);
            if (imovel == null) return null;

            imovel.SincronizarNoCatalogo = request.SincronizarNoCatalogo;
            imovel.TituloPersonalizado = Vazio(request.TituloPersonalizado);
            imovel.DescricaoPersonalizada = Vazio(request.DescricaoPersonalizada);
            imovel.PrecoPersonalizado = request.PrecoPersonalizado;
            ImovelRegras.AtualizarStatus(imovel);

            await _repository.SaveChangesAsync();
            return imovel.ParaResponse();
        }

        public async Task<ImovelResponse?> VincularProdutoAsync(Guid id, VincularProdutoRequest request)
        {
            var imovel = await _repository.GetByIdAsync(id);
            if (imovel == null) return null;

            var novoId = Vazio(request.RetailerId);
            if (novoId != null)
            {
                var mapa = await _repository.GetMapaRetailerIdsAsync();
                if (mapa.TryGetValue(novoId, out var outro) && outro.Id != imovel.Id)
                    throw new RegraNegocioException($"Esse produto já está vinculado ao imóvel \"{outro.TituloEfetivo}\".");
            }

            var idAtual = imovel.RetailerId;
            imovel.RetailerIdVinculado = novoId;

            if (imovel.RetailerId != idAtual)
            {
                // O produto antigo (se já foi enviado) precisa sair do catálogo
                if (imovel.HashEnviado != null) imovel.RetailerIdAnterior = idAtual;
                imovel.HashEnviado = null; // força o envio com o novo ID
            }

            ImovelRegras.AtualizarStatus(imovel);
            await _repository.SaveChangesAsync();
            return imovel.ParaResponse();
        }

        public async Task<ImovelResponse> ImportarPorUrlAsync(ImportarUrlRequest request)
        {
            var anuncio = await _olx.ObterAnuncioPorUrlAsync(request.Url);
            if (string.IsNullOrWhiteSpace(anuncio.Codigo))
                anuncio.Codigo = OlxPaginaParser.CodigoDaUrl(request.Url)
                    ?? throw new RegraNegocioException("Não foi possível identificar o código do anúncio.");

            var imovel = await _repository.GetByCodigoOlxAsync(anuncio.Codigo);
            if (imovel == null)
            {
                imovel = new Imovel { Id = Guid.NewGuid() };
                await _repository.AddAsync(imovel);
            }

            imovel.Ativo = true;
            ImovelRegras.AplicarAnuncio(imovel, anuncio);
            ImovelRegras.AtualizarStatus(imovel);
            await _repository.SaveChangesAsync();
            return imovel.ParaResponse();
        }

        public async Task<bool> InativarAsync(Guid id)
        {
            var imovel = await _repository.GetByIdAsync(id);
            if (imovel == null) return false;

            imovel.Ativo = false;
            ImovelRegras.AtualizarStatus(imovel); // fica Pendente para ser removido do catálogo
            await _repository.SaveChangesAsync();
            return true;
        }

        public async Task<ImovelResponse?> ConfirmarNovoAsync(Guid id, bool confirmado)
        {
            var imovel = await _repository.GetByIdAsync(id);
            if (imovel == null) return null;

            imovel.ConfirmadoNovo = confirmado;
            if (confirmado && imovel.Status == StatusImovel.Erro) imovel.UltimoErro = null;
            ImovelRegras.AtualizarStatus(imovel);
            await _repository.SaveChangesAsync();
            return imovel.ParaResponse();
        }

        private static string? Vazio(string? texto) => string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();
    }
}
