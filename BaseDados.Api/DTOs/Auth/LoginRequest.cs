namespace BaseDados.Api.DTOs;

public class LoginRequest
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string DeviceId { get; set; } = null!;
}