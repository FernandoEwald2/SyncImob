using System.ComponentModel.DataAnnotations;

namespace backend.Models.Requests
{
    public class UsuarioCriarRequest
    {
        [Required(ErrorMessage = "Informe o nome."), MaxLength(150)]
        public string Nome { get; set; } = string.Empty;

        /// <summary>Letras minúsculas, números, ponto, hífen ou sublinhado (3 a 50).</summary>
        [Required(ErrorMessage = "Informe o login."),
         RegularExpression("^[a-zA-Z0-9._-]{3,50}$", ErrorMessage = "Login: de 3 a 50 caracteres, só letras, números, ponto, hífen ou sublinhado.")]
        public string Login { get; set; } = string.Empty;

        [Required(ErrorMessage = "Escolha o perfil.")]
        public Guid PerfilId { get; set; }

        /// <summary>Opcional: para onde vai o link de "Esqueci minha senha".</summary>
        [EmailAddress(ErrorMessage = "E-mail inválido."), MaxLength(255)]
        public string? Email { get; set; }

        /// <summary>Senha inicial em MD5. O mínimo de 6 caracteres é conferido no painel.</summary>
        [Required(ErrorMessage = "Informe a senha inicial."), RegularExpression(SenhaMd5.Padrao, ErrorMessage = SenhaMd5.Mensagem)]
        public string Senha { get; set; } = string.Empty;
    }

    public class UsuarioAtualizarRequest
    {
        [Required(ErrorMessage = "Informe o nome."), MaxLength(150)]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Escolha o perfil.")]
        public Guid PerfilId { get; set; }

        public bool Ativo { get; set; } = true;

        /// <summary>Opcional: para onde vai o link de "Esqueci minha senha".</summary>
        [EmailAddress(ErrorMessage = "E-mail inválido."), MaxLength(255)]
        public string? Email { get; set; }

        /// <summary>Nova senha em MD5. Vazio = mantém a atual.</summary>
        [RegularExpression(SenhaMd5.Padrao, ErrorMessage = SenhaMd5.Mensagem)]
        public string? NovaSenha { get; set; }
    }

    public class PerfilRequest
    {
        [Required(ErrorMessage = "Informe o nome do perfil."), MaxLength(80)]
        public string Nome { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? Descricao { get; set; }

        /// <summary>Chaves dos menus liberados (dashboard, imoveis, catalogo, sincronizacoes, configuracoes, usuarios).</summary>
        public List<string> Menus { get; set; } = new();
    }
}
