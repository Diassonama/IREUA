using IREUA.Application.DTOs;

namespace IREUA.Application.Interfaces;

public interface IPedidoOracaoService
{
    Task<PedidoOracaoDto> CriarAsync(CriarPedidoOracaoDto dto);
    Task<IEnumerable<PedidoOracaoDto>> ObterNaoAtendidosAsync();
    Task<bool> MarcarComoAtendidoAsync(Guid id);
}
