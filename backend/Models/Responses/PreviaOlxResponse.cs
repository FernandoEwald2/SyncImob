namespace backend.Models.Responses
{
    /// <summary>
    /// Resultado de um teste de leitura da OLX (nada é salvo).
    /// </summary>
    public class PreviaOlxResponse
    {
        public int Quantidade { get; set; }
        public List<string> Titulos { get; set; } = new();
    }
}
