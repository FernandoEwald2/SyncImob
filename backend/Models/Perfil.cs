namespace backend.Models
{
    /// <summary>
    /// Perfil de acesso: define quais menus do painel os usuários desse perfil veem e podem usar.
    /// </summary>
    public class Perfil : EntityBase
    {
        /// <summary>Perfil criado pelo sistema, com acesso a tudo. Não pode ser alterado nem excluído.</summary>
        public static readonly Guid AdministradorId = Guid.Parse("a0000000-0000-4000-8000-000000000001");

        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }

        /// <summary>Chaves de <see cref="MenusPainel"/> liberadas.</summary>
        public List<string> Menus { get; set; } = new();

        public bool Sistema { get; set; }

        public List<Usuario> Usuarios { get; set; } = new();

        /// <summary>O perfil do sistema sempre tem todos os menus, inclusive os que forem criados depois.</summary>
        public IReadOnlyList<string> MenusEfetivos() =>
            Sistema ? MenusPainel.Todos.Select(m => m.Chave).ToList() : Menus.Where(MenusPainel.Existe).ToList();
    }
}
