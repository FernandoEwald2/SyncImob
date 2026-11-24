namespace backend.Models.Responses
{
    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public DateTime ExpiraEm { get; set; }
    }
}
