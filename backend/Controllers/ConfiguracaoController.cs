using backend.Models;
using backend.Middlewares;
using backend.Models.Requests;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    /// <summary>
    /// Configurações de integração (Meta e OLX) e da sincronização automática.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [Menu(MenusPainel.Configuracoes)]
    public class ConfiguracaoController : ControllerBase
    {
        private readonly IConfiguracaoService _service;
        public ConfiguracaoController(IConfiguracaoService service) => _service = service;

        /// <summary>
        /// Obtém a configuração atual (o token não é devolvido).
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _service.ObterAsync());

        /// <summary>
        /// Atualiza a configuração. Token vazio mantém o atual.
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> Put([FromBody] ConfiguracaoUpdateRequest request) =>
            Ok(await _service.AtualizarAsync(request));
    }
}
