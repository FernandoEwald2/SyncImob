namespace backend.Models
{
    /// <summary>
    /// Histórico de cada importação da OLX ou envio ao catálogo.
    /// </summary>
    public class SincronizacaoLog : EntityBase
    {
        public TipoSincronizacao Tipo { get; set; }
        public bool Automatica { get; set; }
        public DateTime IniciadoEm { get; set; } = DateTime.UtcNow;
        public DateTime? FinalizadoEm { get; set; }
        public bool Sucesso { get; set; }
        public int Lidos { get; set; }
        public int Novos { get; set; }
        public int Atualizados { get; set; }
        public int Removidos { get; set; }
        public int Erros { get; set; }
        public string? Mensagem { get; set; }
        /// <summary>Handles de lote retornados pela Meta (separados por vírgula).</summary>
        public string? HandlesLote { get; set; }
    }
}
