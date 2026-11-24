using backend.Models.Requests;
using backend.Models.Responses;

namespace backend.Services
{
    public interface IImovelService
    {
        Task<PagedResponse<ImovelResponse>> GetPagedAsync(ImovelFiltroRequest filtro);
        Task<ImovelResponse?> GetByIdAsync(Guid id);
        Task<ImovelResponse?> UpdateAsync(Guid id, ImovelUpdateRequest request);
        Task<ImovelResponse?> VincularProdutoAsync(Guid id, VincularProdutoRequest request);
        Task<ImovelResponse> ImportarPorUrlAsync(ImportarUrlRequest request);
        Task<bool> InativarAsync(Guid id);
    }
}
