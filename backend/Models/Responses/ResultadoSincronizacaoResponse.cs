namespace backend.Models.Responses
{
    public class ResultadoSincronizacaoResponse
    {
        public SincronizacaoLogResponse? Importacao { get; set; }
        public SincronizacaoLogResponse? Envio { get; set; }
    }
}
