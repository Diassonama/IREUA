using IREUA.Application.DTOs;
using IREUA.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IREUA.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PedidosOracaoController : ControllerBase
{
    private readonly IPedidoOracaoService _service;

    public PedidosOracaoController(IPedidoOracaoService service) => _service = service;

    /// <summary>GET api/pedidosoracao – apenas admin</summary>
    [HttpGet]
    [Authorize]
    public async Task<ActionResult<IEnumerable<PedidoOracaoDto>>> Listar() =>
        Ok(await _service.ObterNaoAtendidosAsync());

    /// <summary>POST api/pedidosoracao – público (fiéis submetem pedidos)</summary>
    [HttpPost]
    public async Task<ActionResult<PedidoOracaoDto>> Criar([FromBody] CriarPedidoOracaoDto dto)
    {
        var pedido = await _service.CriarAsync(dto);
        return CreatedAtAction(nameof(Listar), null, pedido);
    }

    /// <summary>PUT api/pedidosoracao/{id}/atendido – apenas admin</summary>
    [HttpPut("{id:guid}/atendido")]
    [Authorize]
    public async Task<IActionResult> MarcarAtendido(Guid id)
    {
        var ok = await _service.MarcarComoAtendidoAsync(id);
        return ok ? NoContent() : NotFound();
    }
}
