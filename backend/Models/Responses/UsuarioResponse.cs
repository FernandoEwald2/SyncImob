namespace backend.Models.Responses
{
    public class UsuarioResponse
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Login { get; set; } = string.Empty;
        public string? Email { get; set; }
        public Guid PerfilId { get; set; }
        public string PerfilNome { get; set; } = string.Empty;
        public bool Ativo { get; set; }
        public DateTime CriadoEm { get; set; }
    }

    public class PerfilResponse
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public IReadOnlyList<string> Menus { get; set; } = Array.Empty<string>();
        public bool Sistema { get; set; }
        public int QuantidadeUsuarios { get; set; }
    }

    public class MenuResponse
    {
        public string Chave { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
    }

    /// <summary>Quem está logado e o que pode ver (o painel monta o menu com isso).</summary>
    public class SessaoResponse
    {
        public string Nome { get; set; } = string.Empty;
        public string Login { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string Perfil { get; set; } = string.Empty;
        public IReadOnlyList<string> Menus { get; set; } = Array.Empty<string>();
    }
}
