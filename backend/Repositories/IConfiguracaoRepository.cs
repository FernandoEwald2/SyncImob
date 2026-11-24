using backend.Models;

namespace backend.Repositories
{
    public interface IConfiguracaoRepository
    {
        /// <summary>Retorna a configuração única, criando-a se não existir.</summary>
        Task<Configuracao> ObterAsync();
        Task UpdateAsync(Configuracao configuracao);
    }
}
