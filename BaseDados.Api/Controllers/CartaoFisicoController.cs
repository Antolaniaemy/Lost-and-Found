using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BaseDados.Api.Data;
using BaseDados.Api.Models;
using BaseDados.Api.DTOs;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;

[Authorize]
[ApiController]
[Route("api/cartao-fisico")]
public class CartaoFisicoController : ControllerBase
{
    private readonly AppDbContext _context;

    public CartaoFisicoController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("associar")]
    public async Task<IActionResult> AssociarNtag([FromBody] string ntagUid)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // Já existe este NTAG?
        if (_context.CartoesFisicos.Any(c => c.NtagUid == ntagUid))
            return BadRequest("Este NTAG já está associado");

        var cartaoFisico = new CartaoFisico
        {
            UserId = userId,
            NtagUid = ntagUid
        };

        _context.CartoesFisicos.Add(cartaoFisico);
        await _context.SaveChangesAsync();

        return Ok("NTAG associado com sucesso");
    }
}
