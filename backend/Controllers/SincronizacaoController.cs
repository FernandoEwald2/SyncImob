using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    /// <summary>
    /// Execução manual das sincronizações e histórico.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SincronizacaoController : ControllerBase
    {
        private readonly ISincronizacaoService _service;
        public SincronizacaoController(ISincronizacaoService service) => _service = service;

        /// <summary>
        /// Resumo para o dashboard.
        /// </summary>
        [HttpGet("dashboard")]
        public async Task<IActionResult> Dashboard() => Ok(await _service.ObterDashboardAsync());

        /// <summary>
        /// Lê a OLX e atualiza os imóveis locais (não mexe no catálogo).
        /// </summary>
        [HttpPost("importar-olx")]
        public async Task<IActionResult> ImportarOlx(CancellationToken ct) =>
            Ok(await _service.ImportarOlxAsync(false, ct));

        /// <summary>
        /// Envia as alterações pendentes para o catálogo do WhatsApp.
        /// </summary>
        [HttpPost("enviar-catalogo")]
        public async Task<IActionResult> EnviarCatalogo(CancellationToken ct) =>
            Ok(await _service.EnviarCatalogoAsync(false, ct));

        /// <summary>
        /// Importa da OLX e envia para o catálogo em seguida.
        /// </summary>
        [HttpPost("completa")]
        public async Task<IActionResult> Completa(CancellationToken ct) =>
            Ok(await _service.SincronizarTudoAsync(false, ct));

        /// <summary>
        /// Testa a leitura da OLX com a configuração atual (só a 1ª página, nada é salvo).
        /// </summary>
        [HttpPost("previa-olx")]
        public async Task<IActionResult> PreviaOlx(CancellationToken ct) =>
            Ok(await _service.PreviaOlxAsync(ct));

        /// <summary>
        /// Histórico de execuções.
        /// </summary>
        [HttpGet("logs")]
        public async Task<IActionResult> Logs([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] TipoSincronizacao? tipo = null) =>
            Ok(await _service.GetLogsAsync(page, pageSize, tipo));

        /// <summary>
        /// Consulta na Meta o resultado de um lote enviado.
        /// </summary>
        [HttpGet("lotes/{handle}")]
        public async Task<IActionResult> Lote(string handle) => Ok(await _service.VerificarLoteAsync(handle));
    }
}
