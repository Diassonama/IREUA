using IREUA.Application.DTOs;
using IREUA.Application.Interfaces;
using IREUA.Domain.Entities;
using IREUA.Domain.Interfaces;

namespace IREUA.Application.Services;

public class PedidoOracaoService : IPedidoOracaoService
{
    private readonly IPedidoOracaoRepository _repository;

    public PedidoOracaoService(IPedidoOracaoRepository repository) => _repository = repository;

    public async Task<PedidoOracaoDto> CriarAsync(CriarPedidoOracaoDto dto)
    {
        var pedido = PedidoOracao.Criar(dto.NomeSolicitante, dto.Pedido, dto.Email);
        await _repository.AdicionarAsync(pedido);
        return MapearParaDto(pedido);
    }

    public async Task<IEnumerable<PedidoOracaoDto>> ObterNaoAtendidosAsync()
    {
        var pedidos = await _repository.ObterNaoAtendidosAsync();
        return pedidos.Select(MapearParaDto);
    }

    public async Task<bool> MarcarComoAtendidoAsync(Guid id)
    {
        var pedido = await _repository.ObterPorIdAsync(id);
        if (pedido is null) return false;
        pedido.MarcarComoAtendido();
        await _repository.AtualizarAsync(pedido);
        return true;
    }

    private static PedidoOracaoDto MapearParaDto(PedidoOracao p) =>
        new(p.Id, p.NomeSolicitante, p.Pedido, p.DataEnvio, p.Atendido);
}
