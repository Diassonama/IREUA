using IREUA.Application.DTOs;
using IREUA.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactoController : ControllerBase
{
    private readonly IPedidoOracaoService _service;

    public ContactoController(IPedidoOracaoService service) => _service = service;

    /// <summary>POST api/contacto/oracao — Submit a prayer request</summary>
    [HttpPost("oracao")]
    public async Task<ActionResult<PedidoOracaoDto>> EnviarPedidoOracao([FromBody] CriarPedidoOracaoDto dto)
    {
        var pedido = await _service.CriarAsync(dto);
        return Ok(pedido);
    }

    /// <summary>GET api/contacto/oracao — List unattended prayer requests (admin)</summary>
    [HttpGet("oracao")]
    public async Task<ActionResult<IEnumerable<PedidoOracaoDto>>> ListarPedidos() =>
        Ok(await _service.ObterNaoAtendidosAsync());

    /// <summary>PATCH api/contacto/oracao/{id}/atendido</summary>
    [HttpPatch("oracao/{id:guid}/atendido")]
    public async Task<IActionResult> MarcarAtendido(Guid id)
    {
        var ok = await _service.MarcarComoAtendidoAsync(id);
        return ok ? NoContent() : NotFound();
    }
}
