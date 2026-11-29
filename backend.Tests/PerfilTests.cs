using backend.Models;
using Xunit;

namespace backend.Tests
{
    public class PerfilTests
    {
        [Fact]
        public void PerfilDoSistema_TemTodosOsMenus()
        {
            var admin = new Perfil { Sistema = true, Menus = new() { MenusPainel.Imoveis } };
            Assert.Equal(MenusPainel.Todos.Select(m => m.Chave), admin.MenusEfetivos());
        }

        [Fact]
        public void PerfilComum_SoMenusConhecidos()
        {
            var corretor = new Perfil { Menus = new() { MenusPainel.Imoveis, "menu-que-nao-existe", MenusPainel.Catalogo } };
            Assert.Equal(new[] { MenusPainel.Imoveis, MenusPainel.Catalogo }, corretor.MenusEfetivos());
        }
    }
}
