using backend.Models;
using backend.Models.Responses;

namespace backend.Mapeadores
{
    public static class UsuarioMapeador
    {
        public static UsuarioResponse ParaResponse(this Usuario u) => new()
        {
            Id = u.Id,
            Nome = u.Nome,
            Login = u.Login,
            Email = u.Email,
            PerfilId = u.PerfilId,
            PerfilNome = u.Perfil?.Nome ?? string.Empty,
            Ativo = u.Ativo,
            CriadoEm = u.CriadoEm,
        };

        public static PerfilResponse ParaResponse(this Perfil p, int? quantidadeUsuarios = null) => new()
        {
            Id = p.Id,
            Nome = p.Nome,
            Descricao = p.Descricao,
            Menus = p.MenusEfetivos(),
            Sistema = p.Sistema,
            QuantidadeUsuarios = quantidadeUsuarios ?? p.Usuarios.Count,
        };

        public static SessaoResponse ParaSessao(this Usuario u) => new()
        {
            Nome = u.Nome,
            Login = u.Login,
            Email = u.Email,
            Perfil = u.Perfil?.Nome ?? string.Empty,
            Menus = u.Perfil?.MenusEfetivos() ?? Array.Empty<string>(),
        };
    }
}
