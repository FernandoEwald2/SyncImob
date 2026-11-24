using backend.Models;

namespace backend.Repositories
{
    public interface ISincronizacaoLogRepository
    {
        Task<(List<SincronizacaoLog> Itens, int Total)> GetPagedAsync(int page, int pageSize, TipoSincronizacao? tipo);
        Task<SincronizacaoLog?> GetUltimoAsync(TipoSincronizacao tipo);
        Task AddAsync(SincronizacaoLog log);
        Task UpdateAsync(SincronizacaoLog log);
    }
}
