using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using BaseDados.Api.Data;
using BaseDados.Api.Models;

namespace BaseDados.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DocumentoController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public DocumentoController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [HttpGet]
        public async Task<IActionResult> GetDocumentos()
        {
            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                
                var documentos = await _context.Documentos
                    .Where(d => d.UserId == userId)
                    .Select(d => new
                    {
                        d.Id,
                        d.Nome,
                        d.Tipo,
                        d.Tamanho,
                        d.DataUpload,
                        Url = $"/api/documento/download/{d.Id}"
                    })
                    .ToListAsync();
                
                return Ok(documentos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { erro = ex.Message });
            }
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadDocumento([FromForm] UploadDocumentoRequest request)
        {
            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                
                if (request.File == null || request.File.Length == 0)
                    return BadRequest(new { mensagem = "Nenhum ficheiro selecionado" });
                
                if (string.IsNullOrWhiteSpace(request.Nome))
                    return BadRequest(new { mensagem = "Nome do documento é obrigatório" });
                
                if (request.File.Length > 10 * 1024 * 1024)
                    return BadRequest(new { mensagem = "Ficheiro demasiado grande (máx 10MB)" });
                
                var extensao = Path.GetExtension(request.File.FileName).ToLower().TrimStart('.');
                var tiposPermitidos = new[] { "pdf", "jpg", "jpeg", "png" };
                if (!tiposPermitidos.Contains(extensao))
                    return BadRequest(new { mensagem = "Formato não suportado. Use PDF, JPG ou PNG" });
                
                var pastaUploads = Path.Combine(_env.ContentRootPath, "uploads", userId.ToString());
                if (!Directory.Exists(pastaUploads))
                    Directory.CreateDirectory(pastaUploads);
                
                var nomeArquivo = $"{Guid.NewGuid()}.{extensao}";
                var caminhoCompleto = Path.Combine(pastaUploads, nomeArquivo);
                
                using (var stream = new FileStream(caminhoCompleto, FileMode.Create))
                {
                    await request.File.CopyToAsync(stream);
                }
                
                var documento = new Documento
                {
                    UserId = userId,
                    Nome = request.Nome,
                    Tipo = extensao,
                    CaminhoArquivo = Path.Combine("uploads", userId.ToString(), nomeArquivo),
                    Tamanho = request.File.Length
                };
                
                _context.Documentos.Add(documento);
                await _context.SaveChangesAsync();
                
                return Ok(new
                {
                    documento.Id,
                    documento.Nome,
                    documento.Tipo,
                    documento.Tamanho,
                    documento.DataUpload,
                    mensagem = "Documento enviado com sucesso"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { erro = ex.Message });
            }
        }

        [HttpGet("download/{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> DownloadDocumento(int id)
        {
            try
            {
                var documento = await _context.Documentos.FindAsync(id);
                if (documento == null)
                    return NotFound(new { mensagem = "Documento não encontrado" });
                
                var caminhoCompleto = Path.Combine(_env.ContentRootPath, documento.CaminhoArquivo);
                if (!System.IO.File.Exists(caminhoCompleto))
                    return NotFound(new { mensagem = "Ficheiro não encontrado no servidor" });
                
                var bytes = await System.IO.File.ReadAllBytesAsync(caminhoCompleto);
                var contentType = documento.Tipo switch
                {
                    "pdf" => "application/pdf",
                    "jpg" or "jpeg" => "image/jpeg",
                    "png" => "image/png",
                    _ => "application/octet-stream"
                };
                
                return File(bytes, contentType, $"{documento.Nome}.{documento.Tipo}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { erro = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDocumento(int id)
        {
            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                
                var documento = await _context.Documentos
                    .FirstOrDefaultAsync(d => d.Id == id && d.UserId == userId);
                
                if (documento == null)
                    return NotFound(new { mensagem = "Documento não encontrado" });
                
                var caminhoCompleto = Path.Combine(_env.ContentRootPath, documento.CaminhoArquivo);
                if (System.IO.File.Exists(caminhoCompleto))
                    System.IO.File.Delete(caminhoCompleto);
                
                _context.Documentos.Remove(documento);
                await _context.SaveChangesAsync();
                
                return Ok(new { mensagem = "Documento removido com sucesso" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { erro = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDocumento(int id, [FromBody] UpdateDocumentoRequest request)
        {
            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                
                var documento = await _context.Documentos
                    .FirstOrDefaultAsync(d => d.Id == id && d.UserId == userId);
                
                if (documento == null)
                    return NotFound(new { mensagem = "Documento não encontrado" });
                
                if (!string.IsNullOrWhiteSpace(request.Nome))
                    documento.Nome = request.Nome;
                
                await _context.SaveChangesAsync();
                
                return Ok(new { mensagem = "Documento atualizado", documento.Nome });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { erro = ex.Message });
            }
        }
    }

    public class UploadDocumentoRequest
    {
        public IFormFile File { get; set; } = null!;
        public string Nome { get; set; } = string.Empty;
    }

    public class UpdateDocumentoRequest
    {
        public string Nome { get; set; } = string.Empty;
    }
}