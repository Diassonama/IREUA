using IREUA.Application.DTOs;

namespace IREUA.Application.Interfaces;

public interface IEventoService
{
    Task<IEnumerable<EventoDto>> ObterProximosEventosAsync(int quantidade = 10);
    Task<IEnumerable<EventoDto>> ObterEventosPorMesAsync(int ano, int mes);
    Task<EventoDto?> ObterPorIdAsync(Guid id);
    Task<EventoDto> CriarAsync(CriarEventoDto dto);
    Task<EventoDto?> AtualizarAsync(Guid id, AtualizarEventoDto dto);
    Task<bool> DesativarAsync(Guid id);
}
