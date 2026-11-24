namespace backend.Utils
{
    /// <summary>
    /// Erro esperado de regra de negócio. Vira HTTP 400 com a mensagem para o painel.
    /// </summary>
    public class RegraNegocioException : Exception
    {
        public RegraNegocioException(string message) : base(message) { }
    }
}
