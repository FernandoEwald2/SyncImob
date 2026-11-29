namespace backend.Models.Responses
{
    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public DateTime ExpiraEm { get; set; }
        public string Perfil { get; set; } = string.Empty;
        public IReadOnlyList<string> Menus { get; set; } = Array.Empty<string>();
    }
}
