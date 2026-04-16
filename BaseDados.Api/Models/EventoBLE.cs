namespace BaseDados.Api.Models
{
    public class EventoBLE
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int? DispositivoBLEId { get; set; }
        public DispositivoBLE? DispositivoBLE { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public DateTime Data { get; set; }
        public int? Rssi { get; set; }
        public string? Descricao { get; set; }
        public User? User { get; set; } // Tornar anulável
    }
}