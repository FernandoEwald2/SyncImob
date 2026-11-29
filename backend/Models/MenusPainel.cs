namespace backend.Models
{
    /// <summary>
    /// Menus do painel. Cada perfil libera uma lista destas chaves; a API confere a mesma chave em cada endpoint
    /// (atributo <see cref="backend.Middlewares.MenuAttribute"/>), então esconder o menu não é a única proteção.
    /// </summary>
    public static class MenusPainel
    {
        public const string Dashboard = "dashboard";
        public const string Imoveis = "imoveis";
        public const string Catalogo = "catalogo";
        public const string Sincronizacoes = "sincronizacoes";
        public const string Configuracoes = "configuracoes";
        public const string Usuarios = "usuarios";

        /// <summary>Todos os menus, na ordem do painel, com o nome e o que cada um permite.</summary>
        public static readonly IReadOnlyList<(string Chave, string Nome, string Descricao)> Todos = new[]
        {
            (Dashboard, "Dashboard", "Resumo, ler da ZAP e enviar ao catálogo"),
            (Imoveis, "Imóveis", "Ver e ajustar os imóveis, importar anúncios"),
            (Catalogo, "Catálogo WhatsApp", "Produtos do catálogo e conferência de duplicados"),
            (Sincronizacoes, "Sincronizações", "Histórico de leituras e envios"),
            (Configuracoes, "Configurações", "Origem dos anúncios, catálogo da Meta e automação"),
            (Usuarios, "Usuários e perfis", "Cadastrar usuários e definir o que cada perfil acessa"),
        };

        public static bool Existe(string chave) => Todos.Any(m => m.Chave == chave);
    }
}
