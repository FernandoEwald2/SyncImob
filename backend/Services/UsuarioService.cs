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
        private readonly UsuarioPrincipal _principal;

        public UsuarioService(IUsuarioRepository usuarios, IPerfilRepository perfis, UsuarioPrincipal principal)
        {
            _usuarios = usuarios;
            _perfis = perfis;
            _principal = principal;
        }

        public async Task<List<UsuarioResponse>> ListarAsync() =>
            (await _usuarios.ListarAsync()).Select(u => u.ParaResponse(_principal)).ToList();

        public async Task<UsuarioResponse?> ObterAsync(Guid id) => (await _usuarios.GetByIdQualquerAsync(id))?.ParaResponse(_principal);

        public async Task<UsuarioResponse> CriarAsync(UsuarioCriarRequest request, Guid usuarioLogadoId)
        {
            var logado = await _usuarios.GetByIdAsync(usuarioLogadoId)
                ?? throw new RegraNegocioException("Usuário inativo ou removido. Faça login novamente.");
            if (request.PerfilId == Perfil.AdministradorId && !EhAdministrador(logado))
                throw new RegraNegocioException(SoAdministradorDaPerfilAdministrador);

            var login = request.Login.Trim().ToLowerInvariant();
            if (await _usuarios.GetByLoginQualquerAsync(login) != null)
                throw new RegraNegocioException($"Já existe um usuário com o login \"{login}\".");

            var perfil = await _perfis.GetByIdAsync(request.PerfilId)
                ?? throw new RegraNegocioException("Perfil não encontrado.");
            var email = await ValidarEmailAsync(request.Email, null);

            var usuario = new Usuario
            {
                Id = Guid.NewGuid(),
                Nome = request.Nome.Trim(),
                Login = login,
                Email = email,
                PerfilId = perfil.Id,
                SenhaHash = PasswordHelper.Hash(request.Senha),
            };
            await _usuarios.AddAsync(usuario);
            usuario.Perfil = perfil;
            return usuario.ParaResponse(_principal);
        }

        public async Task<UsuarioResponse?> AtualizarAsync(Guid id, UsuarioAtualizarRequest request, Guid usuarioLogadoId)
        {
            var usuario = await _usuarios.GetByIdQualquerAsync(id);
            if (usuario == null) return null;

            var logado = await _usuarios.GetByIdAsync(usuarioLogadoId)
                ?? throw new RegraNegocioException("Usuário inativo ou removido. Faça login novamente.");
            ConferirAlteracao(usuario, request, logado, _principal);

            var perfil = await _perfis.GetByIdAsync(request.PerfilId)
                ?? throw new RegraNegocioException("Perfil não encontrado.");

            usuario.Nome = request.Nome.Trim();
            usuario.Email = await ValidarEmailAsync(request.Email, usuario.Id);
            usuario.PerfilId = perfil.Id;
            usuario.Perfil = perfil;
            usuario.Ativo = request.Ativo;
            if (!string.IsNullOrWhiteSpace(request.NovaSenha))
            {
                usuario.SenhaHash = PasswordHelper.Hash(request.NovaSenha);
                usuario.TokenRecuperacaoHash = null;
                usuario.TokenRecuperacaoExpiraEm = null;
                // Senha redefinida por outra pessoa: as sessões abertas com a senha antiga caem
                if (id != usuarioLogadoId) usuario.VersaoSessao++;
            }

            await _usuarios.UpdateAsync(usuario);
            return usuario.ParaResponse(_principal);
        }

        /// <summary>
        /// Regras de quem pode mudar o quê ao editar um usuário:
        ///   - só administradores alteram usuários do perfil Administrador ou dão esse perfil a alguém;
        ///   - ninguém desativa nem troca o próprio perfil (evita trancar a si mesmo do lado de fora);
        ///   - só quem tem o perfil Administrador ativa ou desativa usuários;
        ///   - o usuário principal (ADMIN_LOGIN) nunca é desativado e continua sempre no perfil Administrador.
        /// </summary>
        public static void ConferirAlteracao(Usuario alvo, UsuarioAtualizarRequest request, Usuario logado, UsuarioPrincipal principal)
        {
            // Quem não é administrador não mexe em administradores (senão bastaria trocar a senha do admin e entrar
            // como ele) nem promove alguém a administrador.
            if (!EhAdministrador(logado))
            {
                if (alvo.PerfilId == Perfil.AdministradorId)
                    throw new RegraNegocioException("Só usuários com o perfil Administrador podem alterar um administrador.");
                if (request.PerfilId == Perfil.AdministradorId)
                    throw new RegraNegocioException(SoAdministradorDaPerfilAdministrador);
            }

            var mesmoUsuario = alvo.Id == logado.Id;
            var mudaSituacao = request.Ativo != alvo.Ativo;

            if (mesmoUsuario)
            {
                if (mudaSituacao) throw new RegraNegocioException("Você não pode desativar o seu próprio usuário.");
                if (request.PerfilId != alvo.PerfilId) throw new RegraNegocioException("Você não pode trocar o seu próprio perfil. Peça a outro usuário com acesso a Usuários.");
            }

            if (principal.Eh(alvo))
            {
                if (!request.Ativo) throw new RegraNegocioException($"O usuário principal ({alvo.Login}) não pode ser desativado.");
                if (request.PerfilId != Perfil.AdministradorId) throw new RegraNegocioException($"O usuário principal ({alvo.Login}) precisa continuar com o perfil Administrador.");
            }

            if (mudaSituacao && !EhAdministrador(logado))
                throw new RegraNegocioException("Só usuários com o perfil Administrador podem ativar ou desativar usuários.");
        }

        private const string SoAdministradorDaPerfilAdministrador = "Só usuários com o perfil Administrador podem dar o perfil Administrador a alguém.";

        private static bool EhAdministrador(Usuario usuario) => usuario.PerfilId == Perfil.AdministradorId;

        /// <summary>Normaliza o e-mail (vazio = sem e-mail) e confere que nenhum outro usuário o usa.</summary>
        internal static async Task<string?> ValidarEmailAsync(IUsuarioRepository usuarios, string? emailInformado, Guid? usuarioId)
        {
            var email = EmailHelper.Normalizar(emailInformado);
            if (email != null && await usuarios.EmailEmUsoAsync(email, usuarioId))
                throw new RegraNegocioException("Este e-mail já está em uso por outro usuário.");
            return email;
        }

        private Task<string?> ValidarEmailAsync(string? email, Guid? usuarioId) => ValidarEmailAsync(_usuarios, email, usuarioId);
    }
}
