using backend.Mapeadores;
using backend.Models;
using backend.Models.Requests;
using backend.Models.Responses;
using backend.Repositories;
using backend.Utils;

namespace backend.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarios;
        private readonly IPerfilRepository _perfis;

        public UsuarioService(IUsuarioRepository usuarios, IPerfilRepository perfis)
        {
            _usuarios = usuarios;
            _perfis = perfis;
        }

        public async Task<List<UsuarioResponse>> ListarAsync() =>
            (await _usuarios.ListarAsync()).Select(u => u.ParaResponse()).ToList();

        public async Task<UsuarioResponse?> ObterAsync(Guid id) => (await _usuarios.GetByIdQualquerAsync(id))?.ParaResponse();

        public async Task<UsuarioResponse> CriarAsync(UsuarioCriarRequest request)
        {
            var login = request.Login.Trim().ToLowerInvariant();
            if (await _usuarios.GetByLoginQualquerAsync(login) != null)
                throw new RegraNegocioException($"Já existe um usuário com o login \"{login}\".");

            var perfil = await _perfis.GetByIdAsync(request.PerfilId)
                ?? throw new RegraNegocioException("Perfil não encontrado.");

            var usuario = new Usuario
            {
                Id = Guid.NewGuid(),
                Nome = request.Nome.Trim(),
                Login = login,
                PerfilId = perfil.Id,
                SenhaHash = PasswordHelper.Hash(request.Senha),
            };
            await _usuarios.AddAsync(usuario);
            usuario.Perfil = perfil;
            return usuario.ParaResponse();
        }

        public async Task<UsuarioResponse?> AtualizarAsync(Guid id, UsuarioAtualizarRequest request, Guid usuarioLogadoId)
        {
            var usuario = await _usuarios.GetByIdQualquerAsync(id);
            if (usuario == null) return null;

            if (id == usuarioLogadoId)
            {
                // Evita que alguém tire o próprio acesso por engano
                if (!request.Ativo) throw new RegraNegocioException("Você não pode desativar o seu próprio usuário.");
                if (request.PerfilId != usuario.PerfilId) throw new RegraNegocioException("Você não pode trocar o seu próprio perfil. Peça a outro usuário com acesso a Usuários.");
            }

            var perfil = await _perfis.GetByIdAsync(request.PerfilId)
                ?? throw new RegraNegocioException("Perfil não encontrado.");

            usuario.Nome = request.Nome.Trim();
            usuario.PerfilId = perfil.Id;
            usuario.Perfil = perfil;
            usuario.Ativo = request.Ativo;
            if (!string.IsNullOrWhiteSpace(request.NovaSenha))
                usuario.SenhaHash = PasswordHelper.Hash(request.NovaSenha);

            await _usuarios.UpdateAsync(usuario);
            return usuario.ParaResponse();
        }
    }
}
