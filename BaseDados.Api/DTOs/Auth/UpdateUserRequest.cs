using System.ComponentModel.DataAnnotations;

namespace BaseDados.Api.DTOs;

public class UpdateUserRequest
{
    [Required]
    [MaxLength(100)]
    public required string FullName { get; set; }
}
