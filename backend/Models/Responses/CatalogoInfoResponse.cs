namespace backend.Models.Responses
{
    public class CatalogoInfoResponse
    {
        public string Id { get; set; } = string.Empty;
        public string? Nome { get; set; }
        public int? QuantidadeProdutos { get; set; }
    }
}
