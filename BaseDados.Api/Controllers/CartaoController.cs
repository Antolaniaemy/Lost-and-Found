using BaseDados.Api.Data;
using BaseDados.Api.DTOs;
using BaseDados.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

[ApiController]
[Route("api/cartoes")]
[Authorize]
public class CartaoController : ControllerBase
{
    private readonly AppDbContext _context;

    public CartaoController(AppDbContext context)
    {
        _context = context;
    }

    private int GetUserId()
    {
        return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }

    // 1️⃣ LISTAR
    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        int userId = GetUserId();

        var cartoes = await _context.CartoesVirtuais
            .Include(c => c.CartaoFisico)
            .Where(c => c.CartaoFisico.UserId == userId)
            .Select(c => new
            {
                c.Id,
                c.Nome,
                c.Tipo,
                c.Ativo,
                c.DataAtivacao,
                ExpiraEm = c.DataAtivacao != null 
                    ? c.DataAtivacao.Value.AddMinutes(5)
                    : (DateTime?)null
            })
            .ToListAsync();

        return Ok(cartoes);
    }

    // 2️⃣ CRIAR
    [HttpPost]
    public async Task<IActionResult> Criar(CriarCartaoVirtualDto dto)
    {
        int userId = GetUserId();

        var cartaoFisico = await _context.CartoesFisicos
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cartaoFisico == null)
            return BadRequest("Utilizador não tem cartão físico associado");

        var cartao = new CartaoVirtual
        {
            Nome = dto.Nome,
            Tipo = dto.Tipo,
            CartaoFisicoId = cartaoFisico.Id,
            Ativo = false,
            Bloqueado = false,
            Token = Guid.NewGuid().ToString()
        };

        _context.CartoesVirtuais.Add(cartao);
        await _context.SaveChangesAsync();

        return Ok(cartao);
    }

    // 3️⃣ ELIMINAR
    [HttpDelete("{id}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        int userId = GetUserId();

        var cartao = await _context.CartoesVirtuais
            .Include(c => c.CartaoFisico)
            .FirstOrDefaultAsync(c => c.Id == id && c.CartaoFisico.UserId == userId);

        if (cartao == null)
            return NotFound();

        _context.CartoesVirtuais.Remove(cartao);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // 4️⃣ ATIVAR (5 MINUTOS)
    [HttpPost("{id}/ativar")]
    public async Task<IActionResult> Ativar(int id)
    {
        int userId = GetUserId();

        var cartoes = await _context.CartoesVirtuais
            .Include(c => c.CartaoFisico)
            .Where(c => c.CartaoFisico.UserId == userId)
            .ToListAsync();

        var cartao = cartoes.FirstOrDefault(c => c.Id == id);

        if (cartao == null)
            return NotFound("Cartão não encontrado");

        // Desativar todos
        foreach (var c in cartoes)
        {
            c.Ativo = false;
            c.DataAtivacao = null;
        }

        cartao.Ativo = true;
        cartao.DataAtivacao = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            mensagem = "Cartão ativado por 5 minutos",
            token = cartao.Token,
            expiraEm = cartao.DataAtivacao.Value.AddMinutes(5)
        });
    }

    // 5️⃣ DESATIVAR
    [HttpPost("{id}/desativar")]
    public async Task<IActionResult> Desativar(int id)
    {
        int userId = GetUserId();

        var cartao = await _context.CartoesVirtuais
            .Include(c => c.CartaoFisico)
            .FirstOrDefaultAsync(c => c.Id == id && c.CartaoFisico.UserId == userId);

        if (cartao == null)
            return NotFound();

        cartao.Ativo = false;
        cartao.DataAtivacao = null;

        await _context.SaveChangesAsync();

        return Ok("Cartão desativado");
    }
    [HttpPost("registrar-gravacao")]
[Authorize]
public async Task<IActionResult> RegistrarGravacao([FromBody] RegistrarCartaoRequest request)
{
    var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    
    // Registar que o utilizador gravou o cartão
    // Podes guardar numa tabela de histórico ou atualizar o cartão físico
    
    return Ok(new { mensagem = "Gravação registada com sucesso" });
}

public class RegistrarCartaoRequest
{
    public string LinkPerfil { get; set; } = string.Empty;
}
}