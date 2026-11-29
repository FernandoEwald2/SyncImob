using System.ComponentModel.DataAnnotations;

namespace backend.Models.Requests
{
    public class LoginRequest
    {
        [Required] public string Login { get; set; } = string.Empty;

        /// <summary>MD5 da senha, em hexadecimal (o painel converte antes de enviar).</summary>
        [Required, RegularExpression(SenhaMd5.Padrao, ErrorMessage = SenhaMd5.Mensagem)]
        public string Senha { get; set; } = string.Empty;
    }

    /// <summary>A senha trafega do painel para a API já em MD5 (32 caracteres hexadecimais).</summary>
    public static class SenhaMd5
    {
        public const string Padrao = "^[0-9a-fA-F]{32}$";
        public const string Mensagem = "A senha deve ser enviada em MD5 (32 caracteres hexadecimais).";
    }
}
