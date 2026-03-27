using IREUA.Domain.Entities;

namespace IREUA.Domain.Interfaces;

public interface IEventoRepository
{
    Task<IEnumerable<Evento>> ObterProximosEventosAsync(int quantidade = 10);
    Task<IEnumerable<Evento>> ObterPorMesAsync(int ano, int mes);
    Task<Evento?> ObterPorIdAsync(Guid id);
    Task AdicionarAsync(Evento evento);
    Task AtualizarAsync(Evento evento);
}
