using IREUA.Application.DTOs;
using IREUA.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ComunidadesController : ControllerBase
{
    private readonly IComunidadeService _service;
    private readonly IUnidadeIgrejaService _unidadeService;
    private readonly IGaleriaFotoService _galeriaService;

    public ComunidadesController(
        IComunidadeService service,
        IUnidadeIgrejaService unidadeService,
        IGaleriaFotoService galeriaService)
    {
        _service = service;
        _unidadeService = unidadeService;
        _galeriaService = galeriaService;
    }

    // ── Comunidades ────────────────────────────────────────────────────────────

    /// <summary>Lista todas as comunidades com unidades e fotos</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ComunidadeDto>>> GetAll()
        => Ok(await _service.ObterTodosAsync());

    /// <summary>Obtém uma comunidade por ID</summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ComunidadeDto>> GetById(Guid id)
    {
        var result = await _service.ObterPorIdAsync(id);
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>Cria uma nova comunidade</summary>
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<ComunidadeDto>> Create([FromBody] CriarComunidadeDto dto)
    {
        var created = await _service.CriarAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Atualiza uma comunidade</summary>
    [HttpPut("{id:guid}")]
    [Authorize]
    public async Task<ActionResult<ComunidadeDto>> Update(Guid id, [FromBody] CriarComunidadeDto dto)
    {
        var result = await _service.AtualizarAsync(id, dto);
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>Elimina uma comunidade</summary>
    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Delete(Guid id)
    {
        var ok = await _service.EliminarAsync(id);
        return ok ? NoContent() : NotFound();
    }

    // ── Unidades ───────────────────────────────────────────────────────────────

    /// <summary>Lista unidades de uma comunidade</summary>
    [HttpGet("{comunidadeId:guid}/unidades")]
    public async Task<ActionResult<IEnumerable<UnidadeIgrejaDto>>> GetUnidades(Guid comunidadeId)
        => Ok(await _unidadeService.ObterPorComunidadeAsync(comunidadeId));

    /// <summary>Cria uma unidade dentro de uma comunidade</summary>
    [HttpPost("{comunidadeId:guid}/unidades")]
    [Authorize]
    public async Task<ActionResult<UnidadeIgrejaDto>> CreateUnidade(
        Guid comunidadeId,
        [FromBody] CriarUnidadeDto dto)
    {
        dto.ComunidadeId = comunidadeId;
        var created = await _unidadeService.CriarAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = comunidadeId }, created);
    }

    /// <summary>Atualiza uma unidade</summary>
    [HttpPut("{comunidadeId:guid}/unidades/{unidadeId:guid}")]
    [Authorize]
    public async Task<ActionResult<UnidadeIgrejaDto>> UpdateUnidade(
        Guid comunidadeId,
        Guid unidadeId,
        [FromBody] CriarUnidadeDto dto)
    {
        dto.ComunidadeId = comunidadeId;
        var result = await _unidadeService.AtualizarAsync(unidadeId, dto);
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>Elimina uma unidade</summary>
    [HttpDelete("{comunidadeId:guid}/unidades/{unidadeId:guid}")]
    [Authorize]
    public async Task<IActionResult> DeleteUnidade(Guid comunidadeId, Guid unidadeId)
    {
        var ok = await _unidadeService.EliminarAsync(unidadeId);
        return ok ? NoContent() : NotFound();
    }

    // ── Galeria de Fotos ───────────────────────────────────────────────────────

    /// <summary>Lista fotos de uma comunidade</summary>
    [HttpGet("{comunidadeId:guid}/fotos")]
    public async Task<ActionResult<IEnumerable<GaleriaFotoDto>>> GetFotos(Guid comunidadeId)
        => Ok(await _galeriaService.ObterPorComunidadeAsync(comunidadeId));

    /// <summary>Adiciona uma foto à galeria</summary>
    [HttpPost("{comunidadeId:guid}/fotos")]
    [Authorize]
    public async Task<ActionResult<GaleriaFotoDto>> AddFoto(
        Guid comunidadeId,
        [FromBody] CriarGaleriaFotoDto dto)
    {
        dto.ComunidadeId = comunidadeId;
        var created = await _galeriaService.CriarAsync(dto);
        return StatusCode(201, created);
    }

    /// <summary>Elimina uma foto da galeria</summary>
    [HttpDelete("{comunidadeId:guid}/fotos/{fotoId:guid}")]
    [Authorize]
    public async Task<IActionResult> DeleteFoto(Guid comunidadeId, Guid fotoId)
    {
        var ok = await _galeriaService.EliminarAsync(fotoId);
        return ok ? NoContent() : NotFound();
    }
}
