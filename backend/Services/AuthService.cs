using backend.Mapeadores;
using backend.Models;
using backend.Models.Requests;
using backend.Models.Responses;
using backend.Repositories;
using backend.Utils;

namespace backend.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _repository;
        private readonly IJwtTokenService _jwt;

        public AuthService(IUsuarioRepository repository, IJwtTokenService jwt)
        {
            _repository = repository;
            _jwt = jwt;
        }

        public async Task<LoginResponse?> LoginAsync(LoginRequest request)
        {
            var usuario = await _repository.GetByLoginAsync(request.Login.Trim().ToLowerInvariant());
            if (usuario == null || !PasswordHelper.Verificar(request.Senha, usuario.SenhaHash))
                return null;

            return GerarResposta(usuario);
        }

        public async Task<LoginResponse?> RenovarAsync(Guid usuarioId)
        {
            var usuario = await _repository.GetByIdAsync(usuarioId);
            return usuario == null ? null : GerarResposta(usuario);
        }

        private LoginResponse GerarResposta(Usuario usuario)
        {
            var (token, expira) = _jwt.Gerar(usuario);
            var sessao = usuario.ParaSessao();
            return new LoginResponse { Token = token, Nome = usuario.Nome, ExpiraEm = expira, Perfil = sessao.Perfil, Administrador = sessao.Administrador, Menus = sessao.Menus };
        }

        public async Task<SessaoResponse?> ObterSessaoAsync(Guid usuarioId) =>
            (await _repository.GetByIdAsync(usuarioId))?.ParaSessao();

        public async Task<SessaoResponse> AtualizarMeusDadosAsync(Guid usuarioId, MeusDadosRequest request)
        {
            var usuario = await _repository.GetByIdAsync(usuarioId)
                ?? throw new RegraNegocioException("Usuário não encontrado.");

            usuario.Nome = request.Nome.Trim();
            usuario.Email = await UsuarioService.ValidarEmailAsync(_repository, request.Email, usuario.Id);
            await _repository.UpdateAsync(usuario);
            return usuario.ParaSessao();
        }

        public async Task AlterarSenhaAsync(Guid usuarioId, AlterarSenhaRequest request)
        {
            var usuario = await _repository.GetByIdAsync(usuarioId)
                ?? throw new RegraNegocioException("Usuário não encontrado.");

            if (!PasswordHelper.Verificar(request.SenhaAtual, usuario.SenhaHash))
                throw new RegraNegocioException("Senha atual incorreta.");

            usuario.SenhaHash = PasswordHelper.Hash(request.NovaSenha);
            await _repository.UpdateAsync(usuario);
        }

        public async Task<bool> GarantirUsuarioInicialAsync(string login, string senha, bool redefinirSenha)
        {
            login = login.Trim().ToLowerInvariant();

            if (redefinirSenha)
            {
                // Esqueceu a senha: ADMIN_REDEFINIR_SENHA=true no .env troca a senha desse login pela ADMIN_SENHA.
                // Também reativa o usuário e devolve o perfil Administrador, para recuperar o acesso em qualquer caso.
                var existente = await _repository.GetByLoginQualquerAsync(login);
                if (existente != null)
                {
                    existente.SenhaHash = PasswordHelper.HashDeSenhaDigitada(senha);
                    existente.Ativo = true;
                    existente.PerfilId = Perfil.AdministradorId;
                    await _repository.UpdateAsync(existente);
                    return true;
                }
            }

            if (await _repository.ExisteAlgumAsync()) return false;

            await _repository.AddAsync(new Usuario
            {
                Id = Guid.NewGuid(),
                Nome = "Administrador",
                Login = login,
                PerfilId = Perfil.AdministradorId,
                SenhaHash = PasswordHelper.HashDeSenhaDigitada(senha),
            });
            return true;
        }
    }
}
