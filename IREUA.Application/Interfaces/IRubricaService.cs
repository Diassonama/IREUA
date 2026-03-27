using IREUA.Application.DTOs;

namespace IREUA.Application.Interfaces;

public interface IRubricaService
{
    Task<RubricasPaginadasDto> ObterRubricasPaginadasAsync(int pagina, int tamanhoPagina, string? categoria = null);
    Task<RubricaDto?> ObterPorIdAsync(Guid id);
    Task<RubricaDto?> ObterDestaqueDoDiaAsync();
    Task<RubricaDto> CriarAsync(CriarRubricaDto dto);
    Task<RubricaDto?> AtualizarAsync(Guid id, AtualizarRubricaDto dto);
    Task<bool> DesativarAsync(Guid id);
}
