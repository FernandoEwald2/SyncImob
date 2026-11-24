using backend.Models;
using backend.Models.Requests;
using backend.Models.Responses;

namespace backend.Mapeadores
{
    public static class ConfiguracaoMapeador
    {
        /// <summary>O token nunca sai inteiro: só se está configurado e os 4 últimos caracteres.</summary>
        public static ConfiguracaoResponse ParaResponse(this Configuracao c) => new()
        {
            MetaCatalogoId = c.MetaCatalogoId,
            TokenConfigurado = !string.IsNullOrWhiteSpace(c.MetaAccessToken),
            TokenFinal = string.IsNullOrWhiteSpace(c.MetaAccessToken) || c.MetaAccessToken.Length < 8
                ? null
                : "…" + c.MetaAccessToken[^4..],
            MetaApiVersao = c.MetaApiVersao,
            Marca = c.Marca,
            TipoFonte = c.TipoFonte.ToString(),
            OlxUrl = c.OlxUrl,
            FeedXmlUrl = c.FeedXmlUrl,
            MaxPaginas = c.MaxPaginas,
            BuscarDetalhes = c.BuscarDetalhes,
            SincronizacaoAutomatica = c.SincronizacaoAutomatica,
            IntervaloMinutos = c.IntervaloMinutos,
            UltimaExecucaoAutomaticaEm = c.UltimaExecucaoAutomaticaEm,
            AtualizadoEm = c.AtualizadoEm,
        };

        /// <summary>Copia o request para a entidade. O token é tratado no service.</summary>
        public static void AplicarEm(this ConfiguracaoUpdateRequest r, Configuracao c)
        {
            c.MetaCatalogoId = r.MetaCatalogoId?.Trim();
            c.MetaApiVersao = r.MetaApiVersao.Trim();
            c.Marca = r.Marca.Trim();
            c.TipoFonte = r.TipoFonte;
            c.OlxUrl = r.OlxUrl?.Trim();
            c.FeedXmlUrl = r.FeedXmlUrl?.Trim();
            c.MaxPaginas = r.MaxPaginas;
            c.BuscarDetalhes = r.BuscarDetalhes;
            c.SincronizacaoAutomatica = r.SincronizacaoAutomatica;
            c.IntervaloMinutos = r.IntervaloMinutos;
        }
    }
}
