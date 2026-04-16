using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using BaseDados.Api.Data;
using BaseDados.Api.DTOs;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly AppDbContext _context;

    public UserController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null)
            return Unauthorized();

        int userId = int.Parse(userIdClaim.Value);

        var user = await _context.Users
            .Where(u => u.Id == userId)
            .Select(u => new
            {
                u.Id,
                u.FullName,
                u.Email,
                u.CreatedAt
            })
            .FirstOrDefaultAsync();

        if (user == null)
            return NotFound();

        return Ok(user);
    }

    [HttpPut("update")]
    public async Task<IActionResult> Update(UpdateUserRequest dto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await _context.Users.FindAsync(userId);

        if (user == null)
            return NotFound();

        user.FullName = dto.FullName;
        await _context.SaveChangesAsync();

        return Ok("Dados atualizados com sucesso");
    }

    [HttpGet("public/{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetPublicUser(int id)
    {
        var user = await _context.Users
            .Where(u => u.Id == id)
            .Select(u => new
            {
                u.Id,
                u.FullName,
                u.Email,
                Mensagem = "Este objeto pertence a " + u.FullName
            })
            .FirstOrDefaultAsync();

        if (user == null)
            return NotFound();

        return Ok(user);
    }
    [HttpPut("telefone")]
[Authorize]
public async Task<IActionResult> UpdateTelefone([FromBody] UpdateTelefoneRequest request)
{
    var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    var user = await _context.Users.FindAsync(userId);
    if (user == null) return NotFound();
    user.Telefone = request.Telefone;
    await _context.SaveChangesAsync();
    return Ok();
}

public class UpdateTelefoneRequest
{
    public string? Telefone { get; set; }
}
    [HttpGet("documentos")]
    [Authorize]
    public async Task<IActionResult> GetDocumentos()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        
        var documentos = await _context.Documentos
            .Where(d => d.UserId == userId)
            .Select(d => new
            {
                d.Id,
                d.Nome,
                d.Tipo,
                d.Tamanho,
                d.DataUpload,
                Url = $"/api/documento/download/{d.Id}"
            })
            .ToListAsync();
        
        return Ok(documentos);
    }
}