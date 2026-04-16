namespace BaseDados.Api.Models
{
    public class DispositivoBLE
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string MacAddress { get; set; } = string.Empty;
        public string DeviceType { get; set; } = string.Empty;
        public bool Ativo { get; set; } = true;
        public DateTime? UltimaVezVisto { get; set; }
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
        public string Tipo { get; set; } = "Desconhecido";
        // FK
        public int UserId { get; set; }
        public User? User { get; set; } // Tornar anulável
        
        // Navigation
        public ICollection<EventoBLE> Eventos { get; set; } = new List<EventoBLE>();
    }
}