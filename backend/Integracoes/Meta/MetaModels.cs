using System.Text.Json.Serialization;

namespace backend.Integracoes.Meta
{
    /// <summary>Uma operação do lote (items_batch) da Graph API.</summary>
    public class ItemLoteMeta
    {
        /// <summary>UPDATE (cria ou atualiza com allow_upsert) ou DELETE.</summary>
        [JsonPropertyName("method")] public string Metodo { get; set; } = "UPDATE";
        [JsonPropertyName("data")] public Dictionary<string, object?> Dados { get; set; } = new();

        [JsonIgnore] public string RetailerId => Dados.TryGetValue("id", out var id) ? id?.ToString() ?? "" : "";
    }

    /// <summary>Produto como a Graph API devolve em /{catalog_id}/products.</summary>
    public class ProdutoCatalogoMeta
    {
        [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
        [JsonPropertyName("retailer_id")] public string? RetailerId { get; set; }
        [JsonPropertyName("name")] public string? Nome { get; set; }
        [JsonPropertyName("price")] public string? Preco { get; set; }
        [JsonPropertyName("availability")] public string? Disponibilidade { get; set; }
        [JsonPropertyName("image_url")] public string? ImagemUrl { get; set; }
        [JsonPropertyName("url")] public string? Url { get; set; }
        [JsonPropertyName("review_status")] public string? StatusRevisao { get; set; }
        [JsonPropertyName("visibility")] public string? Visibilidade { get; set; }
    }

    public class ErroItemLoteMeta
    {
        public string? RetailerId { get; set; }
        public string Mensagem { get; set; } = string.Empty;
    }

    /// <summary>Situação de um lote enviado (o processamento na Meta é assíncrono).</summary>
    public class StatusLoteMeta
    {
        public string Handle { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public bool Finalizado => Status.Equals("finished", StringComparison.OrdinalIgnoreCase);
        public int TotalErros { get; set; }
        public List<ErroItemLoteMeta> Erros { get; set; } = new();
        public List<ErroItemLoteMeta> Avisos { get; set; } = new();
    }
}
