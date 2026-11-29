using backend.Models;
using backend.Models.Requests;
using Microsoft.EntityFrameworkCore;

namespace backend.Repositories
{
    public class ImovelRepository : IImovelRepository
    {
        private readonly AppDbContext _context;
        public ImovelRepository(AppDbContext context) => _context = context;

        public async Task<(List<Imovel> Itens, int Total)> GetPagedAsync(ImovelFiltroRequest filtro)
        {
            var query = _context.Imoveis.AsNoTracking().Where(i => i.Ativo);

            if (!filtro.IncluirRemovidos)
                query = query.Where(i => !i.RemovidoNaOlx);

            if (filtro.Status.HasValue)
                query = query.Where(i => i.Status == filtro.Status.Value);

            if (filtro.SincronizarNoCatalogo.HasValue)
                query = query.Where(i => i.SincronizarNoCatalogo == filtro.SincronizarNoCatalogo.Value);

            if (!string.IsNullOrWhiteSpace(filtro.Busca))
            {
                var termo = $"%{filtro.Busca.Trim()}%";
                query = query.Where(i =>
                    EF.Functions.ILike(i.Titulo, termo) ||
                    EF.Functions.ILike(i.CodigoOlx, termo) ||
                    (i.TituloPersonalizado != null && EF.Functions.ILike(i.TituloPersonalizado, termo)) ||
                    (i.Bairro != null && EF.Functions.ILike(i.Bairro, termo)) ||
                    (i.Cidade != null && EF.Functions.ILike(i.Cidade, termo)));
            }

            var total = await query.CountAsync();
            var itens = await query
                .OrderByDescending(i => i.UltimaImportacaoEm ?? i.CriadoEm)
                .Skip((filtro.Page - 1) * filtro.PageSize)
                .Take(filtro.PageSize)
                .ToListAsync();

            return (itens, total);
        }

        public Task<Imovel?> GetByIdAsync(Guid id) =>
            _context.Imoveis.FirstOrDefaultAsync(i => i.Id == id && i.Ativo);

        public Task<Imovel?> GetByCodigoOlxAsync(string codigo) =>
            _context.Imoveis.FirstOrDefaultAsync(i => i.CodigoOlx == codigo);

        public Task<Dictionary<string, Imovel>> GetTodosPorCodigoAsync() =>
            _context.Imoveis.ToDictionaryAsync(i => i.CodigoOlx);

        public Task<List<Imovel>> GetParaEnvioAsync() =>
            _context.Imoveis
                .Where(i => i.Status == StatusImovel.Pendente || i.Status == StatusImovel.Erro)
                .ToListAsync();

        public Task<List<Imovel>> GetSemProdutoNoCatalogoAsync() =>
            _context.Imoveis
                .Where(i => i.Ativo && !i.RemovidoNaOlx && i.SincronizarNoCatalogo &&
                            i.HashEnviado == null && i.RetailerIdVinculado == null && !i.ConfirmadoNovo)
                .OrderBy(i => i.Titulo)
                .ToListAsync();

        public async Task<Dictionary<string, Imovel>> GetMapaRetailerIdsAsync()
        {
            var imoveis = await _context.Imoveis.AsNoTracking()
                .Where(i => i.Ativo && !i.RemovidoNaOlx)
                .ToListAsync();
            return imoveis
                .GroupBy(i => i.RetailerId)
                .ToDictionary(g => g.Key, g => g.First());
        }

        public async Task<Dictionary<StatusImovel, int>> ContarPorStatusAsync()
        {
            var grupos = await _context.Imoveis.AsNoTracking()
                .Where(i => i.Ativo && !i.RemovidoNaOlx)
                .GroupBy(i => i.Status)
                .Select(g => new { g.Key, Total = g.Count() })
                .ToListAsync();
            return grupos.ToDictionary(g => g.Key, g => g.Total);
        }

        public Task<int> ContarRemovidosNaOlxAsync() =>
            _context.Imoveis.CountAsync(i => i.Ativo && i.RemovidoNaOlx);

        public async Task AddAsync(Imovel imovel) => await _context.Imoveis.AddAsync(imovel);

        public Task SaveChangesAsync() => _context.SaveChangesAsync();
    }
}
