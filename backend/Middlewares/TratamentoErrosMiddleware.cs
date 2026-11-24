using backend.Utils;

namespace backend.Middlewares
{
    /// <summary>
    /// Converte exceções em respostas JSON { message } que o painel exibe.
    /// </summary>
    public class TratamentoErrosMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<TratamentoErrosMiddleware> _logger;

        public TratamentoErrosMiddleware(RequestDelegate next, ILogger<TratamentoErrosMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (RegraNegocioException ex)
            {
                await EscreverAsync(context, StatusCodes.Status400BadRequest, ex.Message);
            }
            catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
            {
                // Cliente desistiu da requisição
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro não tratado em {Path}", context.Request.Path);
                await EscreverAsync(context, StatusCodes.Status500InternalServerError, "Erro interno do servidor.");
            }
        }

        private static async Task EscreverAsync(HttpContext context, int status, string mensagem)
        {
            if (context.Response.HasStarted) return;
            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(new { message = mensagem });
        }
    }
}
