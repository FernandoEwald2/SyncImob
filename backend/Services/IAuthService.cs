using backend.Models.Requests;
using backend.Models.Responses;

namespace backend.Services
{
    public interface IAuthService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest request);
        Task AlterarSenhaAsync(Guid usuarioId, AlterarSenhaRequest request);
        /// <summary>Cria o usuário administrador na primeira execução.</summary>
        Task GarantirUsuarioInicialAsync(string login, string senha);
    }
}
