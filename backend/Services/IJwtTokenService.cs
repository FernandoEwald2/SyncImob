using backend.Models;

namespace backend.Services
{
    public interface IJwtTokenService
    {
        (string Token, DateTime ExpiraEm) Gerar(Usuario usuario);
    }
}
