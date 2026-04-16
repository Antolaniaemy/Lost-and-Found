using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BaseDados.Api.Data;
using System.Security.Claims;

[ApiController]
[Route("api/movimentos")]
[Authorize]
public class MovimentosController : ControllerBase
{
    private readonly AppDbContext _context;

    public MovimentosController(AppDbContext context)
    {
        _context = context;
    }

    // 🔹 TODOS os movimentos do utilizador
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var movimentos = await _context.Movimentos
            .Include(m => m.CartaoVirtual)
            .ThenInclude(cv => cv.CartaoFisico)
            .Where(m => m.CartaoVirtual.CartaoFisico.UserId == userId)
            .OrderByDescending(m => m.Data)
            .Select(m => new MovimentoDto
            {
                Id = m.Id,
                Cartao = m.CartaoVirtual.Nome,
                Tipo = m.CartaoVirtual.Tipo,
                Data = m.Data,
                Descricao = m.Descricao
            })
            .ToListAsync();

        return Ok(movimentos);
    }

    // 🔹 Movimentos por cartão virtual
    [HttpGet("cartao/{cartaoVirtualId}")]
    public async Task<IActionResult> GetByCartao(int cartaoVirtualId)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var movimentos = await _context.Movimentos
            .Include(m => m.CartaoVirtual)
            .ThenInclude(cv => cv.CartaoFisico)
            .Where(m =>
                m.CartaoVirtualId == cartaoVirtualId &&
                m.CartaoVirtual.CartaoFisico.UserId == userId
            )
            .OrderByDescending(m => m.Data)
            .Select(m => new MovimentoDto
            {
                Id = m.Id,
                Cartao = m.CartaoVirtual.Nome,
                Tipo = m.CartaoVirtual.Tipo,
                Data = m.Data,
                Descricao = m.Descricao
            })
            .ToListAsync();

        return Ok(movimentos);
    }
}
