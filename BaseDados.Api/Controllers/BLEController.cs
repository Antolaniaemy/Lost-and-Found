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
    [Route("api/[controller]")]
    [Authorize]
    public class BleController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BleController(AppDbContext context)
        {
            _context = context;
        }

        // 🔹 GET api/Ble/my - Listar dispositivos do utilizador
       [HttpGet("my")]
public async Task<IActionResult> GetMyDevices()
{
    var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    var devices = await _context.DispositivosBLE
        .Where(d => d.UserId == userId)
        .Select(d => new DispositivoBLEResponseDto
        {
            Id = d.Id,
            Nome = d.Nome,
            MacAddress = d.MacAddress,
            DeviceType = d.DeviceType,
            Ativo = d.Ativo,
            Tipo= d.Tipo, 
            UltimaVezVisto = d.UltimaVezVisto ?? DateTime.MinValue, // 👈 Garantir valor padrão
            CriadoEm = d.CriadoEm,
            Conectado = _context.EventosBLE
                .Where(e => e.DispositivoBLEId == d.Id)
                .OrderByDescending(e => e.Data)
                .Select(e => e.Tipo == "CONECTADO")
                .FirstOrDefault()
        })
        .ToListAsync();

    return Ok(devices);
}

        // 🔹 POST api/Ble/bind - Associar novo dispositivo
        [HttpPost("bind")]
        public async Task<IActionResult> Bind([FromBody] BindBleRequest request)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // Verificar se já existe
            var existingDevice = await _context.DispositivosBLE
                .FirstOrDefaultAsync(d => d.MacAddress == request.MacAddress);

            if (existingDevice != null)
            {
                if (existingDevice.UserId != userId)
                {
                    return BadRequest(new { mensagem = "Este dispositivo já está associado a outra conta" });
                }
                return Ok(new { mensagem = "Dispositivo já está associado a esta conta" });
            }

            // Verificar limite de 2
            int total = await _context.DispositivosBLE
                .CountAsync(d => d.UserId == userId);

            if (total >= 2)
            {
                return BadRequest(new { mensagem = "Limite máximo de 2 dispositivos atingido" });
            }

            var device = new DispositivoBLE
            {
                Nome = request.Nome,
                MacAddress = request.MacAddress,
                DeviceType = request.DeviceType ?? "Tracker",
                Tipo = request.Tipo ?? "Desconhecido",
                UserId = userId,
                Ativo = true,
                CriadoEm = DateTime.UtcNow

            };

            _context.DispositivosBLE.Add(device);
            await _context.SaveChangesAsync();

            // Registrar evento de bind
            var evento = new EventoBLE
            {
                UserId = userId,
                DispositivoBLEId = device.Id,
                Tipo = "BIND",
                Data = DateTime.UtcNow
            };
            _context.EventosBLE.Add(evento);
            await _context.SaveChangesAsync();

            return Ok(new { 
                mensagem = "Dispositivo associado com sucesso",
                dispositivo = new { device.Id, device.Nome, device.MacAddress }
            });
        }

        // 🔹 POST api/Ble/verificar-disponibilidade - Verificar se dispositivo pode ser usado
        [HttpPost("verificar-disponibilidade")]
        [AllowAnonymous] // Pode ser chamado antes do login
        public async Task<IActionResult> VerificarDisponibilidade([FromBody] VerificarDispositivoRequest request)
        {
            var dispositivo = await _context.DispositivosBLE
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.MacAddress == request.MacAddress);

            if (dispositivo == null)
            {
                return Ok(new { disponivel = true, mensagem = "Dispositivo disponível para associação" });
            }

            // Se o dispositivo já está associado, retorna informação do user (sem dados sensíveis)
            return Ok(new { 
                disponivel = false, 
                associado = true,
                nomeDispositivo = dispositivo.Nome,
                userNome = dispositivo.User?.FullName ?? "Utilizador desconhecido"
            });
        }

        // 🔹 PUT api/Ble/{id}/status - Ativar/desativar dispositivo
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateDispositivoStatusRequest request)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var dispositivo = await _context.DispositivosBLE
                .FirstOrDefaultAsync(d => d.Id == id && d.UserId == userId);

            if (dispositivo == null)
                return NotFound();

            dispositivo.Ativo = request.Ativo;
            await _context.SaveChangesAsync();

            // Registrar evento
            var evento = new EventoBLE
            {
                UserId = userId,
                DispositivoBLEId = id,
                Tipo = request.Ativo ? "ATIVADO" : "DESATIVADO",
                Data = DateTime.UtcNow
            };
            _context.EventosBLE.Add(evento);
            await _context.SaveChangesAsync();

            return Ok(new { mensagem = $"Dispositivo {(request.Ativo ? "ativado" : "desativado")} com sucesso" });
        }

        // 🔹 DELETE api/Ble/{id} - Remover dispositivo
        [HttpDelete("{id}")]
        public async Task<IActionResult> Remove(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var device = await _context.DispositivosBLE
                .FirstOrDefaultAsync(d => d.Id == id && d.UserId == userId);

            if (device == null)
                return NotFound();

            // Remover eventos associados
            var eventos = _context.EventosBLE.Where(e => e.DispositivoBLEId == id);
            _context.EventosBLE.RemoveRange(eventos);

            // Remover dispositivo
            _context.DispositivosBLE.Remove(device);
            await _context.SaveChangesAsync();

            return Ok(new { mensagem = "Dispositivo removido com sucesso" });
        }

        // 🔹 GET api/Ble/estado/{mac} - Obter estado atual do dispositivo (para reconexão)
        [HttpGet("estado/{mac}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetDeviceState(string mac)
        {
            var dispositivo = await _context.DispositivosBLE
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.MacAddress == mac);

            if (dispositivo == null)
                return Ok(new { estado = "LIVRE", mensagem = "Dispositivo não associado" });

            return Ok(new
            {
                estado = "ASSOCIADO",
                dispositivoId = dispositivo.Id,
                dispositivoNome = dispositivo.Nome,
                userId = dispositivo.UserId,
                userNome = dispositivo.User?.FullName
            });
        }
    }
}