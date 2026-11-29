using System.ComponentModel.DataAnnotations;

namespace backend.Models.Requests
{
    /// <summary>As duas senhas chegam em MD5. O tamanho mínimo da nova senha é conferido no painel, antes do MD5.</summary>
    public class AlterarSenhaRequest
    {
        [Required, RegularExpression(SenhaMd5.Padrao, ErrorMessage = SenhaMd5.Mensagem)]
        public string SenhaAtual { get; set; } = string.Empty;

        [Required, RegularExpression(SenhaMd5.Padrao, ErrorMessage = SenhaMd5.Mensagem)]
        public string NovaSenha { get; set; } = string.Empty;
    }
}
