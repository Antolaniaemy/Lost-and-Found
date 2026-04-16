namespace BaseDados.Api.Models
{
    public class TokenHabilitacao
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Token { get; set; } = string.Empty;
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
        public DateTime ExpiraEm { get; set; }
        public bool Usado { get; set; } = false;
        
        public User? User { get; set; }
    }
}