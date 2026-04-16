using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using BaseDados.Api.Models;
using BaseDados.Api.Data;

namespace BaseDados.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartaoPublicoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CartaoPublicoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("habilitar")]
        [Authorize]
        public async Task<IActionResult> HabilitarDocumentos()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized();
                
            var userId = int.Parse(userIdClaim.Value);
            
            // Invalidar tokens anteriores ativos
            var tokensAntigos = await _context.TokensHabilitacao
                .Where(t => t.UserId == userId && t.ExpiraEm > DateTime.UtcNow && !t.Usado)
                .ToListAsync();
            
            foreach (var t in tokensAntigos)
            {
                t.Usado = true;
            }
            
            // Criar novo token
            var token = new TokenHabilitacao
            {
                UserId = userId,
                Token = Guid.NewGuid().ToString(),
                CriadoEm = DateTime.UtcNow,
                ExpiraEm = DateTime.UtcNow.AddMinutes(2),
                Usado = false
            };
            
            _context.TokensHabilitacao.Add(token);
            await _context.SaveChangesAsync();
            
            return Ok(new
            {
                token = token.Token,
                expiraEm = token.ExpiraEm,
                mensagem = "Documentos visíveis por 2 minutos"
            });
        }

        [HttpGet("{userId}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetPublicData(int userId)
        {
            // Verificar se há token ativo para este utilizador
            var tokenAtivo = await _context.TokensHabilitacao
                .FirstOrDefaultAsync(t => t.UserId == userId && 
                                           t.ExpiraEm > DateTime.UtcNow && 
                                           !t.Usado);
            
            if (tokenAtivo == null)
            {
                return Ok(new
                {
                    ativo = false,
                    mensagem = "Documentos não disponíveis. O dono não autorizou a visualização neste momento."
                });
            }
            
            // Buscar dados do utilizador
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return NotFound();
            
            // Buscar documentos do utilizador
            var documentos = await _context.Documentos
                .Where(d => d.UserId == userId && d.Publico)
                .Select(d => new
                {
                    d.Id,
                    d.Nome,
                    d.Tipo,
                    Url = $"/api/documento/download/{d.Id}"
                })
                .ToListAsync();
            
            return Ok(new
            {
                ativo = true,
                expiraEm = tokenAtivo.ExpiraEm,
                dono = new
                {
                    user.FullName,
                    user.Email
                },
                documentos
            });
        }
    }
}