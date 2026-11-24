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
    public class CatalogoController : ControllerBase
    {
        private readonly ICatalogoService _service;
        public CatalogoController(ICatalogoService service) => _service = service;

        /// <summary>
        /// Dados do catálogo (nome e quantidade de produtos). Serve para testar a conexão.
        /// </summary>
        [HttpGet("info")]
        public async Task<IActionResult> Info() => Ok(await _service.ObterInfoAsync());

        /// <summary>
        /// Produtos que estão hoje no catálogo, indicando quais estão vinculados à OLX.
        /// </summary>
        [HttpGet("produtos")]
        public async Task<IActionResult> Produtos() => Ok(await _service.ListarProdutosAsync());
    }
}
