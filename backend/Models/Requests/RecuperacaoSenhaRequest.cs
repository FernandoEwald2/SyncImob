using System.ComponentModel.DataAnnotations;

namespace backend.Models.Requests
{
    public class EsqueciSenhaRequest
    {
        [Required(ErrorMessage = "Informe o e-mail."), MaxLength(255)]
        public string Email { get; set; } = string.Empty;
    }

    public class VerificarLinkSenhaRequest
    {
        /// <summary>Token do link recebido por e-mail (parte depois do "#").</summary>
        [Required]
        public string Token { get; set; } = string.Empty;
    }

    public class RedefinirSenhaRequest
    {
        [Required]
        public string Token { get; set; } = string.Empty;

        /// <summary>Nova senha em MD5 (como no login). O mínimo de 6 caracteres é conferido no painel.</summary>
        [Required(ErrorMessage = "Informe a nova senha."), RegularExpression(SenhaMd5.Padrao, ErrorMessage = SenhaMd5.Mensagem)]
        public string NovaSenha { get; set; } = string.Empty;
    }

    /// <summary>O próprio usuário atualiza nome e e-mail em Minha conta.</summary>
    public class MeusDadosRequest
    {
        [Required(ErrorMessage = "Informe o nome."), MaxLength(150)]
        public string Nome { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "E-mail inválido."), MaxLength(255)]
        public string? Email { get; set; }
    }
}
