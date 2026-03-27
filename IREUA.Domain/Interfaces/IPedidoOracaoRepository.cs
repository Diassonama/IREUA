using IREUA.Domain.Entities;

namespace IREUA.Domain.Interfaces;

public interface IPedidoOracaoRepository
{
    Task AdicionarAsync(PedidoOracao pedido);
    Task<IEnumerable<PedidoOracao>> ObterNaoAtendidosAsync();
    Task<PedidoOracao?> ObterPorIdAsync(Guid id);
    Task AtualizarAsync(PedidoOracao pedido);
}
