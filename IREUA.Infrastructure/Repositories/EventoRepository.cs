using IREUA.Domain.Entities;
using IREUA.Domain.Interfaces;
using IREUA.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace IREUA.Infrastructure.Repositories;

public class EventoRepository : IEventoRepository
{
    private readonly AppDbContext _context;

    public EventoRepository(AppDbContext context) => _context = context;

    public async Task<IEnumerable<Evento>> ObterProximosEventosAsync(int quantidade)
    {
        var agora = DateTimeOffset.UtcNow;
        return await _context.Eventos
            .Where(e => e.Ativo && e.DataInicio >= agora)
            .OrderBy(e => e.DataInicio)
            .Take(quantidade)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<IEnumerable<Evento>> ObterPorMesAsync(int ano, int mes)
    {
        var inicio = new DateTimeOffset(ano, mes, 1, 0, 0, 0, TimeSpan.Zero);
        var fim = inicio.AddMonths(1);
        return await _context.Eventos
            .Where(e => e.Ativo && e.DataInicio >= inicio && e.DataInicio < fim)
            .OrderBy(e => e.DataInicio)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Evento?> ObterPorIdAsync(Guid id) =>
        await _context.Eventos.FindAsync(id);

    public async Task AdicionarAsync(Evento evento)
    {
        await _context.Eventos.AddAsync(evento);
        await _context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Evento evento)
    {
        _context.Eventos.Update(evento);
        await _context.SaveChangesAsync();
    }
}
