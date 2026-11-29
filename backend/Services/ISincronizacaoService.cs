using backend.Integracoes.Meta;
using backend.Models;
using backend.Models.Responses;

namespace backend.Services
{
    public interface ISincronizacaoService
    {
        /// <summary>Lê a OLX e atualiza a base local de imóveis.</summary>
        Task<SincronizacaoLogResponse> ImportarOlxAsync(bool automatica = false, CancellationToken ct = default);
        /// <summary>Importa os anúncios lidos pelo botão no navegador (ZAP / Viva Real / OLX).</summary>
        Task<SincronizacaoLogResponse> ImportarDoNavegadorAsync(Models.Requests.ImportarNavegadorRequest request);
        /// <summary>Envia ao catálogo do WhatsApp o que mudou desde o último envio.</summary>
        Task<SincronizacaoLogResponse> EnviarCatalogoAsync(bool automatica = false, CancellationToken ct = default);
        /// <summary>Importa da OLX e em seguida envia ao catálogo.</summary>
        Task<ResultadoSincronizacaoResponse> SincronizarTudoAsync(bool automatica = false, CancellationToken ct = default);
        Task<PreviaOlxResponse> PreviaOlxAsync(CancellationToken ct = default);
        Task<PagedResponse<SincronizacaoLogResponse>> GetLogsAsync(int page, int pageSize, TipoSincronizacao? tipo);
        Task<StatusLoteMeta> VerificarLoteAsync(string handle);
        Task<DashboardResponse> ObterDashboardAsync();
    }
}
