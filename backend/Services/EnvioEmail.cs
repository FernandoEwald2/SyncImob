using System.Net;
using System.Net.Mail;

namespace backend.Services
{
    /// <summary>
    /// Configuração do envio de e-mails, lida das variáveis do .env (SMTP_HOST etc.). SMTP com STARTTLS, por
    /// exemplo o mesmo relay usado pelo Gateway. SMTP_HOST vazio = envio desligado (só um aviso no log).
    /// </summary>
    public sealed class EmailSettings
    {
        public string Host { get; init; } = string.Empty;
        public int Porta { get; init; } = 587;
        /// <summary>Opcional: só se o servidor exigir autenticação (o relay por IP não exige).</summary>
        public string Usuario { get; init; } = string.Empty;
        public string Senha { get; init; } = string.Empty;
        /// <summary>Endereço do remetente, ex.: nao-responda@localinfo.com.br.</summary>
        public string Remetente { get; init; } = string.Empty;
        public string NomeRemetente { get; init; } = "SyncImob";
        /// <summary>Endereço público do painel, usado nos links (ex.: https://imoveis.localinfo.com.br).</summary>
        public string UrlPainel { get; init; } = string.Empty;
        /// <summary>Só desenvolvimento: com o envio desligado, escreve a mensagem (com o link) no log.</summary>
        public bool RegistrarConteudoNoLog { get; init; }

        public bool EnvioLigado => !string.IsNullOrWhiteSpace(Host) && !string.IsNullOrWhiteSpace(Remetente);

        public static EmailSettings Ler(IConfiguration c) => new()
        {
            Host = c["SMTP_HOST"]?.Trim() ?? string.Empty,
            Porta = c.GetValue<int?>("SMTP_PORTA") ?? 587,
            Usuario = c["SMTP_USUARIO"] ?? string.Empty,
            Senha = c["SMTP_SENHA"] ?? string.Empty,
            Remetente = c["EMAIL_REMETENTE"]?.Trim() ?? string.Empty,
            NomeRemetente = string.IsNullOrWhiteSpace(c["EMAIL_NOME_REMETENTE"]) ? "SyncImob" : c["EMAIL_NOME_REMETENTE"]!.Trim(),
            UrlPainel = (c["URL_PAINEL"] ?? "http://localhost:8090").Trim().TrimEnd('/'),
            RegistrarConteudoNoLog = c.GetValue<bool>("EMAIL_LOG_CONTEUDO"),
        };
    }

    public interface IEnvioEmail
    {
        bool Ligado { get; }
        Task EnviarAsync(string para, string assunto, string texto, CancellationToken cancellationToken = default);
    }

    /// <summary>Envio por SMTP com o cliente do próprio .NET (System.Net.Mail), sem pacotes externos.</summary>
    public sealed class EnvioEmailSmtp : IEnvioEmail
    {
        private readonly EmailSettings _config;
        private readonly ILogger<EnvioEmailSmtp> _logger;

        public EnvioEmailSmtp(EmailSettings config, ILogger<EnvioEmailSmtp> logger)
        {
            _config = config;
            _logger = logger;
        }

        public bool Ligado => _config.EnvioLigado;

        public async Task EnviarAsync(string para, string assunto, string texto, CancellationToken cancellationToken = default)
        {
            if (!_config.EnvioLigado)
            {
                if (_config.RegistrarConteudoNoLog)
                    _logger.LogInformation("E-mail (envio desligado) para {Para}: {Assunto}\n{Texto}", para, assunto, texto);
                else
                    _logger.LogWarning("Envio de e-mail desligado (SMTP_HOST/EMAIL_REMETENTE vazios): \"{Assunto}\" não foi enviado.", assunto);
                return;
            }

            try
            {
                using var mensagem = new MailMessage
                {
                    From = new MailAddress(_config.Remetente, _config.NomeRemetente),
                    Subject = assunto,
                    Body = texto,
                    IsBodyHtml = false,
                };
                mensagem.To.Add(para);

                // EnableSsl na porta 587 = STARTTLS: a conexão é cifrada antes de enviar qualquer dado.
                using var smtp = new SmtpClient(_config.Host, _config.Porta) { EnableSsl = true, Timeout = 15_000 };
                if (!string.IsNullOrEmpty(_config.Usuario))
                    smtp.Credentials = new NetworkCredential(_config.Usuario, _config.Senha);

                await smtp.SendMailAsync(mensagem, cancellationToken);
            }
            catch (Exception ex) when (ex is SmtpException or InvalidOperationException or FormatException)
            {
                // Não registra o destinatário nem o conteúdo: o log não deve guardar dados pessoais nem links.
                _logger.LogError(ex, "Falha ao enviar o e-mail \"{Assunto}\".", assunto);
            }
        }
    }
}
