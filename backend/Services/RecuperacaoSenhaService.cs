using backend.Models;
using backend.Models.Requests;
using backend.Repositories;
using backend.Utils;

namespace backend.Services
{
    public interface IRecuperacaoSenhaService
    {
        Task SolicitarAsync(EsqueciSenhaRequest request);
        /// <summary>Confere o link antes de mostrar o formulário; devolve o nome do usuário.</summary>
        Task<string> VerificarLinkAsync(string? token);
        Task RedefinirAsync(RedefinirSenhaRequest request);
    }

    /// <summary>
    /// "Esqueci minha senha" (mesmo modelo do Gateway):
    ///   1. a pessoa informa o e-mail; a resposta é sempre a mesma (não revela se o e-mail existe). Se for de um
    ///      usuário ativo, ele recebe um link de uso único válido por 30 minutos; o banco guarda só o SHA-256 do token;
    ///   2. o link abre a tela de nova senha no painel;
    ///   3. a senha muda, as sessões abertas caem (VersaoSessao) e o dono recebe um e-mail avisando da troca.
    /// </summary>
    public sealed class RecuperacaoSenhaService : IRecuperacaoSenhaService
    {
        public static readonly TimeSpan ValidadeLink = TimeSpan.FromMinutes(30);
        public static readonly TimeSpan IntervaloReenvio = TimeSpan.FromMinutes(5);
        private const string MensagemLinkInvalido = "Link inválido ou expirado. Peça um novo em \"Esqueci minha senha\".";

        private readonly IUsuarioRepository _usuarios;
        private readonly IEnvioEmail _email;
        private readonly EmailSettings _config;

        public RecuperacaoSenhaService(IUsuarioRepository usuarios, IEnvioEmail email, EmailSettings config)
        {
            _usuarios = usuarios;
            _email = email;
            _config = config;
        }

        public async Task SolicitarAsync(EsqueciSenhaRequest request)
        {
            var email = EmailHelper.Normalizar(request.Email);
            var usuario = email is { Length: <= 255 } ? await _usuarios.GetByEmailAsync(email) : null;

            // E-mail desconhecido ou usuário inativo: não faz nada, e quem pediu recebe a mesma resposta.
            if (usuario?.Email == null) return;

            // Reenvio só depois de alguns minutos: o formulário não pode virar um disparador de e-mails para alguém.
            var agora = DateTime.UtcNow;
            if (usuario.TokenRecuperacaoExpiraEm is { } expira && expira - ValidadeLink + IntervaloReenvio > agora) return;

            var (token, hash) = TokenLink.Gerar();
            usuario.TokenRecuperacaoHash = hash; // um link novo invalida o anterior
            usuario.TokenRecuperacaoExpiraEm = agora + ValidadeLink;
            await _usuarios.UpdateAsync(usuario);

            // O token vai depois do "#": o navegador não envia essa parte ao servidor (não aparece em logs nem no Referer).
            var texto =
                $"Olá, {usuario.Nome},\n\n" +
                "Recebemos um pedido para redefinir a sua senha do painel SyncImob.\n" +
                $"Seu usuário é: {usuario.Login}\n\n" +
                "Para escolher uma nova senha, abra o link abaixo (vale por 30 minutos e só pode ser usado uma vez):\n\n" +
                $"{_config.UrlPainel}/redefinir-senha#{token}\n\n" +
                "Se não foi você, ignore esta mensagem: a sua senha continua a mesma.";
            EnviarEmSegundoPlano(usuario.Email, "Redefinição de senha do SyncImob", texto);
        }

        public async Task<string> VerificarLinkAsync(string? token) => (await ObterPeloLinkAsync(token)).Nome;

        public async Task RedefinirAsync(RedefinirSenhaRequest request)
        {
            var usuario = await ObterPeloLinkAsync(request.Token);

            usuario.SenhaHash = PasswordHelper.Hash(request.NovaSenha);
            usuario.TokenRecuperacaoHash = null; // uso único
            usuario.TokenRecuperacaoExpiraEm = null;
            usuario.VersaoSessao++; // derruba as sessões abertas, inclusive a de quem tinha a senha antiga
            await _usuarios.UpdateAsync(usuario);

            if (usuario.Email != null)
                EnviarEmSegundoPlano(usuario.Email, "Sua senha do SyncImob foi alterada",
                    $"Olá, {usuario.Nome},\n\n" +
                    $"A senha do seu usuário ({usuario.Login}) no painel SyncImob acabou de ser redefinida pelo link \"Esqueci minha senha\".\n\n" +
                    "Se foi você, não precisa fazer nada.\n" +
                    "Se não foi você, avise o administrador do sistema imediatamente.");
        }

        private async Task<Usuario> ObterPeloLinkAsync(string? token)
        {
            var hash = TokenLink.Hash(token);
            var usuario = hash == null ? null : await _usuarios.GetByTokenRecuperacaoAsync(hash);

            return usuario is { Ativo: true, TokenRecuperacaoExpiraEm: { } expira } && expira > DateTime.UtcNow
                ? usuario
                : throw new RegraNegocioException(MensagemLinkInvalido);
        }

        /// <summary>
        /// O envio (alguns segundos no SMTP) não segura a resposta: assim o tempo de resposta também não revela
        /// se o e-mail informado existe. O serviço de envio é singleton e não usa o banco.
        /// </summary>
        private void EnviarEmSegundoPlano(string para, string assunto, string texto) =>
            _ = Task.Run(() => _email.EnviarAsync(para, assunto, texto));
    }
}
