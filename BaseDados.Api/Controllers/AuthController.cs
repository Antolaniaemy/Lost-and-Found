using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BaseDados.Api.Data;
using BaseDados.Api.Models;
using BaseDados.Api.DTOs;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.RegularExpressions;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(AppDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

   [HttpPost("login")]
public async Task<IActionResult> Login([FromBody] LoginRequest dto)
{
    // 1️⃣ Validar dados
    if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
        return BadRequest("Email e password são obrigatórios");

    // 2️⃣ Procurar utilizador
    var user = await _context.Users
        .Include(u => u.DispositivosBLE)
        .FirstOrDefaultAsync(u => u.Email == dto.Email);

    if (user == null)
        return Unauthorized("Email ou password inválidos");
        
    if (user.IsBlocked)
        return Unauthorized("Conta bloqueada. Contacte o administrador.");

    // Verificar se o dispositivo já está associado a outro user
    var dispositivoExistente = await _context.DispositivosBLE
        .Include(d => d.User)
        .FirstOrDefaultAsync(d => d.MacAddress == dto.DeviceId);

    if (dispositivoExistente != null && dispositivoExistente.UserId != user.Id)
    {
        return Unauthorized(new { 
            mensagem = "Este dispositivo já está associado a outra conta. Use a opção 'Remover dispositivo' na outra conta primeiro.",
            codigo = "DISPOSITIVO_EM_USO"
        });
    }

    if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
    {
        user.FailedLoginAttempts++;

        if (user.FailedLoginAttempts >= 4)
        {
            user.IsBlocked = true;
        }

        await _context.SaveChangesAsync();
        return Unauthorized("Email ou password inválidos");
    }

    // Reset se login correto
    user.FailedLoginAttempts = 0;
    await _context.SaveChangesAsync();

    // Se o dispositivo não existe, criar entrada para ele
    if (dispositivoExistente == null)
    {
        var novoDispositivo = new DispositivoBLE
        {
            Nome = $"Dispositivo {dto.DeviceId[^4..]}", // Últimos 4 caracteres do MAC
            MacAddress = dto.DeviceId,
            DeviceType = "Mobile",
            UserId = user.Id,
            Ativo = true,
            UltimaVezVisto = DateTime.UtcNow
        };
        _context.DispositivosBLE.Add(novoDispositivo);
        await _context.SaveChangesAsync();
    }
    else
    {
        // Atualizar última vez visto
        dispositivoExistente.UltimaVezVisto = DateTime.UtcNow;
        await _context.SaveChangesAsync();
    }

    // Gerar JWT
    var jwtKey = _configuration["Jwt:Key"];
    var jwtIssuer = _configuration["Jwt:Issuer"];
    var jwtAudience = _configuration["Jwt:Audience"];

    if (string.IsNullOrEmpty(jwtKey))
        return StatusCode(500, "JWT Key não configurada");

    var claims = new[]
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim("DeviceId", dto.DeviceId)
    };

    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    var token = new JwtSecurityToken(
        issuer: jwtIssuer,
        audience: jwtAudience,
        claims: claims,
        expires: DateTime.UtcNow.AddHours(2),
        signingCredentials: creds
    );

    var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

    return Ok(new
    {
        token = tokenString,
        user.Id,
        user.FullName,
        user.Email,
        dispositivo = new
        {
            dispositivoExistente?.Id,
            dispositivoExistente?.MacAddress
        }
    });
}
[HttpPost("unlock")]
public async Task<IActionResult> Unlock(string email)
{
    var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

    if (user == null)
        return NotFound();

    user.IsBlocked = false;
    user.FailedLoginAttempts = 0;

    await _context.SaveChangesAsync();

    return Ok("Conta desbloqueada.");
}
 [HttpPost("register")]
public async Task<IActionResult> Register([FromBody] RegisterRequest dto)
{   if (!ModelState.IsValid)
    return BadRequest(ModelState);
    if (_context.Users.Any(u => u.DeviceId == dto.DeviceId))
        return BadRequest("Este dispositivo já possui uma conta.");

    if (_context.Users.Any(u => u.Email == dto.Email))
        return BadRequest("Email já existe");

    if (dto.Age < 18)
        return BadRequest("Apenas maiores de 18 anos.");

    if (dto.Password.Length < 8)
        return BadRequest("A password deve ter pelo menos 8 caracteres.");

    var regex = new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).+$");

    if (!regex.IsMatch(dto.Password))
        return BadRequest("Password fraca.");

    var user = new User
    {
        FullName = dto.FullName,
        Email = dto.Email,
        Username = dto.Username,
        Gender = dto.Gender,
        Age = dto.Age,
        DeviceId = dto.DeviceId,
        Telefone = dto.Telefone,
        PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
    };

    _context.Users.Add(user);
    await _context.SaveChangesAsync();

    return Ok("Conta criada com sucesso");
}
}
