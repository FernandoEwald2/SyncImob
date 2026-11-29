using backend.Mapeadores;
using backend.Models;
using backend.Models.Requests;
using backend.Models.Responses;
using backend.Repositories;
using backend.Utils;

namespace backend.Services
{
    public class PerfilService : IPerfilService
    {
        private readonly IPerfilRepository _perfis;
        private readonly IUsuarioRepository _usuarios;

        public PerfilService(IPerfilRepository perfis, IUsuarioRepository usuarios)
        {
            _perfis = perfis;
            _usuarios = usuarios;
        }

        public async Task<List<PerfilResponse>> ListarAsync() =>
            (await _perfis.ListarAsync()).Select(p => p.ParaResponse()).ToList();

        public IReadOnlyList<MenuResponse> ListarMenus() =>
            MenusPainel.Todos.Select(m => new MenuResponse { Chave = m.Chave, Nome = m.Nome, Descricao = m.Descricao }).ToList();

        public async Task<PerfilResponse> CriarAsync(PerfilRequest request)
        {
            var (nome, menus) = await ValidarAsync(request, null);
            var perfil = new Perfil { Id = Guid.NewGuid(), Nome = nome, Descricao = Limpar(request.Descricao), Menus = menus };
            await _perfis.AddAsync(perfil);
            return perfil.ParaResponse(await _perfis.ContarUsuariosAsync(perfil.Id));
        }

        public async Task<PerfilResponse?> AtualizarAsync(Guid id, PerfilRequest request, Guid usuarioLogadoId)
        {
            var perfil = await _perfis.GetByIdAsync(id);
            if (perfil == null) return null;
            if (perfil.Sistema) throw new RegraNegocioException("O perfil Administrador é do sistema e não pode ser alterado.");

            var (nome, menus) = await ValidarAsync(request, id);

            // Quem está editando não pode tirar de si mesmo o acesso a Usuários
            var logado = await _usuarios.GetByIdAsync(usuarioLogadoId);
            if (logado?.PerfilId == id && !menus.Contains(MenusPainel.Usuarios))
                throw new RegraNegocioException("Este é o seu perfil: não dá para tirar o menu Usuários dele, senão você perde o acesso a esta tela.");

            perfil.Nome = nome;
            perfil.Descricao = Limpar(request.Descricao);
            perfil.Menus = menus;
            await _perfis.UpdateAsync(perfil);

            return perfil.ParaResponse(await _perfis.ContarUsuariosAsync(perfil.Id));
        }

        public async Task<bool> ExcluirAsync(Guid id)
        {
            var perfil = await _perfis.GetByIdAsync(id);
            if (perfil == null) return false;
            if (perfil.Sistema) throw new RegraNegocioException("O perfil Administrador é do sistema e não pode ser excluído.");

            var emUso = await _perfis.ContarUsuariosAsync(id);
            if (emUso > 0)
                throw new RegraNegocioException($"Este perfil está em uso por {emUso} usuário(s). Troque o perfil deles antes de excluir.");

            await _perfis.RemoveAsync(perfil);
            return true;
        }

        private async Task<(string Nome, List<string> Menus)> ValidarAsync(PerfilRequest request, Guid? id)
        {
            var nome = request.Nome.Trim();
            if (await _perfis.NomeEmUsoAsync(nome, id))
                throw new RegraNegocioException($"Já existe um perfil chamado \"{nome}\".");

            var menus = request.Menus.Select(m => m.Trim().ToLowerInvariant()).Distinct().ToList();
            var invalidos = menus.Where(m => !MenusPainel.Existe(m)).ToList();
            if (invalidos.Count > 0) throw new RegraNegocioException($"Menu desconhecido: {string.Join(", ", invalidos)}.");
            if (menus.Count == 0) throw new RegraNegocioException("Marque pelo menos um menu para o perfil.");

            // Mantém a ordem do painel
            return (nome, MenusPainel.Todos.Select(m => m.Chave).Where(menus.Contains).ToList());
        }

        private static string? Limpar(string? texto) => string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();
    }
}
