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
    /// Cadastro de usuários do painel.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [Menu(MenusPainel.Usuarios)]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _service;
        public UsuarioController(IUsuarioService service) => _service = service;

        /// <summary>Lista os usuários (ativos primeiro).</summary>
        [HttpGet]
        public async Task<IActionResult> Listar() => Ok(await _service.ListarAsync());

        /// <summary>Um usuário.</summary>
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Obter(Guid id)
        {
            var usuario = await _service.ObterAsync(id);
            return usuario == null ? NotFound(new { message = "Usuário não encontrado." }) : Ok(usuario);
        }

        /// <summary>Cria um usuário. A senha inicial vem em MD5.</summary>
        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] UsuarioCriarRequest request)
        {
            var logado = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var usuario = await _service.CriarAsync(request, logado);
            return CreatedAtAction(nameof(Obter), new { id = usuario.Id }, usuario);
        }

        /// <summary>Altera nome, perfil, ativo e, se informada, a senha (em MD5).</summary>
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Atualizar(Guid id, [FromBody] UsuarioAtualizarRequest request)
        {
            var logado = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var usuario = await _service.AtualizarAsync(id, request, logado);
            return usuario == null ? NotFound(new { message = "Usuário não encontrado." }) : Ok(usuario);
        }
    }
}
