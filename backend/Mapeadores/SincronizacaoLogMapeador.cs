using backend.Models;
using backend.Models.Responses;

namespace backend.Mapeadores
{
    public static class SincronizacaoLogMapeador
    {
        public static SincronizacaoLogResponse ParaResponse(this SincronizacaoLog l) => new()
        {
            Id = l.Id,
            Tipo = l.Tipo.ToString(),
            Automatica = l.Automatica,
            IniciadoEm = l.IniciadoEm,
            FinalizadoEm = l.FinalizadoEm,
            Sucesso = l.Sucesso,
            Lidos = l.Lidos,
            Novos = l.Novos,
            Atualizados = l.Atualizados,
            Removidos = l.Removidos,
            Erros = l.Erros,
            Mensagem = l.Mensagem,
            HandlesLote = string.IsNullOrEmpty(l.HandlesLote)
                ? new List<string>()
                : l.HandlesLote.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList(),
        };
    }
}
