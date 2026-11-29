using backend.Models;
using backend.Middlewares;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    /// <summary>
    /// Leitura do catálogo do WhatsApp Business (Meta Commerce).
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [Menu(MenusPainel.Catalogo)]
    public class CatalogoController : ControllerBase
    {
        private readonly ICatalogoService _service;
        public CatalogoController(ICatalogoService service) => _service = service;

        /// <summary>
        /// Dados do catálogo (nome e quantidade de produtos). Serve para testar a conexão.
        /// </summary>
        [HttpGet("info")]
        [Menu(MenusPainel.Catalogo, MenusPainel.Configuracoes)]
        public async Task<IActionResult> Info() => Ok(await _service.ObterInfoAsync());

        /// <summary>
        /// Produtos que estão hoje no catálogo, indicando quais estão vinculados à OLX.
        /// </summary>
        [HttpGet("produtos")]
        public async Task<IActionResult> Produtos() => Ok(await _service.ListarProdutosAsync());

        /// <summary>
        /// Confere quais imóveis provavelmente já estão no catálogo (produtos cadastrados à mão),
        /// para vincular em vez de criar duplicados.
        /// </summary>
        [HttpGet("conferencia")]
        public async Task<IActionResult> Conferencia() => Ok(await _service.ConferirAsync());

        /// <summary>
        /// Vincula vários imóveis aos produtos que já existem no catálogo.
        /// </summary>
        [HttpPost("conferencia/vincular")]
        public async Task<IActionResult> VincularLote([FromBody] Models.Requests.VincularLoteRequest request) =>
            Ok(new { vinculados = await _service.VincularLoteAsync(request) });
    }
}
