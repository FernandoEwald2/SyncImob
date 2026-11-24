using System.ComponentModel.DataAnnotations;

namespace backend.Models.Requests
{
    public class AlterarSenhaRequest
    {
        [Required] public string SenhaAtual { get; set; } = string.Empty;
        [Required, MinLength(6)] public string NovaSenha { get; set; } = string.Empty;
    }
}
