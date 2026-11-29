namespace backend.Models.Responses
{
    public class DashboardResponse
    {
        public int TotalImoveis { get; set; }
        public int Sincronizados { get; set; }
        public int Pendentes { get; set; }
        public int ComErro { get; set; }
        public int Ignorados { get; set; }
        public int RemovidosNaOlx { get; set; }
        public bool CatalogoConfigurado { get; set; }
        public bool OlxConfigurada { get; set; }
        /// <summary>Os anúncios chegam pelo botão no navegador (ZAP / Viva Real / OLX).</summary>
        public bool FonteNavegador { get; set; }
        public bool SincronizacaoAutomatica { get; set; }
        public bool SincronizacaoEmAndamento { get; set; }
        public SincronizacaoLogResponse? UltimaImportacao { get; set; }
        public SincronizacaoLogResponse? UltimoEnvio { get; set; }
    }
}
