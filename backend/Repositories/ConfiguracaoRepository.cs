using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Repositories
{
    public class ConfiguracaoRepository : IConfiguracaoRepository
    {
        private readonly AppDbContext _context;
        public ConfiguracaoRepository(AppDbContext context) => _context = context;

        public async Task<Configuracao> ObterAsync()
        {
            var config = await _context.Configuracoes.OrderBy(c => c.CriadoEm).FirstOrDefaultAsync();
            if (config != null) return config;

            config = new Configuracao { Id = Guid.NewGuid() };
            await _context.Configuracoes.AddAsync(config);
            await _context.SaveChangesAsync();
            return config;
        }

        public async Task UpdateAsync(Configuracao configuracao)
        {
            configuracao.AtualizadoEm = DateTime.UtcNow;
            _context.Configuracoes.Update(configuracao);
            await _context.SaveChangesAsync();
        }
    }
}
