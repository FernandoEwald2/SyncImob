using backend.Models.Responses;

namespace backend.Services
{
    public interface ICatalogoService
    {
        Task<CatalogoInfoResponse> ObterInfoAsync();
        Task<List<ProdutoCatalogoResponse>> ListarProdutosAsync();
        /// <summary>Compara os imóveis sem produto com o que já existe no catálogo e sugere vínculos.</summary>
        Task<ConferenciaCatalogoResponse> ConferirAsync();
        /// <summary>Vincula vários imóveis a produtos já existentes. Retorna quantos foram vinculados.</summary>
        Task<int> VincularLoteAsync(Models.Requests.VincularLoteRequest request);
    }
}
