namespace backend.Models.Responses
{
    public class SincronizacaoLogResponse
    {
        public Guid Id { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public bool Automatica { get; set; }
        public DateTime IniciadoEm { get; set; }
        public DateTime? FinalizadoEm { get; set; }
        public bool Sucesso { get; set; }
        public int Lidos { get; set; }
        public int Novos { get; set; }
        public int Atualizados { get; set; }
        public int Removidos { get; set; }
        public int Erros { get; set; }
        public string? Mensagem { get; set; }
        public List<string> HandlesLote { get; set; } = new();
    }
}
