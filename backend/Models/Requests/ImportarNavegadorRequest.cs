using System.ComponentModel.DataAnnotations;

namespace backend.Models.Requests
{
    /// <summary>
    /// Anúncios lidos pelo botão "Enviar ao painel" no navegador do usuário,
    /// a partir da página da imobiliária na ZAP Imóveis, Viva Real ou OLX.
    /// </summary>
    public class ImportarNavegadorRequest
    {
        /// <summary>Endereço da página onde o botão foi clicado.</summary>
        [Required, MaxLength(1000)]
        public string Origem { get; set; } = string.Empty;

        /// <summary>Páginas lidas (1, 2, 3...), cada uma com os blocos de dados estruturados dela.</summary>
        [Required, MinLength(1), MaxLength(100)]
        public List<PaginaNavegador> Paginas { get; set; } = new();

        /// <summary>
        /// Se todas as páginas foram lidas até o fim. Só nesse caso os imóveis que não
        /// apareceram são considerados fora do ar e saem do catálogo.
        /// </summary>
        public bool Completa { get; set; }
    }

    public class PaginaNavegador
    {
        /// <summary>"venda", "aluguel" ou vazio.</summary>
        [MaxLength(20)]
        public string? Transacao { get; set; }

        [Required, MaxLength(50)]
        public List<string> Jsons { get; set; } = new();
    }
}
