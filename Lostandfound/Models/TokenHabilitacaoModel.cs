namespace Lostandfound.Models
{
    public class TokenHabilitacaoModel
    {
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiraEm { get; set; }
        public string Mensagem { get; set; } = string.Empty;
    }
}