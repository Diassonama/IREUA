using IREUA.Application.DTOs;
using IREUA.Application.Interfaces;
using IREUA.Domain.Entities;
using IREUA.Domain.Interfaces;

namespace IREUA.Application.Services;

public class EventoService : IEventoService
{
    private readonly IEventoRepository _repository;

    public EventoService(IEventoRepository repository) => _repository = repository;

    public async Task<IEnumerable<EventoDto>> ObterProximosEventosAsync(int quantidade = 10)
    {
        var eventos = await _repository.ObterProximosEventosAsync(quantidade);
        return eventos.Select(MapearParaDto);
    }

    public async Task<IEnumerable<EventoDto>> ObterEventosPorMesAsync(int ano, int mes)
    {
        var eventos = await _repository.ObterPorMesAsync(ano, mes);
        return eventos.Select(MapearParaDto);
    }

    public async Task<EventoDto?> ObterPorIdAsync(Guid id)
    {
        var evento = await _repository.ObterPorIdAsync(id);
        return evento is null ? null : MapearParaDto(evento);
    }

    public async Task<EventoDto> CriarAsync(CriarEventoDto dto)
    {
        var evento = Evento.Criar(dto.Titulo, dto.DataInicio, dto.Descricao, dto.DataFim, dto.Local, dto.Recorrente);
        await _repository.AdicionarAsync(evento);
        return MapearParaDto(evento);
    }

    public async Task<EventoDto?> AtualizarAsync(Guid id, AtualizarEventoDto dto)
    {
        var evento = await _repository.ObterPorIdAsync(id);
        if (evento is null) return null;
        evento.Atualizar(dto.Titulo, dto.Descricao, dto.DataInicio, dto.DataFim, dto.Local);
        await _repository.AtualizarAsync(evento);
        return MapearParaDto(evento);
    }

    public async Task<bool> DesativarAsync(Guid id)
    {
        var evento = await _repository.ObterPorIdAsync(id);
        if (evento is null) return false;
        evento.Desativar();
        await _repository.AtualizarAsync(evento);
        return true;
    }

    private static EventoDto MapearParaDto(Evento e) =>
        new(e.Id, e.Titulo, e.Descricao, e.DataInicio, e.DataFim, e.Local, e.Recorrente);
}
