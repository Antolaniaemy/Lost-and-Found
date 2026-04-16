namespace BaseDados.Api.Models
{
    public class Historico
    {
        public int Id { get; set; }
        public int CartaoFisicoId { get; set; }
        public CartaoFisico? CartaoFisico { get; set; } // Tornar anulável

        public int? DispositivoBLEId { get; set; }
        public DispositivoBLE? DispositivoBLE { get; set; }

        public string Acao { get; set; } = string.Empty;
        public DateTime Data { get; set; } = DateTime.UtcNow;
    }
}