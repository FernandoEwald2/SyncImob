using backend.Models.Requests;
using backend.Models.Responses;

namespace backend.Services
{
    public interface IAuthService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest request);
        Task AlterarSenhaAsync(Guid usuarioId, AlterarSenhaRequest request);
        /// <summary>O próprio usuário atualiza nome e e-mail (Minha conta).</summary>
        Task<SessaoResponse> AtualizarMeusDadosAsync(Guid usuarioId, MeusDadosRequest request);
        /// <summary>Nome, perfil e menus do usuário logado (null se foi desativado).</summary>
        Task<SessaoResponse?> ObterSessaoAsync(Guid usuarioId);
        /// <summary>Novo token para quem continua usando o painel (null se o usuário foi desativado).</summary>
        Task<LoginResponse?> RenovarAsync(Guid usuarioId);
        /// <summary>
        /// Cria o usuário administrador na primeira execução. Com <paramref name="redefinirSenha"/>, troca a senha
        /// desse login (ou cria o usuário, se não existir). Retorna true se criou ou alterou.
        /// </summary>
        Task<bool> GarantirUsuarioInicialAsync(string login, string senha, bool redefinirSenha);
    }
}
