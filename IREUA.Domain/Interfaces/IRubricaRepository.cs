using IREUA.Domain.Entities;

namespace IREUA.Domain.Interfaces;

public interface IRubricaRepository
{
    Task<IEnumerable<Rubrica>> ObterTodosAtivosAsync(int pagina = 1, int tamanhoPagina = 10, string? categoria = null);
    Task<Rubrica?> ObterPorIdAsync(Guid id);
    Task<Rubrica?> ObterDestaqueDoDiaAsync();
    Task AdicionarAsync(Rubrica rubrica);
    Task AtualizarAsync(Rubrica rubrica);
    Task<int> TotalAtivosAsync(string? categoria = null);
}
