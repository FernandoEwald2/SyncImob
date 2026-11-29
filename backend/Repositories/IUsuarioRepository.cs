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
        /// <summary>Usuário ativo com este e-mail (já normalizado).</summary>
        Task<Usuario?> GetByEmailAsync(string email);
        /// <summary>Outro usuário (ativo ou não) já usa este e-mail?</summary>
        Task<bool> EmailEmUsoAsync(string email, Guid? exceto = null);
        /// <summary>Dono do link de redefinição de senha (pelo hash do token).</summary>
        Task<Usuario?> GetByTokenRecuperacaoAsync(byte[] hash);
        /// <summary>Versão da sessão de um usuário ativo (null se inativo ou removido). Consulta leve, feita a cada requisição.</summary>
        Task<int?> ObterVersaoSessaoAsync(Guid id);
        Task<bool> ExisteAlgumAsync();
        Task AddAsync(Usuario usuario);
        Task UpdateAsync(Usuario usuario);
    }
}
