using System.Security.Claims;
using backend.Middlewares;
using backend.Models;
using backend.Models.Requests;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    /// <summary>
    /// Perfis de acesso: quais menus do painel cada perfil libera.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [Menu(MenusPainel.Usuarios)]
    public class PerfilController : ControllerBase
    {
        private readonly IPerfilService _service;
        public PerfilController(IPerfilService service) => _service = service;

        /// <summary>Lista os perfis com a quantidade de usuários de cada um.</summary>
        [HttpGet]
        public async Task<IActionResult> Listar() => Ok(await _service.ListarAsync());

        /// <summary>Menus que podem ser liberados num perfil.</summary>
        [HttpGet("menus")]
        public IActionResult Menus() => Ok(_service.ListarMenus());

        /// <summary>Cria um perfil.</summary>
        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] PerfilRequest request) => Ok(await _service.CriarAsync(request));

        /// <summary>Altera nome, descrição e menus de um perfil (o Administrador não pode ser alterado).</summary>
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Atualizar(Guid id, [FromBody] PerfilRequest request)
        {
            var logado = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var perfil = await _service.AtualizarAsync(id, request, logado);
            return perfil == null ? NotFound(new { message = "Perfil não encontrado." }) : Ok(perfil);
        }

        /// <summary>Exclui um perfil sem usuários.</summary>
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Excluir(Guid id) =>
            await _service.ExcluirAsync(id) ? NoContent() : NotFound(new { message = "Perfil não encontrado." });
    }
}
