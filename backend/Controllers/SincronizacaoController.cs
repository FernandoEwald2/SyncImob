using backend.Middlewares;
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
    [Menu(MenusPainel.Dashboard)]
    public class SincronizacaoController : ControllerBase
    {
        private readonly ISincronizacaoService _service;

        // Importar e enviar ao catálogo não param se o navegador desistir de esperar (a Cloudflare corta em
        // 100 s): seguem até o fim no servidor e o resultado aparece no histórico. Só param se a API for desligada.
        private readonly CancellationToken _ateDesligar;

        public SincronizacaoController(ISincronizacaoService service, IHostApplicationLifetime lifetime)
        {
            _service = service;
            _ateDesligar = lifetime.ApplicationStopping;
        }

        /// <summary>
        /// Resumo para o dashboard.
        /// </summary>
        [HttpGet("dashboard")]
        public async Task<IActionResult> Dashboard() => Ok(await _service.ObterDashboardAsync());

        /// <summary>
        /// Lê a OLX e atualiza os imóveis locais (não mexe no catálogo).
        /// </summary>
        [HttpPost("importar-olx")]
        [Menu(MenusPainel.Dashboard, MenusPainel.Imoveis)]
        public async Task<IActionResult> ImportarOlx() =>
            Ok(await _service.ImportarOlxAsync(false, _ateDesligar));

        /// <summary>
        /// Recebe os anúncios lidos pelo botão no navegador, a partir da página da imobiliária
        /// na ZAP Imóveis, Viva Real ou OLX (esses sites bloqueiam a leitura direta pelo servidor).
        /// </summary>
        [HttpPost("importar-navegador")]
        [Menu(MenusPainel.Dashboard, MenusPainel.Imoveis)]
        [RequestSizeLimit(30_000_000)]
        public async Task<IActionResult> ImportarNavegador([FromBody] Models.Requests.ImportarNavegadorRequest request) =>
            Ok(await _service.ImportarDoNavegadorAsync(request));

        /// <summary>
        /// Envia as alterações pendentes para o catálogo do WhatsApp.
        /// </summary>
        [HttpPost("enviar-catalogo")]
        [Menu(MenusPainel.Dashboard, MenusPainel.Catalogo)]
        public async Task<IActionResult> EnviarCatalogo() =>
            Ok(await _service.EnviarCatalogoAsync(false, _ateDesligar));

        /// <summary>
        /// Importa da OLX e envia para o catálogo em seguida.
        /// </summary>
        [HttpPost("completa")]
        public async Task<IActionResult> Completa() =>
            Ok(await _service.SincronizarTudoAsync(false, _ateDesligar));

        /// <summary>
        /// Testa a leitura da OLX com a configuração atual (só a 1ª página, nada é salvo).
        /// </summary>
        [HttpPost("previa-olx")]
        [Menu(MenusPainel.Configuracoes)]
        public async Task<IActionResult> PreviaOlx(CancellationToken ct) =>
            Ok(await _service.PreviaOlxAsync(ct));

        /// <summary>
        /// Histórico de execuções.
        /// </summary>
        [HttpGet("logs")]
        [Menu(MenusPainel.Sincronizacoes)]
        public async Task<IActionResult> Logs([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] TipoSincronizacao? tipo = null) =>
            Ok(await _service.GetLogsAsync(page, pageSize, tipo));

        /// <summary>
        /// Consulta na Meta o resultado de um lote enviado.
        /// </summary>
        [HttpGet("lotes/{handle}")]
        [Menu(MenusPainel.Sincronizacoes)]
        public async Task<IActionResult> Lote(string handle) => Ok(await _service.VerificarLoteAsync(handle));
    }
}
