using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BaseDados.Api.Data;

namespace BaseDados.Api.Controllers
{
    public class WebController : Controller
    {
        private readonly AppDbContext _context;

        public WebController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("cartao/{userId}")]
        [AllowAnonymous]
        public async Task<IActionResult> VisualizarCartao(int userId)
        {
            // Verificar se há token ativo
            var tokenAtivo = await _context.TokensHabilitacao
                .FirstOrDefaultAsync(t => t.UserId == userId && 
                                           t.ExpiraEm > DateTime.UtcNow && 
                                           !t.Usado);
            
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return NotFound();
             ViewBag.Telefone = user.Telefone;
            // Se não houver token ativo, mostrar página "não autorizado"
            if (tokenAtivo == null)
            {
                ViewBag.Title = "Documentos não disponíveis";
                ViewBag.Message = "O dono deste objeto não autorizou a visualização dos documentos neste momento.";
                ViewBag.Icon = "🔒";
                ViewBag.IsActive = false;
                ViewBag.Nome = user.FullName;
           
                return View("CartaoView");
            }

            // Buscar documentos
            var documentos = await _context.Documentos
                .Where(d => d.UserId == userId && d.Publico)
                .ToListAsync();

            ViewBag.Title = $"{user.FullName} - Documentos";
            ViewBag.Message = $"Este objeto pertence a {user.FullName}";
            ViewBag.Icon = "📄";
            ViewBag.IsActive = true;
            ViewBag.Dono = user;
            ViewBag.Documentos = documentos;
            ViewBag.ExpiraEm = tokenAtivo.ExpiraEm;

            return View("CartaoView");
        }
    }
}