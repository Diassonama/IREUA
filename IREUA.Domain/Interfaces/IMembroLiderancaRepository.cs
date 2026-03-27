using IREUA.Domain.Entities;

namespace IREUA.Domain.Interfaces;

public interface IMembroLiderancaRepository
{
    Task<IEnumerable<MembroLideranca>> ObterTodosAtivosOrdenadosAsync();
    Task<MembroLideranca?> ObterPorIdAsync(Guid id);
    Task AdicionarAsync(MembroLideranca membro);
    Task AtualizarAsync(MembroLideranca membro);
}
