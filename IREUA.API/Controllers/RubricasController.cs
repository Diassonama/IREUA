using IREUA.Application.DTOs;
using IREUA.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RubricasController : ControllerBase
{
    private readonly IRubricaService _service;

    public RubricasController(IRubricaService service) => _service = service;

    /// <summary>GET api/rubricas?pagina=1&amp;tamanhoPagina=10&amp;categoria=Família</summary>
    [HttpGet]
    public async Task<ActionResult<RubricasPaginadasDto>> Listar(
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanhoPagina = 10,
        [FromQuery] string? categoria = null)
    {
        var resultado = await _service.ObterRubricasPaginadasAsync(pagina, tamanhoPagina, categoria);
        return Ok(resultado);
    }

    /// <summary>GET api/rubricas/destaque</summary>
    [HttpGet("destaque")]
    public async Task<ActionResult<RubricaDto>> Destaque()
    {
        var rubrica = await _service.ObterDestaqueDoDiaAsync();
        return rubrica is null ? NotFound() : Ok(rubrica);
    }

    /// <summary>GET api/rubricas/{id}</summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RubricaDto>> ObterPorId(Guid id)
    {
        var rubrica = await _service.ObterPorIdAsync(id);
        return rubrica is null ? NotFound() : Ok(rubrica);
    }

    /// <summary>POST api/rubricas</summary>
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<RubricaDto>> Criar([FromBody] CriarRubricaDto dto)
    {
        var rubrica = await _service.CriarAsync(dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = rubrica.Id }, rubrica);
    }

    /// <summary>PUT api/rubricas/{id}</summary>
    [HttpPut("{id:guid}")]
    [Authorize]
    public async Task<ActionResult<RubricaDto>> Atualizar(Guid id, [FromBody] AtualizarRubricaDto dto)
    {
        var rubrica = await _service.AtualizarAsync(id, dto);
        return rubrica is null ? NotFound() : Ok(rubrica);
    }

    /// <summary>DELETE api/rubricas/{id}</summary>
    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Desativar(Guid id)
    {
        var ok = await _service.DesativarAsync(id);
        return ok ? NoContent() : NotFound();
    }
}
