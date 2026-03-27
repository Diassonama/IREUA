using System.Text.Json;
using IREUA.Application.DTOs;
using IREUA.Application.Interfaces;
using IREUA.Domain.Entities;
using IREUA.Domain.Interfaces;
// IFotoService is declared in IREUA.Application.Interfaces

namespace IREUA.Application.Services;

public class MembroLiderancaService : IMembroLiderancaService
{
    private readonly IMembroLiderancaRepository _repository;
    private readonly IFotoService _fotoService;

    public MembroLiderancaService(IMembroLiderancaRepository repository, IFotoService fotoService)
    {
        _repository = repository;
        _fotoService = fotoService;
    }

    public async Task<IEnumerable<MembroLiderancaDto>> ObterLiderancaOrdenadaAsync()
    {
        var membros = await _repository.ObterTodosAtivosOrdenadosAsync();
        return membros.Select(MapearParaDto);
    }

    public async Task<MembroLiderancaDto?> ObterPorIdAsync(Guid id)
    {
        var membro = await _repository.ObterPorIdAsync(id);
        return membro is null ? null : MapearParaDto(membro);
    }

    public async Task<MembroLiderancaDto> CriarAsync(CriarMembroLiderancaDto dto)
    {
        var redesJson = dto.RedesSociais is not null
            ? JsonSerializer.Serialize(dto.RedesSociais)
            : null;

        var membro = MembroLideranca.Criar(
            dto.Nome,
            dto.Cargo,
            dto.OrdemExibicao,
            biografiaCurta: dto.BiografiaCurta,
            redesSociaisJson: redesJson
        );
        await _repository.AdicionarAsync(membro);
        return MapearParaDto(membro);
    }

    public async Task<MembroLiderancaDto?> AtualizarAsync(Guid id, AtualizarMembroLiderancaDto dto)
    {
        var membro = await _repository.ObterPorIdAsync(id);
        if (membro is null) return null;

        var redesJson = dto.RedesSociais is not null
            ? JsonSerializer.Serialize(dto.RedesSociais)
            : null;

        membro.Atualizar(dto.Nome, dto.Cargo, dto.OrdemExibicao, dto.BiografiaCurta, redesJson);
        await _repository.AtualizarAsync(membro);
        return MapearParaDto(membro);
    }

    public async Task<MembroLiderancaDto?> AtualizarFotoAsync(Guid id, Stream fotoStream, string nomeArquivo)
    {
        var membro = await _repository.ObterPorIdAsync(id);
        if (membro is null) return null;

        var fotoUrl = await _fotoService.SalvarFotoAsync(fotoStream, nomeArquivo, id);
        membro.AtualizarFoto(fotoUrl);
        await _repository.AtualizarAsync(membro);
        return MapearParaDto(membro);
    }

    public async Task<bool> DesativarAsync(Guid id)
    {
        var membro = await _repository.ObterPorIdAsync(id);
        if (membro is null) return false;
        membro.Desativar();
        await _repository.AtualizarAsync(membro);
        return true;
    }

    private static MembroLiderancaDto MapearParaDto(MembroLideranca m)
    {
        RedesSociaisDto? redes = null;
        if (!string.IsNullOrEmpty(m.RedesSociaisJson))
        {
            redes = JsonSerializer.Deserialize<RedesSociaisDto>(m.RedesSociaisJson);
        }
        return new MembroLiderancaDto(m.Id, m.Nome, m.Cargo, m.OrdemExibicao, m.FotoUrl, m.BiografiaCurta, redes);
    }
}
