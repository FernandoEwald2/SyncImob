using backend.Models.Responses;

namespace backend.Services
{
    public interface ICatalogoService
    {
        Task<CatalogoInfoResponse> ObterInfoAsync();
        Task<List<ProdutoCatalogoResponse>> ListarProdutosAsync();
    }
}
