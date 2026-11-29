using System.Security.Claims;
using backend.Models.Requests;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    /// <summary>
    /// Autenticação do painel.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;
        public AuthController(IAuthService service) => _service = service;

        /// <summary>
        /// Faz login e devolve o token JWT.
        /// </summary>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var resposta = await _service.LoginAsync(request);
            if (resposta == null) return Unauthorized(new { message = "Usuário ou senha inválidos." });
            return Ok(resposta);
        }

        /// <summary>
        /// Quem está logado, o perfil e os menus liberados (o painel consulta ao abrir).
        /// </summary>
        [HttpGet("eu")]
        [Authorize]
        public async Task<IActionResult> Eu()
        {
            var id = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var sessao = await _service.ObterSessaoAsync(id);
            if (sessao == null) return Unauthorized(new { message = "Usuário inativo ou removido. Faça login novamente." });
            return Ok(sessao);
        }

        /// <summary>
        /// Altera a senha do usuário logado.
        /// </summary>
        [HttpPost("alterar-senha")]
        [Authorize]
        public async Task<IActionResult> AlterarSenha([FromBody] AlterarSenhaRequest request)
        {
            var id = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _service.AlterarSenhaAsync(id, request);
            return NoContent();
        }
    }
}
