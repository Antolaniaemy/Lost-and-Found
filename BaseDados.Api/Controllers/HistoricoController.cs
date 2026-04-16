using BaseDados.Api.Data;
using BaseDados.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BaseDados.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HistoricoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public HistoricoController(AppDbContext context)
        {
            _context = context;
        }

        // Lista todo o histórico
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Historico>>> Get()
        {
            return await _context.Historicos.ToListAsync();
        }

        // Histórico por cartão
        [HttpGet("cartao/{cartaoId}")]
        public async Task<ActionResult<IEnumerable<Historico>>> GetByCartao(int cartaoId)
        {
            return await _context.Historicos
                .Where(h => h.CartaoFisicoId == cartaoId)
                .ToListAsync();
        }

        // Criar registo de histórico
        [HttpPost]
        public async Task<ActionResult<Historico>> Post(Historico historico)
        {
            historico.Data = DateTime.UtcNow;
            _context.Historicos.Add(historico);
            await _context.SaveChangesAsync();
            return Ok(historico);
        }
    }
}
