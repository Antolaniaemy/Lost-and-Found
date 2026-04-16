using System.ComponentModel.DataAnnotations;

public class RegisterRequest
{
    [Required(ErrorMessage = "Nome obrigatório")]
    public string FullName { get; set; } = null!;

[Required]
[RegularExpression(@"^[a-z0-9._%+-]+@gmail\.com$", 
    ErrorMessage = "Email deve ser no formato xxxx@gmail.com em minúsculas.")]
public string Email { get; set; } = string.Empty;
   

    [Required(ErrorMessage = "Password obrigatória")]
    [MinLength(8, ErrorMessage = "Mínimo 8 caracteres")]
    public string Password { get; set; } = null!;

    [Required]
    public string DeviceId { get; set; } = null!;

    [Required]
    public string Username { get; set; } = null!;

    [Required]
    public string Gender { get; set; } = null!;

    [Range(18, 120, ErrorMessage = "Tem de ter pelo menos 18 anos")]
    public int Age { get; set; }

    public string? Telefone { get; set; }
}