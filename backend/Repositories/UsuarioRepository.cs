using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly AppDbContext _context;
        public UsuarioRepository(AppDbContext context) => _context = context;

        public Task<Usuario?> GetByLoginAsync(string login) =>
            _context.Usuarios.FirstOrDefaultAsync(u => u.Login == login && u.Ativo);

        public Task<Usuario?> GetByIdAsync(Guid id) =>
            _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id && u.Ativo);

        public Task<bool> ExisteAlgumAsync() => _context.Usuarios.AnyAsync();

        public async Task AddAsync(Usuario usuario)
        {
            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Usuario usuario)
        {
            _context.Usuarios.Update(usuario);
            await _context.SaveChangesAsync();
        }
    }
}
