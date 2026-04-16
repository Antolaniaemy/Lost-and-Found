using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BaseDados.Api.Data;
using BaseDados.Api.Models;

[ApiController]
[Route("api/nfc")]
public class NfcController : ControllerBase
{
    private readonly AppDbContext _context;

    public NfcController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("validar")]
    public async Task<IActionResult> Validar([FromBody] string token)
    {
        var cartao = await _context.CartoesVirtuais
            .Include(c => c.CartaoFisico)
            .FirstOrDefaultAsync(c => c.Token == token);

        if (cartao == null)
            return Unauthorized("Cartão inválido");

        if (cartao.CartaoFisico.Bloqueado)
            return Unauthorized("Cartão físico bloqueado");

        if (cartao.Bloqueado)
            return Unauthorized("Cartão virtual bloqueado");

        if (!cartao.Ativo ||
            cartao.DataAtivacao == null ||
            cartao.DataAtivacao.Value.AddMinutes(5) < DateTime.UtcNow)
        {
            cartao.Ativo = false;
            cartao.DataAtivacao = null;
            await _context.SaveChangesAsync();

            return Unauthorized("Cartão expirado");
        }

        // Registar movimento
        var movimento = new Movimento
        {
            CartaoVirtualId = cartao.Id,
            Data = DateTime.UtcNow,
            Descricao = "Uso NFC autorizado"
        };

        _context.Movimentos.Add(movimento);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            status = "AUTORIZADO",
            cartao = cartao.Nome,
            tipo = cartao.Tipo
        });
    }
}