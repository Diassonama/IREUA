using IREUA.Application.DTOs;
using IREUA.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LiderancaController : ControllerBase
{
    private readonly IMembroLiderancaService _service;

    public LiderancaController(IMembroLiderancaService service) => _service = service;

    /// <summary>GET api/lideranca</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MembroLiderancaDto>>> Listar() =>
        Ok(await _service.ObterLiderancaOrdenadaAsync());

    /// <summary>GET api/lideranca/{id}</summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MembroLiderancaDto>> ObterPorId(Guid id)
    {
        var membro = await _service.ObterPorIdAsync(id);
        return membro is null ? NotFound() : Ok(membro);
    }

    /// <summary>POST api/lideranca</summary>
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<MembroLiderancaDto>> Criar([FromBody] CriarMembroLiderancaDto dto)
    {
        var membro = await _service.CriarAsync(dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = membro.Id }, membro);
    }

    /// <summary>PUT api/lideranca/{id}</summary>
    [HttpPut("{id:guid}")]
    [Authorize]
    public async Task<ActionResult<MembroLiderancaDto>> Atualizar(Guid id, [FromBody] AtualizarMembroLiderancaDto dto)
    {
        var membro = await _service.AtualizarAsync(id, dto);
        return membro is null ? NotFound() : Ok(membro);
    }

    /// <summary>POST api/lideranca/{id}/foto</summary>
    [HttpPost("{id:guid}/foto")]
    [Authorize]
    [RequestSizeLimit(5 * 1024 * 1024)] // 5 MB
    public async Task<ActionResult<MembroLiderancaDto>> AtualizarFoto(Guid id, IFormFile foto)
    {
        if (foto is null || foto.Length == 0)
            return BadRequest("Nenhuma foto enviada.");

        var extensoesPermitidas = new[] { ".jpg", ".jpeg", ".png", ".webp" };
        var ext = Path.GetExtension(foto.FileName).ToLowerInvariant();
        if (!extensoesPermitidas.Contains(ext))
            return BadRequest("Formato de imagem não permitido. Use JPG, PNG ou WebP.");

        await using var stream = foto.OpenReadStream();
        var membro = await _service.AtualizarFotoAsync(id, stream, foto.FileName);
        return membro is null ? NotFound() : Ok(membro);
    }

    /// <summary>DELETE api/lideranca/{id}</summary>
    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Desativar(Guid id)
    {
        var ok = await _service.DesativarAsync(id);
        return ok ? NoContent() : NotFound();
    }
}
