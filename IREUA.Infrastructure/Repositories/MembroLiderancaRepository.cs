using IREUA.Domain.Entities;
using IREUA.Domain.Interfaces;
using IREUA.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace IREUA.Infrastructure.Repositories;

public class MembroLiderancaRepository : IMembroLiderancaRepository
{
    private readonly AppDbContext _context;

    public MembroLiderancaRepository(AppDbContext context) => _context = context;

    public async Task<IEnumerable<MembroLideranca>> ObterTodosAtivosOrdenadosAsync() =>
        await _context.MembrosLideranca
            .Where(m => m.Ativo)
            .OrderBy(m => m.OrdemExibicao)
            .AsNoTracking()
            .ToListAsync();

    public async Task<MembroLideranca?> ObterPorIdAsync(Guid id) =>
        await _context.MembrosLideranca.FindAsync(id);

    public async Task AdicionarAsync(MembroLideranca membro)
    {
        await _context.MembrosLideranca.AddAsync(membro);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(MembroLideranca membro)
    {
        _context.MembrosLideranca.Update(membro);
        await _context.SaveChangesAsync();
    }
}
