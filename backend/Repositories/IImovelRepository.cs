using backend.Models;
using backend.Models.Requests;

namespace backend.Repositories
{
    public interface IImovelRepository
    {
        Task<(List<Imovel> Itens, int Total)> GetPagedAsync(ImovelFiltroRequest filtro);
        Task<Imovel?> GetByIdAsync(Guid id);
        Task<Imovel?> GetByCodigoOlxAsync(string codigo);
        /// <summary>Todos os imóveis (ativos ou não), indexados pelo código da OLX.</summary>
        Task<Dictionary<string, Imovel>> GetTodosPorCodigoAsync();
        /// <summary>Imóveis que precisam ser enviados ao catálogo.</summary>
        Task<List<Imovel>> GetParaEnvioAsync();
        /// <summary>Imóveis ativos que ainda não têm produto no catálogo (nunca enviados nem vinculados).</summary>
        Task<List<Imovel>> GetSemProdutoNoCatalogoAsync();
        /// <summary>retailer_id → imóvel, para cruzar com os produtos do catálogo.</summary>
        Task<Dictionary<string, Imovel>> GetMapaRetailerIdsAsync();
        Task<Dictionary<StatusImovel, int>> ContarPorStatusAsync();
        Task<int> ContarRemovidosNaOlxAsync();
        Task AddAsync(Imovel imovel);
        Task SaveChangesAsync();
    }
}
