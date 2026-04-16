using System.ComponentModel.DataAnnotations;

namespace BaseDados.Api.Models
{
    public class CartaoFisico
    {
        public int Id { get; set; }

        [Required]
        public string NtagUid { get; set; } = string.Empty;

        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

        // 🔗 User
        public int UserId { get; set; }
        public User? User { get; set; } // Tornar anulável
        
        // 🔗 Cartões virtuais
        public ICollection<CartaoVirtual> CartoesVirtuais { get; set; } = new List<CartaoVirtual>(); // Inicializar
        public bool Bloqueado { get; set; }
    }
}