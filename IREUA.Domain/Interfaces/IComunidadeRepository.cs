using IREUA.Domain.Entities;

namespace IREUA.Domain.Interfaces;

public interface IComunidadeRepository
{
    Task<IEnumerable<Comunidade>> ObterTodosAsync();
    Task<Comunidade?> ObterPorIdAsync(Guid id);
    Task<Comunidade> CriarAsync(Comunidade comunidade);
    Task<Comunidade> AtualizarAsync(Comunidade comunidade);
    Task<bool> EliminarAsync(Guid id);
}

public interface IUnidadeIgrejaRepository
{
    Task<IEnumerable<UnidadeIgreja>> ObterPorComunidadeAsync(Guid comunidadeId);
    Task<UnidadeIgreja?> ObterPorIdAsync(Guid id);
    Task<UnidadeIgreja> CriarAsync(UnidadeIgreja unidade);
    Task<UnidadeIgreja> AtualizarAsync(UnidadeIgreja unidade);
    Task<bool> EliminarAsync(Guid id);
}

public interface IGaleriaFotoRepository
{
    Task<IEnumerable<GaleriaFoto>> ObterPorComunidadeAsync(Guid comunidadeId);
    Task<GaleriaFoto> CriarAsync(GaleriaFoto foto);
    Task<bool> EliminarAsync(Guid id);
}
