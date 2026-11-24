using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Repositories
{
    public class SincronizacaoLogRepository : ISincronizacaoLogRepository
    {
        private readonly AppDbContext _context;
        public SincronizacaoLogRepository(AppDbContext context) => _context = context;

        public async Task<(List<SincronizacaoLog> Itens, int Total)> GetPagedAsync(int page, int pageSize, TipoSincronizacao? tipo)
        {
            var query = _context.SincronizacaoLogs.AsNoTracking();
            if (tipo.HasValue) query = query.Where(l => l.Tipo == tipo.Value);

            var total = await query.CountAsync();
            var itens = await query
                .OrderByDescending(l => l.IniciadoEm)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            return (itens, total);
        }

        public Task<SincronizacaoLog?> GetUltimoAsync(TipoSincronizacao tipo) =>
            _context.SincronizacaoLogs.AsNoTracking()
                .Where(l => l.Tipo == tipo)
                .OrderByDescending(l => l.IniciadoEm)
                .FirstOrDefaultAsync();

        public async Task AddAsync(SincronizacaoLog log)
        {
            await _context.SincronizacaoLogs.AddAsync(log);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(SincronizacaoLog log)
        {
            _context.SincronizacaoLogs.Update(log);
            await _context.SaveChangesAsync();
        }
    }
}
