using backend.Models;

namespace backend.Repositories
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> GetByLoginAsync(string login);
        Task<Usuario?> GetByIdAsync(Guid id);
        Task<bool> ExisteAlgumAsync();
        Task AddAsync(Usuario usuario);
        Task UpdateAsync(Usuario usuario);
    }
}
