using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Repositories
{
    public class PerfilRepository : IPerfilRepository
    {
        private readonly AppDbContext _context;
        public PerfilRepository(AppDbContext context) => _context = context;

        public Task<List<Perfil>> ListarAsync() =>
            _context.Perfis.AsNoTracking().Include(p => p.Usuarios).OrderByDescending(p => p.Sistema).ThenBy(p => p.Nome).ToListAsync();

        public Task<Perfil?> GetByIdAsync(Guid id) => _context.Perfis.FirstOrDefaultAsync(p => p.Id == id);

        public Task<bool> NomeEmUsoAsync(string nome, Guid? ignorarId = null) =>
            _context.Perfis.AnyAsync(p => p.Nome.ToLower() == nome.ToLower() && p.Id != ignorarId);

        public Task<int> ContarUsuariosAsync(Guid perfilId) => _context.Usuarios.CountAsync(u => u.PerfilId == perfilId);

        public async Task AddAsync(Perfil perfil)
        {
            await _context.Perfis.AddAsync(perfil);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Perfil perfil)
        {
            _context.Perfis.Update(perfil);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveAsync(Perfil perfil)
        {
            _context.Perfis.Remove(perfil);
            await _context.SaveChangesAsync();
        }
    }
}
