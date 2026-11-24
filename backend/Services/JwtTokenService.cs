using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using backend.Models;
using Microsoft.IdentityModel.Tokens;

namespace backend.Services
{
    public class JwtTokenService : IJwtTokenService
    {
        public const string JwtIssuer = "whatsappsheila";
        public const string JwtAudience = "whatsappsheila-painel";
        private static readonly TimeSpan Validade = TimeSpan.FromHours(12);

        private readonly string _secret;

        public JwtTokenService(IConfiguration configuration)
        {
            _secret = ObterSecret(configuration);
        }

        public (string Token, DateTime ExpiraEm) Gerar(Usuario usuario)
        {
            var expira = DateTime.UtcNow.Add(Validade);
            var credenciais = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secret)), SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: JwtIssuer,
                audience: JwtAudience,
                claims: new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                    new Claim(ClaimTypes.Name, usuario.Nome),
                    new Claim("login", usuario.Login),
                },
                expires: expira,
                signingCredentials: credenciais);

            return (new JwtSecurityTokenHandler().WriteToken(token), expira);
        }

        /// <summary>
        /// Lê a chave do JWT da variável JWT_SECRET (ou Jwt:Secret no appsettings).
        /// </summary>
        public static string ObterSecret(IConfiguration configuration)
        {
            var secret = configuration["JWT_SECRET"] ?? configuration["Jwt:Secret"];
            if (string.IsNullOrWhiteSpace(secret) || secret.Length < 32)
                throw new InvalidOperationException(
                    "JWT_SECRET não definida ou muito curta (mínimo 32 caracteres). Defina a variável de ambiente JWT_SECRET.");
            return secret;
        }
    }
}
