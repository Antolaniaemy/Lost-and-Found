using System.ComponentModel.DataAnnotations;

namespace BaseDados.Api.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome é obrigatório.")]
        [MaxLength(100, ErrorMessage = "O nome não pode ter mais de 100 caracteres.")]
        public required string FullName { get; set; }

        [Required]
        [RegularExpression(@"^[a-z0-9._%+-]+@gmail\.com$", 
            ErrorMessage = "Email deve ser no formato xxxx@gmail.com em minúsculas.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "A senha é obrigatória.")]
        [MinLength(6, ErrorMessage = "A senha deve ter pelo menos 6 caracteres.")]
        public required string PasswordHash { get; set; }

        // ✅ REMOVER ESTES CAMPOS:
        // public string Telefone { get; set; } = string.Empty;
        // public string BI { get; set; } = string.Empty;
        // public string Passaporte { get; set; } = string.Empty;
        // public string CartaConducao { get; set; } = string.Empty;

        public CartaoFisico? CartaoFisico { get; set; }
        public ICollection<DispositivoBLE> DispositivosBLE { get; set; } = new List<DispositivoBLE>();
        public ICollection<Documento> Documentos { get; set; } = new List<Documento>();
        public ICollection<TokenHabilitacao> TokensHabilitacao { get; set; } = new List<TokenHabilitacao>();

        public int FailedLoginAttempts { get; set; } = 0;
        public bool IsBlocked { get; set; } = false;
        public string DeviceId { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public int Age { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        // Models/User.cs
        public string? Telefone { get; set; }  // Número de telefone para contacto
    }
}