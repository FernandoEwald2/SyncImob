using backend.Repositories;
using backend.Services;
using backend.Utils;

namespace backend.Workers
{
    /// <summary>
    /// Executa a sincronização completa (OLX → catálogo) no intervalo definido nas configurações.
    /// Roda dentro da própria API — não precisa de serviço externo de agendamento.
    /// </summary>
    public class SincronizacaoAutomaticaWorker : BackgroundService
    {
        private static readonly TimeSpan IntervaloVerificacao = TimeSpan.FromMinutes(1);

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<SincronizacaoAutomaticaWorker> _logger;

        public SincronizacaoAutomaticaWorker(IServiceScopeFactory scopeFactory, ILogger<SincronizacaoAutomaticaWorker> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(IntervaloVerificacao);
            do
            {
                try
                {
                    await VerificarEExecutarAsync(stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (RegraNegocioException ex)
                {
                    _logger.LogInformation("Sincronização automática não executada: {Mensagem}", ex.Message);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Erro na sincronização automática");
                }
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }

        private async Task VerificarEExecutarAsync(CancellationToken ct)
        {
            using var scope = _scopeFactory.CreateScope();
            var configRepo = scope.ServiceProvider.GetRequiredService<IConfiguracaoRepository>();
            var config = await configRepo.ObterAsync();

            if (!config.SincronizacaoAutomatica) return;

            var proxima = (config.UltimaExecucaoAutomaticaEm ?? DateTime.MinValue).AddMinutes(Math.Max(15, config.IntervaloMinutos));
            if (DateTime.UtcNow < proxima) return;

            config.UltimaExecucaoAutomaticaEm = DateTime.UtcNow;
            await configRepo.UpdateAsync(config);

            _logger.LogInformation("Iniciando sincronização automática");
            var servico = scope.ServiceProvider.GetRequiredService<ISincronizacaoService>();
            await servico.SincronizarTudoAsync(automatica: true, ct);
        }
    }
}
