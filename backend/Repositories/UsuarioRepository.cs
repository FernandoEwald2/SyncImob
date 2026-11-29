using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly AppDbContext _context;
        public UsuarioRepository(AppDbContext context) => _context = context;

        public Task<Usuario?> GetByLoginAsync(string login) =>
            _context.Usuarios.Include(u => u.Perfil).FirstOrDefaultAsync(u => u.Login == login && u.Ativo);

        public Task<Usuario?> GetByLoginQualquerAsync(string login) =>
            _context.Usuarios.FirstOrDefaultAsync(u => u.Login == login);

        public Task<Usuario?> GetByIdAsync(Guid id) =>
            _context.Usuarios.Include(u => u.Perfil).FirstOrDefaultAsync(u => u.Id == id && u.Ativo);

        public Task<Usuario?> GetByIdQualquerAsync(Guid id) =>
            _context.Usuarios.Include(u => u.Perfil).FirstOrDefaultAsync(u => u.Id == id);

        public Task<List<Usuario>> ListarAsync() =>
            _context.Usuarios.AsNoTracking().Include(u => u.Perfil).OrderByDescending(u => u.Ativo).ThenBy(u => u.Nome).ToListAsync();

        public Task<Usuario?> GetByEmailAsync(string email) =>
            _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email && u.Ativo);

        public Task<bool> EmailEmUsoAsync(string email, Guid? exceto = null) =>
            _context.Usuarios.AnyAsync(u => u.Email == email && u.Id != exceto);

        public Task<Usuario?> GetByTokenRecuperacaoAsync(byte[] hash) =>
            _context.Usuarios.FirstOrDefaultAsync(u => u.TokenRecuperacaoHash == hash);

        public Task<int?> ObterVersaoSessaoAsync(Guid id) =>
            _context.Usuarios.AsNoTracking().Where(u => u.Id == id && u.Ativo).Select(u => (int?)u.VersaoSessao).FirstOrDefaultAsync();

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
