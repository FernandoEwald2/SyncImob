using backend.Models;
using backend.Models.Requests;
using backend.Services;
using backend.Utils;
using Xunit;

namespace backend.Tests
{
    public class UsuarioRegrasTests
    {
        private static readonly UsuarioPrincipal Principal = new("admin");
        private static readonly Guid PerfilCorretor = Guid.NewGuid();

        private static Usuario Novo(string login, Guid perfil, bool ativo = true) =>
            new() { Id = Guid.NewGuid(), Login = login, Nome = login, PerfilId = perfil, Ativo = ativo };

        private static UsuarioAtualizarRequest Pedido(Usuario u, bool? ativo = null, Guid? perfil = null) =>
            new() { Nome = u.Nome, PerfilId = perfil ?? u.PerfilId, Ativo = ativo ?? u.Ativo };

        private static string Erro(Action a) => Assert.Throws<RegraNegocioException>(a).Message;

        [Fact]
        public void NinguemDesativaASiMesmo()
        {
            var gerente = Novo("gerente", Perfil.AdministradorId);
            Assert.Contains("próprio usuário", Erro(() => UsuarioService.ConferirAlteracao(gerente, Pedido(gerente, ativo: false), gerente, Principal)));
        }

        [Fact]
        public void SoPerfilAdministradorAtivaOuDesativa()
        {
            var comMenuUsuarios = Novo("secretaria", PerfilCorretor);
            var corretor = Novo("joao", PerfilCorretor);
            Assert.Contains("perfil Administrador", Erro(() => UsuarioService.ConferirAlteracao(corretor, Pedido(corretor, ativo: false), comMenuUsuarios, Principal)));

            var inativo = Novo("maria", PerfilCorretor, ativo: false);
            Assert.Contains("perfil Administrador", Erro(() => UsuarioService.ConferirAlteracao(inativo, Pedido(inativo, ativo: true), comMenuUsuarios, Principal)));
        }

        [Fact]
        public void Administrador_DesativaOutroUsuario()
        {
            var gerente = Novo("gerente", Perfil.AdministradorId);
            var corretor = Novo("joao", PerfilCorretor);
            UsuarioService.ConferirAlteracao(corretor, Pedido(corretor, ativo: false), gerente, Principal);
        }

        [Fact]
        public void SemMudarASituacao_QuemTemMenuUsuariosEditaNormalmente()
        {
            var comMenuUsuarios = Novo("secretaria", PerfilCorretor);
            var corretor = Novo("joao", PerfilCorretor);
            UsuarioService.ConferirAlteracao(corretor, Pedido(corretor), comMenuUsuarios, Principal);
        }

        [Fact]
        public void UsuarioPrincipal_NuncaEDesativadoNemPerdeOPerfil()
        {
            var admin = Novo("Admin", Perfil.AdministradorId);
            var gerente = Novo("gerente", Perfil.AdministradorId);
            Assert.Contains("não pode ser desativado", Erro(() => UsuarioService.ConferirAlteracao(admin, Pedido(admin, ativo: false), gerente, Principal)));
            Assert.Contains("continuar com o perfil Administrador", Erro(() => UsuarioService.ConferirAlteracao(admin, Pedido(admin, perfil: PerfilCorretor), gerente, Principal)));
        }

        [Fact]
        public void QuemNaoEAdministrador_NaoAlteraAdministradores()
        {
            var secretaria = Novo("secretaria", PerfilCorretor);
            var admin = Novo("admin", Perfil.AdministradorId);
            var gerente = Novo("gerente", Perfil.AdministradorId);
            // Nem só a senha: trocar a senha do admin daria acesso total
            Assert.Contains("alterar um administrador", Erro(() => UsuarioService.ConferirAlteracao(admin, Pedido(admin), secretaria, Principal)));
            Assert.Contains("alterar um administrador", Erro(() => UsuarioService.ConferirAlteracao(gerente, Pedido(gerente), secretaria, Principal)));
        }

        [Fact]
        public void QuemNaoEAdministrador_NaoPromoveNinguemAAdministrador()
        {
            var secretaria = Novo("secretaria", PerfilCorretor);
            var corretor = Novo("joao", PerfilCorretor);
            Assert.Contains("dar o perfil Administrador", Erro(() => UsuarioService.ConferirAlteracao(corretor, Pedido(corretor, perfil: Perfil.AdministradorId), secretaria, Principal)));
        }

        [Fact]
        public void Administrador_AlteraOutroAdministrador()
        {
            var admin = Novo("admin", Perfil.AdministradorId);
            var gerente = Novo("gerente", Perfil.AdministradorId);
            UsuarioService.ConferirAlteracao(gerente, Pedido(gerente), admin, Principal);
        }
    }
}
