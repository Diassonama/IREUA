using IREUA.Domain.Entities;
using IREUA.Domain.Interfaces;
using IREUA.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace IREUA.Infrastructure.Repositories;

public class RubricaRepository : IRubricaRepository
{
    private readonly AppDbContext _context;

    public RubricaRepository(AppDbContext context) => _context = context;

    public async Task<IEnumerable<Rubrica>> ObterTodosAtivosAsync(int pagina, int tamanhoPagina, string? categoria)
    {
        var query = _context.Rubricas.Where(r => r.Ativo);
        if (!string.IsNullOrWhiteSpace(categoria))
            query = query.Where(r => r.Categoria == categoria);

        return await query
            .OrderByDescending(r => r.DataPublicacao)
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Rubrica?> ObterPorIdAsync(Guid id) =>
        await _context.Rubricas.FindAsync(id);

    public async Task<Rubrica?> ObterDestaqueDoDiaAsync()
    {
        var hoje = DateTimeOffset.UtcNow.Date;
        return await _context.Rubricas
            .Where(r => r.Ativo && r.DataPublicacao.Date == hoje)
            .OrderByDescending(r => r.DataPublicacao)
            .AsNoTracking()
            .FirstOrDefaultAsync()
            ?? await _context.Rubricas
                .Where(r => r.Ativo)
                .OrderByDescending(r => r.DataPublicacao)
                .AsNoTracking()
                .FirstOrDefaultAsync();
    }

    public async Task AdicionarAsync(Rubrica rubrica)
    {
        await _context.Rubricas.AddAsync(rubrica);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Rubrica rubrica)
    {
        _context.Rubricas.Update(rubrica);
        await _context.SaveChangesAsync();
    }

    public async Task<int> TotalAtivosAsync(string? categoria)
    {
        var query = _context.Rubricas.Where(r => r.Ativo);
        if (!string.IsNullOrWhiteSpace(categoria))
            query = query.Where(r => r.Categoria == categoria);
        return await query.CountAsync();
    }
}
