using backend.Models;
using backend.Middlewares;
using backend.Models.Requests;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    /// <summary>
    /// Imóveis importados da OLX.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [Menu(MenusPainel.Imoveis)]
    public class ImovelController : ControllerBase
    {
        private readonly IImovelService _service;
        public ImovelController(IImovelService service) => _service = service;

        /// <summary>
        /// Lista os imóveis com filtros e paginação.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] ImovelFiltroRequest filtro) =>
            Ok(await _service.GetPagedAsync(filtro));

        /// <summary>
        /// Obtém um imóvel pelo ID.
        /// </summary>
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var imovel = await _service.GetByIdAsync(id);
            return imovel == null ? NotFound() : Ok(imovel);
        }

        /// <summary>
        /// Ajusta título/descrição/preço e define se o imóvel vai para o catálogo.
        /// </summary>
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] ImovelUpdateRequest request)
        {
            var imovel = await _service.UpdateAsync(id, request);
            return imovel == null ? NotFound() : Ok(imovel);
        }

        /// <summary>
        /// Vincula o imóvel a um produto que já existe no catálogo do WhatsApp (pelo retailer_id).
        /// </summary>
        [HttpPut("{id:guid}/vincular")]
        public async Task<IActionResult> Vincular(Guid id, [FromBody] VincularProdutoRequest request)
        {
            var imovel = await _service.VincularProdutoAsync(id, request);
            return imovel == null ? NotFound() : Ok(imovel);
        }

        /// <summary>
        /// Confirma que o imóvel não está no catálogo: no próximo envio ele vira um produto novo,
        /// mesmo parecido com algum produto existente.
        /// </summary>
        [HttpPut("{id:guid}/confirmar-novo")]
        public async Task<IActionResult> ConfirmarNovo(Guid id, [FromQuery] bool confirmado = true)
        {
            var imovel = await _service.ConfirmarNovoAsync(id, confirmado);
            return imovel == null ? NotFound() : Ok(imovel);
        }

        /// <summary>
        /// Importa um anúncio avulso da OLX pela URL.
        /// </summary>
        [HttpPost("importar-url")]
        public async Task<IActionResult> ImportarUrl([FromBody] ImportarUrlRequest request) =>
            Ok(await _service.ImportarPorUrlAsync(request));

        /// <summary>
        /// Inativa o imóvel (soft delete). Ele será removido do catálogo no próximo envio.
        /// </summary>
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Inativar(Guid id) =>
            await _service.InativarAsync(id) ? NoContent() : NotFound();
    }
}
