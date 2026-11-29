using backend.Models.Requests;
using backend.Models.Responses;

namespace backend.Services
{
    public interface IUsuarioService
    {
        Task<List<UsuarioResponse>> ListarAsync();
        Task<UsuarioResponse?> ObterAsync(Guid id);
        Task<UsuarioResponse> CriarAsync(UsuarioCriarRequest request, Guid usuarioLogadoId);
        Task<UsuarioResponse?> AtualizarAsync(Guid id, UsuarioAtualizarRequest request, Guid usuarioLogadoId);
    }

    public interface IPerfilService
    {
        Task<List<PerfilResponse>> ListarAsync();
        IReadOnlyList<MenuResponse> ListarMenus();
        Task<PerfilResponse> CriarAsync(PerfilRequest request);
        Task<PerfilResponse?> AtualizarAsync(Guid id, PerfilRequest request, Guid usuarioLogadoId);
        Task<bool> ExcluirAsync(Guid id);
    }
}
