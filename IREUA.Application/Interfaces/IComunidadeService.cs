using IREUA.Application.DTOs;

namespace IREUA.Application.Interfaces;

public interface IComunidadeService
{
    Task<IEnumerable<ComunidadeDto>> ObterTodosAsync();
    Task<ComunidadeDto?> ObterPorIdAsync(Guid id);
    Task<ComunidadeDto> CriarAsync(CriarComunidadeDto dto);
    Task<ComunidadeDto?> AtualizarAsync(Guid id, CriarComunidadeDto dto);
    Task<bool> EliminarAsync(Guid id);
}

public interface IUnidadeIgrejaService
{
    Task<IEnumerable<UnidadeIgrejaDto>> ObterPorComunidadeAsync(Guid comunidadeId);
    Task<UnidadeIgrejaDto?> ObterPorIdAsync(Guid id);
    Task<UnidadeIgrejaDto> CriarAsync(CriarUnidadeDto dto);
    Task<UnidadeIgrejaDto?> AtualizarAsync(Guid id, CriarUnidadeDto dto);
    Task<bool> EliminarAsync(Guid id);
}

public interface IGaleriaFotoService
{
    Task<IEnumerable<GaleriaFotoDto>> ObterPorComunidadeAsync(Guid comunidadeId);
    Task<GaleriaFotoDto> CriarAsync(CriarGaleriaFotoDto dto);
    Task<bool> EliminarAsync(Guid id);
}
