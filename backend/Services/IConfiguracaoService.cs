using backend.Models.Requests;
using backend.Models.Responses;

namespace backend.Services
{
    public interface IConfiguracaoService
    {
        Task<ConfiguracaoResponse> ObterAsync();
        Task<ConfiguracaoResponse> AtualizarAsync(ConfiguracaoUpdateRequest request);
    }
}
