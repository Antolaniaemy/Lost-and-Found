using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using BaseDados.Api.Data;
using BaseDados.Api.Models;
using BaseDados.Api.DTOs;

namespace BaseDados.Api.Controllers
{
    [ApiController]
    [Route("api/eventos-ble")]
    [Authorize]
    public class EventosBLEController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EventosBLEController(AppDbContext context)
        {
            _context = context;
        }

        // 🔹 POST api/eventos-ble - Registrar evento BLE
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateEventoBLEDto dto)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized();

            int userId = int.Parse(userIdClaim);
             if (dto.DispositivoBLEId.HasValue && dto.DispositivoBLEId.Value > 0)
        {
            var dispositivo = await _context.DispositivosBLE
                .FirstOrDefaultAsync(d => d.Id == dto.DispositivoBLEId.Value && d.UserId == userId);
            
            if (dispositivo == null)
            {
                return BadRequest(new { erro = $"Dispositivo com ID {dto.DispositivoBLEId} não encontrado para este utilizador" });
            }
        }
            var evento = new EventoBLE
            {
                Tipo = dto.Tipo,
                UserId = userId,
                DispositivoBLEId = dto.DispositivoBLEId,
                Data = DateTime.UtcNow,
                Rssi = dto.Rssi,
                Descricao = dto.Descricao
            };

            // Se for evento de conexão, atualizar última vez visto do dispositivo
            if (dto.DispositivoBLEId.HasValue && (dto.Tipo == "CONECTADO" || dto.Tipo == "RECONECTADO"))
            {
                var dispositivo = await _context.DispositivosBLE
                    .FindAsync(dto.DispositivoBLEId.Value);
                if (dispositivo != null)
                {
                    dispositivo.UltimaVezVisto = DateTime.UtcNow;
                }
            }

            _context.EventosBLE.Add(evento);
            await _context.SaveChangesAsync();

            return Ok(new { 
                id = evento.Id, 
                mensagem = "Evento registado com sucesso" 
            });
        }

        // 🔹 GET api/eventos-ble/meus-eventos - Listar eventos do utilizador
        [HttpGet("meus-eventos")]
        public async Task<IActionResult> GetMyEvents([FromQuery] int limite = 50)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized();

            int userId = int.Parse(userIdClaim);

            var eventos = await _context.EventosBLE
                .Include(e => e.DispositivoBLE)
                .Where(e => e.UserId == userId)
                .OrderByDescending(e => e.Data)
                .Take(limite)
                .Select(e => new 
                {
                    e.Id,
                    DispositivoNome = e.DispositivoBLE != null ? e.DispositivoBLE.Nome : "Sistema",
                    DispositivoMac = e.DispositivoBLE != null ? e.DispositivoBLE.MacAddress : "",
                    e.Data,
                    TipoEvento = e.Tipo,
                    Rssi = e.Rssi ?? 0,
                    Descricao = e.Descricao
                })
                .ToListAsync();

            return Ok(eventos);
        }

        // 🔹 GET api/eventos-ble/dispositivo/{dispositivoId} - Eventos de um dispositivo específico
        [HttpGet("dispositivo/{dispositivoId}")]
        public async Task<IActionResult> GetDeviceEvents(int dispositivoId)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized();

            int userId = int.Parse(userIdClaim);

            var dispositivo = await _context.DispositivosBLE
                .FirstOrDefaultAsync(d => d.Id == dispositivoId && d.UserId == userId);

            if (dispositivo == null)
                return NotFound();

            var eventos = await _context.EventosBLE
                .Where(e => e.DispositivoBLEId == dispositivoId)
                .OrderByDescending(e => e.Data)
                .Take(100)
                .Select(e => new
                {
                    e.Id,
                    e.Tipo,
                    e.Data,
                    e.Rssi,
                    e.Descricao
                })
                .ToListAsync();

            return Ok(eventos);
        }
    }
}