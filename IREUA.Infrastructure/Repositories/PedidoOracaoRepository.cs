using IREUA.Domain.Entities;
using IREUA.Domain.Interfaces;
using IREUA.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace IREUA.Infrastructure.Repositories;

public class PedidoOracaoRepository : IPedidoOracaoRepository
{
    private readonly AppDbContext _context;

    public PedidoOracaoRepository(AppDbContext context) => _context = context;

    public async Task AdicionarAsync(PedidoOracao pedido)
    {
        await _context.PedidosOracao.AddAsync(pedido);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<PedidoOracao>> ObterNaoAtendidosAsync() =>
        await _context.PedidosOracao
            .Where(p => !p.Atendido)
            .OrderBy(p => p.DataEnvio)
            .AsNoTracking()
            .ToListAsync();

    public async Task<PedidoOracao?> ObterPorIdAsync(Guid id) =>
        await _context.PedidosOracao.FindAsync(id);

    public async Task AtualizarAsync(PedidoOracao pedido)
    {
        _context.PedidosOracao.Update(pedido);
        await _context.SaveChangesAsync();
    }
}
