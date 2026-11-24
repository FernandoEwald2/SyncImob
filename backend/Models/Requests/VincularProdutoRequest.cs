using System.ComponentModel.DataAnnotations;

namespace backend.Models.Requests
{
    /// <summary>
    /// Vincula um imóvel da OLX a um produto que já existe no catálogo do WhatsApp.
    /// Envie RetailerId vazio para desfazer o vínculo.
    /// </summary>
    public class VincularProdutoRequest
    {
        [MaxLength(100)] public string? RetailerId { get; set; }
    }
}
