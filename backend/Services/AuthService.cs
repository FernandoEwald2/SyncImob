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

            var (token, expira) = _jwt.Gerar(usuario);
            return new LoginResponse { Token = token, Nome = usuario.Nome, ExpiraEm = expira };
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

        public async Task GarantirUsuarioInicialAsync(string login, string senha)
        {
            if (await _repository.ExisteAlgumAsync()) return;

            await _repository.AddAsync(new Usuario
            {
                Id = Guid.NewGuid(),
                Nome = "Administrador",
                Login = login.Trim().ToLowerInvariant(),
                SenhaHash = PasswordHelper.Hash(senha),
            });
        }
    }
}
