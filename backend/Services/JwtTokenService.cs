using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using backend.Models;
using Microsoft.IdentityModel.Tokens;

namespace backend.Services
{
    public class JwtTokenService : IJwtTokenService
    {
        public const string JwtIssuer = "syncimob";
        public const string JwtAudience = "syncimob-painel";
        public const string ClaimVersaoSessao = "sv";
        /// <summary>Minutos sem uso até a sessão expirar, quando SESSAO_MINUTOS não é informada.</summary>
        public const int MinutosPadrao = 15;

        private readonly string _secret;
        private readonly TimeSpan _validade;

        public JwtTokenService(IConfiguration configuration)
        {
            _secret = ObterSecret(configuration);
            _validade = TimeSpan.FromMinutes(ObterMinutosSessao(configuration));
        }

        /// <summary>
        /// O token vale só pelo tempo de inatividade permitido (SESSAO_MINUTOS, padrão 15). Enquanto o usuário
        /// mexe no painel, ele é renovado em Auth/renovar; parado, expira e a API passa a recusar.
        /// </summary>
        public static int ObterMinutosSessao(IConfiguration configuration)
        {
            var minutos = configuration.GetValue<int?>("SESSAO_MINUTOS") ?? MinutosPadrao;
            return Math.Clamp(minutos, 5, 720);
        }

        public (string Token, DateTime ExpiraEm) Gerar(Usuario usuario)
        {
            var expira = DateTime.UtcNow.Add(_validade);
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
                    // Redefinir a senha sobe a versão no banco e invalida este token (ver Program.cs, OnTokenValidated)
                    new Claim(ClaimVersaoSessao, usuario.VersaoSessao.ToString()),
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
