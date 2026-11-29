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
        private readonly IRecuperacaoSenhaService _recuperacao;

        public AuthController(IAuthService service, IRecuperacaoSenhaService recuperacao)
        {
            _service = service;
            _recuperacao = recuperacao;
        }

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
        /// Troca o token por um novo (mais SESSAO_MINUTOS de validade). O painel chama enquanto o usuário
        /// está mexendo; sem uso, o token vence e a sessão termina.
        /// </summary>
        [HttpPost("renovar")]
        [Authorize]
        public async Task<IActionResult> Renovar()
        {
            var id = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var resposta = await _service.RenovarAsync(id);
            if (resposta == null) return Unauthorized(new { message = "Usuário inativo ou removido. Faça login novamente." });
            return Ok(resposta);
        }

        /// <summary>
        /// Atualiza nome e e-mail do usuário logado (Minha conta).
        /// </summary>
        [HttpPut("meus-dados")]
        [Authorize]
        public async Task<IActionResult> MeusDados([FromBody] MeusDadosRequest request)
        {
            var id = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            return Ok(await _service.AtualizarMeusDadosAsync(id, request));
        }

        /// <summary>
        /// "Esqueci minha senha": se o e-mail for de um usuário ativo, envia o link de redefinição (30 min, uso único).
        /// A resposta é sempre a mesma, exista o e-mail ou não.
        /// </summary>
        [HttpPost("esqueci-senha")]
        [AllowAnonymous]
        public async Task<IActionResult> EsqueciSenha([FromBody] EsqueciSenhaRequest request)
        {
            await _recuperacao.SolicitarAsync(request);
            return Ok(new { message = "Se o e-mail estiver cadastrado, você vai receber um link para criar uma nova senha. Confira também a caixa de spam." });
        }

        /// <summary>
        /// Confere se o link de redefinição ainda vale (o painel chama ao abrir a tela de nova senha).
        /// </summary>
        [HttpPost("verificar-link-senha")]
        [AllowAnonymous]
        public async Task<IActionResult> VerificarLinkSenha([FromBody] VerificarLinkSenhaRequest request) =>
            Ok(new { nome = await _recuperacao.VerificarLinkAsync(request.Token) });

        /// <summary>
        /// Grava a nova senha (MD5) a partir do link do e-mail. Encerra as sessões abertas do usuário.
        /// </summary>
        [HttpPost("redefinir-senha")]
        [AllowAnonymous]
        public async Task<IActionResult> RedefinirSenha([FromBody] RedefinirSenhaRequest request)
        {
            await _recuperacao.RedefinirAsync(request);
            return NoContent();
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
