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
[Route("api/cartoes-virtuais")]
public class CartaoVirtualController : ControllerBase
{
    private readonly AppDbContext _context;

    public CartaoVirtualController(AppDbContext context)
    {
        _context = context;
    }
    [HttpPost]
public async Task<IActionResult> Criar(string nome)
{
    var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    var cartaoFisico = await _context.CartoesFisicos
        .FirstOrDefaultAsync(c => c.UserId == userId);

    if (cartaoFisico == null)
        return BadRequest("Utilizador sem cartão físico");

    var cartao = new CartaoVirtual
    {
        Nome = nome,
        CartaoFisicoId = cartaoFisico.Id,
        Ativo = false
    };

    _context.CartoesVirtuais.Add(cartao);
    await _context.SaveChangesAsync();

    return Ok(cartao);
}
[HttpGet]
public async Task<IActionResult> Listar()
{
    var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    var cartoes = await _context.CartoesVirtuais
        .Where(c => c.CartaoFisico.UserId == userId)
        .ToListAsync();

    return Ok(cartoes);
}
[HttpPost("{id}/ativar")]
public async Task<IActionResult> Ativar(int id)
{
    var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    var cartao = await _context.CartoesVirtuais
        .Include(c => c.CartaoFisico)
        .FirstOrDefaultAsync(c => c.Id == id && c.CartaoFisico.UserId == userId);

    if (cartao == null)
        return NotFound("Cartão não encontrado");
    if (cartao.CartaoFisico.Bloqueado)
    return Unauthorized("Cartão físico bloqueado");

    // Desativar todos os outros
    var ativos = _context.CartoesVirtuais
        .Where(c => c.CartaoFisicoId == cartao.CartaoFisicoId && c.Ativo);

    foreach (var c in ativos)
    {
        c.Ativo = false;
        c.DataAtivacao = null;
    }

    // Ativar este
    cartao.Ativo = true;
    cartao.DataAtivacao = DateTime.UtcNow.AddMinutes(90);

    await _context.SaveChangesAsync();

    return Ok("Cartão ativado por 1h30");
}

}