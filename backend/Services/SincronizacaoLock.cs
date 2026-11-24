using backend.Utils;

namespace backend.Services
{
    /// <summary>
    /// Garante que só uma sincronização rode por vez (manual ou automática). Registrado como singleton.
    /// </summary>
    public class SincronizacaoLock
    {
        private readonly SemaphoreSlim _semaforo = new(1, 1);

        public bool EmAndamento => _semaforo.CurrentCount == 0;

        public async Task<IDisposable> AdquirirAsync()
        {
            if (!await _semaforo.WaitAsync(TimeSpan.Zero))
                throw new RegraNegocioException("Já existe uma sincronização em andamento. Aguarde ela terminar.");
            return new Liberador(_semaforo);
        }

        private sealed class Liberador : IDisposable
        {
            private SemaphoreSlim? _semaforo;
            public Liberador(SemaphoreSlim semaforo) => _semaforo = semaforo;
            public void Dispose() => Interlocked.Exchange(ref _semaforo, null)?.Release();
        }
    }
}
