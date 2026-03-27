using IREUA.Application.DTOs;

namespace IREUA.Application.Interfaces;

public interface IMembroLiderancaService
{
    Task<IEnumerable<MembroLiderancaDto>> ObterLiderancaOrdenadaAsync();
    Task<MembroLiderancaDto?> ObterPorIdAsync(Guid id);
    Task<MembroLiderancaDto> CriarAsync(CriarMembroLiderancaDto dto);
    Task<MembroLiderancaDto?> AtualizarAsync(Guid id, AtualizarMembroLiderancaDto dto);
    Task<MembroLiderancaDto?> AtualizarFotoAsync(Guid id, Stream fotoStream, string nomeArquivo);
    Task<bool> DesativarAsync(Guid id);
}
