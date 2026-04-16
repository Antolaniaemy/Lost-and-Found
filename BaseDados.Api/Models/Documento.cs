using System.ComponentModel.DataAnnotations;

namespace BaseDados.Api.Models
{
    public class Documento
    {
        public int Id { get; set; }
        
        [Required]
        public int UserId { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string Nome { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(10)]
        public string Tipo { get; set; } = string.Empty;
        
        [Required]
        public string CaminhoArquivo { get; set; } = string.Empty;
        
        public long Tamanho { get; set; }
        
        public DateTime DataUpload { get; set; } = DateTime.UtcNow;
        
        public bool Publico { get; set; } = true;
        
        public User? User { get; set; }
    }
}