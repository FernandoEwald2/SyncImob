using backend.Models;

namespace backend.Repositories
{
    public interface IUsuarioRepository
    {
        /// <summary>Só usuários ativos (login).</summary>
        Task<Usuario?> GetByLoginAsync(string login);
        /// <summary>Qualquer usuário, ativo ou não, sem o perfil (redefinição de senha pelo .env, login repetido).</summary>
        Task<Usuario?> GetByLoginQualquerAsync(string login);
        /// <summary>Só usuários ativos, com o perfil.</summary>
        Task<Usuario?> GetByIdAsync(Guid id);
        /// <summary>Qualquer usuário, com o perfil (tela de cadastro).</summary>
        Task<Usuario?> GetByIdQualquerAsync(Guid id);
        Task<List<Usuario>> ListarAsync();
        Task<bool> ExisteAlgumAsync();
        Task AddAsync(Usuario usuario);
        Task UpdateAsync(Usuario usuario);
    }
}
