using backend.Models.Requests;
using backend.Models.Responses;

namespace backend.Services
{
    public interface IAuthService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest request);
        Task AlterarSenhaAsync(Guid usuarioId, AlterarSenhaRequest request);
        /// <summary>Nome, perfil e menus do usuário logado (null se foi desativado).</summary>
        Task<SessaoResponse?> ObterSessaoAsync(Guid usuarioId);
        /// <summary>
        /// Cria o usuário administrador na primeira execução. Com <paramref name="redefinirSenha"/>, troca a senha
        /// desse login (ou cria o usuário, se não existir). Retorna true se criou ou alterou.
        /// </summary>
        Task<bool> GarantirUsuarioInicialAsync(string login, string senha, bool redefinirSenha);
    }
}
