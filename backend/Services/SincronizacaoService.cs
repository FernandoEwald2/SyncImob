using backend.Mapeadores;
using backend.Integracoes.Meta;
using backend.Integracoes.Olx;
using backend.Models;
using backend.Models.Requests;
using backend.Models.Responses;
using backend.Repositories;
using backend.Utils;

namespace backend.Services
{
    /// <summary>
    /// Orquestra o fluxo OLX → base local → catálogo do WhatsApp Business.
    /// </summary>
    public class SincronizacaoService : ISincronizacaoService
    {
        private static readonly TimeSpan PausaVerificacaoLote = TimeSpan.FromSeconds(3);
        private const int TentativasVerificacaoLote = 5;

        private readonly IImovelRepository _imoveis;
        private readonly IConfiguracaoRepository _configuracao;
        private readonly ISincronizacaoLogRepository _logs;
        private readonly IOlxService _olx;
        private readonly IMetaCatalogoClient _meta;
        private readonly SincronizacaoLock _lock;
        private readonly ILogger<SincronizacaoService> _logger;

        public SincronizacaoService(
            IImovelRepository imoveis,
            IConfiguracaoRepository configuracao,
            ISincronizacaoLogRepository logs,
            IOlxService olx,
            IMetaCatalogoClient meta,
            SincronizacaoLock @lock,
            ILogger<SincronizacaoService> logger)
        {
            _imoveis = imoveis;
            _configuracao = configuracao;
            _logs = logs;
            _olx = olx;
            _meta = meta;
            _lock = @lock;
            _logger = logger;
        }

        public async Task<SincronizacaoLogResponse> ImportarOlxAsync(bool automatica = false, CancellationToken ct = default)
        {
            using var _ = await _lock.AdquirirAsync();
            return (await ExecutarImportacaoAsync(automatica, ct)).ParaResponse();
        }

        public async Task<SincronizacaoLogResponse> ImportarDoNavegadorAsync(ImportarNavegadorRequest request)
        {
            if (!LeitorNavegador.OrigemPermitida(request.Origem))
                throw new RegraNegocioException("Os anúncios precisam vir de uma página https da ZAP Imóveis, Viva Real ou OLX.");

            var anuncios = LeitorNavegador.Extrair(request);
            using var _ = await _lock.AdquirirAsync();
            return (await ImportarAnunciosAsync(false, () => Task.FromResult(anuncios), request.Completa)).ParaResponse();
        }

        public async Task<SincronizacaoLogResponse> EnviarCatalogoAsync(bool automatica = false, CancellationToken ct = default)
        {
            using var _ = await _lock.AdquirirAsync();
            return (await ExecutarEnvioAsync(automatica, ct)).ParaResponse();
        }

        public async Task<ResultadoSincronizacaoResponse> SincronizarTudoAsync(bool automatica = false, CancellationToken ct = default)
        {
            using var _ = await _lock.AdquirirAsync();
            var config = await _configuracao.ObterAsync();

            // Com o botão do navegador, a leitura dos anúncios é feita pelo usuário: aqui só envia
            var importacao = config.TipoFonte == TipoFonteOlx.Navegador ? null : await ExecutarImportacaoAsync(automatica, ct);
            var envio = await ExecutarEnvioAsync(automatica, ct);
            return new ResultadoSincronizacaoResponse
            {
                Importacao = importacao?.ParaResponse(),
                Envio = envio.ParaResponse(),
            };
        }

        public async Task<PreviaOlxResponse> PreviaOlxAsync(CancellationToken ct = default)
        {
            var config = await _configuracao.ObterAsync();
            // Prévia rápida: só a primeira página e sem abrir cada anúncio
            config.MaxPaginas = 1;
            config.BuscarDetalhes = false;
            var anuncios = await _olx.ObterAnunciosAsync(config, ct);
            return new PreviaOlxResponse
            {
                Quantidade = anuncios.Count,
                Titulos = anuncios.Take(10).Select(a => a.Titulo).ToList()
            };
        }

        public async Task<PagedResponse<SincronizacaoLogResponse>> GetLogsAsync(int page, int pageSize, TipoSincronizacao? tipo)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);
            var (itens, total) = await _logs.GetPagedAsync(page, pageSize, tipo);
            return new PagedResponse<SincronizacaoLogResponse>
            {
                Items = itens.Select(l => l.ParaResponse()).ToList(),
                Page = page,
                PageSize = pageSize,
                TotalItems = total
            };
        }

        public async Task<StatusLoteMeta> VerificarLoteAsync(string handle) =>
            await _meta.VerificarLoteAsync(await _configuracao.ObterAsync(), handle);

        public async Task<DashboardResponse> ObterDashboardAsync()
        {
            var config = await _configuracao.ObterAsync();
            var porStatus = await _imoveis.ContarPorStatusAsync();
            int Qtd(StatusImovel s) => porStatus.TryGetValue(s, out var v) ? v : 0;

            var ultimaImportacao = await _logs.GetUltimoAsync(TipoSincronizacao.ImportacaoOlx);
            var ultimoEnvio = await _logs.GetUltimoAsync(TipoSincronizacao.EnvioCatalogo);

            return new DashboardResponse
            {
                TotalImoveis = porStatus.Values.Sum(),
                Sincronizados = Qtd(StatusImovel.Sincronizado),
                Pendentes = Qtd(StatusImovel.Pendente),
                ComErro = Qtd(StatusImovel.Erro),
                Ignorados = Qtd(StatusImovel.Ignorado),
                RemovidosNaOlx = await _imoveis.ContarRemovidosNaOlxAsync(),
                CatalogoConfigurado = !string.IsNullOrWhiteSpace(config.MetaCatalogoId) && !string.IsNullOrWhiteSpace(config.MetaAccessToken),
                OlxConfigurada = config.TipoFonte switch
                {
                    TipoFonteOlx.FeedXml => !string.IsNullOrWhiteSpace(config.FeedXmlUrl),
                    TipoFonteOlx.Navegador => true,
                    _ => !string.IsNullOrWhiteSpace(config.OlxUrl),
                },
                FonteNavegador = config.TipoFonte == TipoFonteOlx.Navegador,
                SincronizacaoAutomatica = config.SincronizacaoAutomatica,
                SincronizacaoEmAndamento = _lock.EmAndamento,
                UltimaImportacao = ultimaImportacao == null ? null : ultimaImportacao.ParaResponse(),
                UltimoEnvio = ultimoEnvio == null ? null : ultimoEnvio.ParaResponse(),
            };
        }

        // ------------------------------------------------------------------
        // Importação OLX → base local
        // ------------------------------------------------------------------
        private async Task<SincronizacaoLog> ExecutarImportacaoAsync(bool automatica, CancellationToken ct)
        {
            var config = await _configuracao.ObterAsync();
            return await ImportarAnunciosAsync(automatica, () => _olx.ObterAnunciosAsync(config, ct), permitirRemocao: true);
        }

        /// <summary>Grava na base os anúncios lidos (de qualquer fonte).</summary>
        /// <param name="automatica">Se foi disparada pela sincronização automática.</param>
        /// <param name="lerAnuncios">Leitura dos anúncios.</param>
        /// <param name="permitirRemocao">Se os imóveis que não vieram na leitura devem ser considerados fora do ar.</param>
        private async Task<SincronizacaoLog> ImportarAnunciosAsync(bool automatica, Func<Task<List<AnuncioOlx>>> lerAnuncios, bool permitirRemocao)
        {
            var log = await IniciarLogAsync(TipoSincronizacao.ImportacaoOlx, automatica);
            try
            {
                var anuncios = await lerAnuncios();
                log.Lidos = anuncios.Count;

                if (anuncios.Count == 0)
                {
                    // Não remove nada: uma leitura vazia quase sempre é falha/bloqueio, não "zero anúncios"
                    return await FinalizarLogAsync(log, false,
                        "Nenhum anúncio encontrado. Confira a URL nas configurações. Nenhum imóvel foi removido.");
                }

                var existentes = await _imoveis.GetTodosPorCodigoAsync();
                var codigosLidos = new HashSet<string>();

                foreach (var anuncio in anuncios)
                {
                    codigosLidos.Add(anuncio.Codigo);

                    if (!existentes.TryGetValue(anuncio.Codigo, out var imovel))
                    {
                        imovel = new Imovel { Id = Guid.NewGuid() };
                        ImovelRegras.AplicarAnuncio(imovel, anuncio);
                        ImovelRegras.AtualizarStatus(imovel);
                        await _imoveis.AddAsync(imovel);
                        existentes[anuncio.Codigo] = imovel;
                        log.Novos++;
                        continue;
                    }

                    var hashAntes = imovel.HashConteudo;
                    var estavaRemovido = imovel.RemovidoNaOlx;
                    ImovelRegras.AplicarAnuncio(imovel, anuncio);
                    ImovelRegras.AtualizarStatus(imovel);
                    if (imovel.HashConteudo != hashAntes || estavaRemovido) log.Atualizados++;
                }

                // Anúncios que sumiram da OLX saem do catálogo
                foreach (var imovel in existentes.Values.Where(i => permitirRemocao && i.Ativo && !i.RemovidoNaOlx && !codigosLidos.Contains(i.CodigoOlx)))
                {
                    imovel.RemovidoNaOlx = true;
                    ImovelRegras.AtualizarStatus(imovel);
                    log.Removidos++;
                }

                await _imoveis.SaveChangesAsync();
                return await FinalizarLogAsync(log, true,
                    $"{log.Lidos} anúncios lidos: {log.Novos} novos, {log.Atualizados} alterados, {log.Removidos} saíram do ar.");
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Falha na importação da OLX");
                log.Erros++;
                return await FinalizarLogAsync(log, false, MensagemErro(ex));
            }
        }

        // ------------------------------------------------------------------
        // Envio base local → catálogo do WhatsApp (Meta)
        // ------------------------------------------------------------------
        private async Task<SincronizacaoLog> ExecutarEnvioAsync(bool automatica, CancellationToken ct)
        {
            var log = await IniciarLogAsync(TipoSincronizacao.EnvioCatalogo, automatica);
            try
            {
                var config = await _configuracao.ObterAsync();
                var candidatos = await _imoveis.GetParaEnvioAsync();
                log.Lidos = candidatos.Count;

                var possiveisDuplicados = await BloquearPossiveisDuplicadosAsync(config, candidatos, ct);
                log.Erros += possiveisDuplicados.Count;

                var operacoes = new List<ItemLoteMeta>();
                var atualizacoes = new Dictionary<string, Imovel>();
                var remocoes = new Dictionary<string, Imovel>();
                var idsAntigos = new Dictionary<string, Imovel>();

                foreach (var imovel in candidatos)
                {
                    if (possiveisDuplicados.Contains(imovel.Id)) continue;

                    if (!string.IsNullOrWhiteSpace(imovel.RetailerIdAnterior) && imovel.RetailerIdAnterior != imovel.RetailerId)
                    {
                        operacoes.Add(MetaProdutoBuilder.MontarRemocao(imovel.RetailerIdAnterior));
                        idsAntigos[imovel.RetailerIdAnterior] = imovel;
                    }

                    if (ImovelRegras.DeveEstarNoCatalogo(imovel))
                    {
                        try
                        {
                            operacoes.Add(MetaProdutoBuilder.MontarAtualizacao(imovel, config));
                            atualizacoes[imovel.RetailerId] = imovel;
                        }
                        catch (RegraNegocioException ex)
                        {
                            MarcarErro(imovel, ex.Message);
                            log.Erros++;
                        }
                    }
                    else if (imovel.HashEnviado != null)
                    {
                        operacoes.Add(MetaProdutoBuilder.MontarRemocao(imovel.RetailerId));
                        remocoes[imovel.RetailerId] = imovel;
                    }
                    else
                    {
                        ImovelRegras.AtualizarStatus(imovel);
                    }
                }

                if (operacoes.Count == 0)
                {
                    await _imoveis.SaveChangesAsync();
                    return await FinalizarLogAsync(log, log.Erros == 0,
                        log.Erros == 0 ? "Nada para enviar: o catálogo já está atualizado." : $"{log.Erros} imóvel(is) com erro de dados.");
                }

                List<string> handles;
                try
                {
                    handles = await _meta.EnviarLoteAsync(config, operacoes, ct);
                }
                catch (RegraNegocioException ex)
                {
                    foreach (var imovel in atualizacoes.Values.Concat(remocoes.Values)) MarcarErro(imovel, ex.Message);
                    log.Erros += atualizacoes.Count + remocoes.Count;
                    await _imoveis.SaveChangesAsync();
                    return await FinalizarLogAsync(log, false, ex.Message);
                }

                log.HandlesLote = string.Join(",", handles);
                var errosPorId = await AguardarResultadoLotesAsync(config, handles, ct);
                var agora = DateTime.UtcNow;

                foreach (var (retailerId, imovel) in idsAntigos)
                {
                    if (!errosPorId.ContainsKey(retailerId)) imovel.RetailerIdAnterior = null;
                }

                foreach (var (retailerId, imovel) in atualizacoes)
                {
                    if (errosPorId.TryGetValue(retailerId, out var erro))
                    {
                        MarcarErro(imovel, erro);
                        log.Erros++;
                        continue;
                    }
                    // Hash do que acabou de ir para a Meta (o gravado na importação pode ter outro formato)
                    imovel.HashEnviado = ImovelRegras.CalcularHash(imovel);
                    imovel.UltimaSincronizacaoEm = agora;
                    imovel.UltimoErro = null;
                    ImovelRegras.AtualizarStatus(imovel);
                    log.Atualizados++;
                }

                foreach (var (retailerId, imovel) in remocoes)
                {
                    if (errosPorId.TryGetValue(retailerId, out var erro))
                    {
                        MarcarErro(imovel, erro);
                        log.Erros++;
                        continue;
                    }
                    imovel.HashEnviado = null;
                    imovel.UltimaSincronizacaoEm = agora;
                    imovel.UltimoErro = null;
                    ImovelRegras.AtualizarStatus(imovel);
                    log.Removidos++;
                }

                await _imoveis.SaveChangesAsync();
                return await FinalizarLogAsync(log, log.Erros == 0,
                    $"{log.Atualizados} enviado(s)/atualizado(s), {log.Removidos} removido(s), {log.Erros} com erro.");
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Falha no envio ao catálogo");
                log.Erros++;
                return await FinalizarLogAsync(log, false, MensagemErro(ex));
            }
        }

        /// <summary>
        /// A Meta processa os lotes de forma assíncrona. Espera alguns segundos pelo resultado
        /// para marcar os itens rejeitados. Se demorar mais, considera enviado
        /// (o handle fica no histórico para conferência).
        /// </summary>
        private async Task<Dictionary<string, string>> AguardarResultadoLotesAsync(Configuracao config, List<string> handles, CancellationToken ct)
        {
            var erros = new Dictionary<string, string>();

            foreach (var handle in handles)
            {
                for (var tentativa = 0; tentativa < TentativasVerificacaoLote; tentativa++)
                {
                    await Task.Delay(PausaVerificacaoLote, ct);
                    try
                    {
                        var status = await _meta.VerificarLoteAsync(config, handle, ct);
                        if (!status.Finalizado) continue;

                        foreach (var e in status.Erros.Where(e => !string.IsNullOrWhiteSpace(e.RetailerId)))
                            erros[e.RetailerId!] = e.Mensagem;
                        break;
                    }
                    catch (RegraNegocioException ex)
                    {
                        _logger.LogWarning("Não foi possível verificar o lote {Handle}: {Mensagem}", handle, ex.Message);
                        break;
                    }
                }
            }

            return erros;
        }

        /// <summary>
        /// Antes de criar produtos novos, confere se o imóvel já não está no catálogo
        /// (cadastrado à mão no WhatsApp). Os prováveis duplicados não são enviados e ficam
        /// com erro até o usuário vincular ou confirmar que é outro imóvel.
        /// </summary>
        private async Task<HashSet<Guid>> BloquearPossiveisDuplicadosAsync(Configuracao config, List<Imovel> candidatos, CancellationToken ct)
        {
            var novos = candidatos
                .Where(i => ImovelRegras.DeveEstarNoCatalogo(i) && i.HashEnviado == null &&
                            string.IsNullOrWhiteSpace(i.RetailerIdVinculado) && !i.ConfirmadoNovo)
                .ToList();
            if (novos.Count == 0) return new HashSet<Guid>();

            var produtos = await _meta.ListarProdutosAsync(config, ct);
            var nossos = (await _imoveis.GetMapaRetailerIdsAsync()).Keys.ToHashSet();
            var livres = produtos.Where(p => p.RetailerId == null || !nossos.Contains(p.RetailerId)).ToList();

            var bloqueados = new HashSet<Guid>();
            foreach (var s in ConciliacaoRegras.Sugerir(novos, livres))
            {
                MarcarErro(s.Imovel,
                    $"Pode já estar no catálogo como \"{s.Produto.Nome}\" ({string.Join(", ", s.Motivos)}). " +
                    "Confira em Catálogo WhatsApp → Conferir duplicados.");
                bloqueados.Add(s.Imovel.Id);
            }
            return bloqueados;
        }

        private static void MarcarErro(Imovel imovel, string mensagem)
        {
            imovel.Status = StatusImovel.Erro;
            imovel.UltimoErro = mensagem.Length > 2000 ? mensagem[..2000] : mensagem;
            imovel.AtualizadoEm = DateTime.UtcNow;
        }

        private async Task<SincronizacaoLog> IniciarLogAsync(TipoSincronizacao tipo, bool automatica)
        {
            var log = new SincronizacaoLog
            {
                Id = Guid.NewGuid(),
                Tipo = tipo,
                Automatica = automatica,
                IniciadoEm = DateTime.UtcNow
            };
            await _logs.AddAsync(log);
            return log;
        }

        private async Task<SincronizacaoLog> FinalizarLogAsync(SincronizacaoLog log, bool sucesso, string mensagem)
        {
            log.Sucesso = sucesso;
            log.Mensagem = mensagem.Length > 4000 ? mensagem[..4000] : mensagem;
            log.FinalizadoEm = DateTime.UtcNow;
            await _logs.UpdateAsync(log);
            return log;
        }

        private static string MensagemErro(Exception ex) =>
            ex is RegraNegocioException ? ex.Message : $"Erro inesperado: {ex.Message}";
    }
}
