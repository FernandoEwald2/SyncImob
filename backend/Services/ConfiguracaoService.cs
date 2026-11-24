using backend.Mapeadores;
using backend.Integracoes.Olx;
using backend.Models;
using backend.Models.Requests;
using backend.Models.Responses;
using backend.Repositories;
using backend.Utils;

namespace backend.Services
{
    public class ConfiguracaoService : IConfiguracaoService
    {
        private readonly IConfiguracaoRepository _repository;

        public ConfiguracaoService(IConfiguracaoRepository repository)
        {
            _repository = repository;
        }

        public async Task<ConfiguracaoResponse> ObterAsync() =>
            (await _repository.ObterAsync()).ParaResponse();

        public async Task<ConfiguracaoResponse> AtualizarAsync(ConfiguracaoUpdateRequest request)
        {
            if (request.TipoFonte == TipoFonteOlx.PaginaOlx && !string.IsNullOrWhiteSpace(request.OlxUrl) && !OlxService.EhUrlOlx(request.OlxUrl))
                throw new RegraNegocioException("A URL da OLX precisa começar com https:// e ser do domínio olx.com.br.");

            if (request.TipoFonte == TipoFonteOlx.FeedXml && !string.IsNullOrWhiteSpace(request.FeedXmlUrl) &&
                !(Uri.TryCreate(request.FeedXmlUrl, UriKind.Absolute, out var feed) && (feed.Scheme == Uri.UriSchemeHttps || feed.Scheme == Uri.UriSchemeHttp)))
                throw new RegraNegocioException("A URL do feed XML é inválida.");

            var config = await _repository.ObterAsync();
            request.AplicarEm(config);

            if (!string.IsNullOrWhiteSpace(request.MetaAccessToken))
                config.MetaAccessToken = request.MetaAccessToken.Trim();

            await _repository.UpdateAsync(config);
            return config.ParaResponse();
        }
    }
}
