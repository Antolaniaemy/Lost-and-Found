using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BaseDados.Api.Data;
using BaseDados.Api.Models;
using System.Security.Claims;
using BaseDados.Api.DTOs;

[ApiController]
[Route("api/preferencias-ble")]
[Authorize]
public class PreferenciasBLEController : ControllerBase
{
    private readonly AppDbContext _context;

    public PreferenciasBLEController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<PreferenciasBLEDto>> Get()
    {
      var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
if (userIdClaim == null)
    return Unauthorized();

int userId = int.Parse(userIdClaim);


        var pref = await _context.PreferenciasBLE
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (pref == null)
            return Ok(new PreferenciasBLEDto
            {
                RssiLimite = -85,
                TempoPerdaSegundos = 15,
                AlertaCriticoAtivo = true
            });

        return Ok(new PreferenciasBLEDto
        {
            RssiLimite = pref.RssiLimite,
            TempoPerdaSegundos = pref.TempoPerdaSegundos,
            AlertaCriticoAtivo = pref.AlertaCriticoAtivo
        });
    }

    [HttpPut]
    public async Task<IActionResult> Update(PreferenciasBLEDto dto)
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

        var pref = await _context.PreferenciasBLE
            .FirstOrDefaultAsync(p => p.UserId == userId);

        if (pref == null)
        {
            pref = new PreferenciasBLE
            {
                UserId = userId
            };
            _context.PreferenciasBLE.Add(pref);
        }

        pref.RssiLimite = dto.RssiLimite;
        pref.TempoPerdaSegundos = dto.TempoPerdaSegundos;
        pref.AlertaCriticoAtivo = dto.AlertaCriticoAtivo;

        await _context.SaveChangesAsync();
        return NoContent();
    }
}
