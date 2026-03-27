using IREUA.Application.DTOs;
using IREUA.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventosController : ControllerBase
{
    private readonly IEventoService _service;

    public EventosController(IEventoService service) => _service = service;

    /// <summary>GET api/eventos/proximos?quantidade=10</summary>
    [HttpGet("proximos")]
    public async Task<ActionResult<IEnumerable<EventoDto>>> Proximos([FromQuery] int quantidade = 10) =>
        Ok(await _service.ObterProximosEventosAsync(quantidade));

    /// <summary>GET api/eventos?ano=2026&amp;mes=4</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EventoDto>>> PorMes(
        [FromQuery] int ano,
        [FromQuery] int mes)
    {
        if (ano == 0) ano = DateTimeOffset.UtcNow.Year;
        if (mes == 0) mes = DateTimeOffset.UtcNow.Month;
        return Ok(await _service.ObterEventosPorMesAsync(ano, mes));
    }

    /// <summary>GET api/eventos/{id}</summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<EventoDto>> ObterPorId(Guid id)
    {
        var evento = await _service.ObterPorIdAsync(id);
        return evento is null ? NotFound() : Ok(evento);
    }

    /// <summary>POST api/eventos</summary>
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<EventoDto>> Criar([FromBody] CriarEventoDto dto)
    {
        var evento = await _service.CriarAsync(dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = evento.Id }, evento);
    }

    /// <summary>PUT api/eventos/{id}</summary>
    [HttpPut("{id:guid}")]
    [Authorize]
    public async Task<ActionResult<EventoDto>> Atualizar(Guid id, [FromBody] AtualizarEventoDto dto)
    {
        var evento = await _service.AtualizarAsync(id, dto);
        return evento is null ? NotFound() : Ok(evento);
    }

    /// <summary>DELETE api/eventos/{id}</summary>
    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Desativar(Guid id)
    {
        var ok = await _service.DesativarAsync(id);
        return ok ? NoContent() : NotFound();
    }
}
