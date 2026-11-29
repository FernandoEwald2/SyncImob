using backend.Models;

namespace backend.Repositories
{
    public interface IPerfilRepository
    {
        Task<List<Perfil>> ListarAsync();
        Task<Perfil?> GetByIdAsync(Guid id);
        Task<bool> NomeEmUsoAsync(string nome, Guid? ignorarId = null);
        Task<int> ContarUsuariosAsync(Guid perfilId);
        Task AddAsync(Perfil perfil);
        Task UpdateAsync(Perfil perfil);
        Task RemoveAsync(Perfil perfil);
    }
}
