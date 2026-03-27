using IREUA.Application.DTOs;
using IREUA.Application.Interfaces;
using IREUA.Domain.Entities;
using IREUA.Domain.Interfaces;

namespace IREUA.Application.Services;

public class ComunidadeService : IComunidadeService
{
    private readonly IComunidadeRepository _repo;

    public ComunidadeService(IComunidadeRepository repo) => _repo = repo;

    public async Task<IEnumerable<ComunidadeDto>> ObterTodosAsync()
    {
        var lista = await _repo.ObterTodosAsync();
        return lista.Select(ToDto);
    }

    public async Task<ComunidadeDto?> ObterPorIdAsync(Guid id)
    {
        var c = await _repo.ObterPorIdAsync(id);
        return c is null ? null : ToDto(c);
    }

    public async Task<ComunidadeDto> CriarAsync(CriarComunidadeDto dto)
    {
        var entity = new Comunidade
        {
            Nome = dto.Nome,
            Slogan = dto.Slogan,
            Descricao = dto.Descricao,
            QtdPastores = dto.QtdPastores,
            QtdProfetas = dto.QtdProfetas,
            QtdMembros = dto.QtdMembros,
            CapacidadeAssentos = dto.CapacidadeAssentos,
            EnderecoCompleto = dto.EnderecoCompleto,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            Status = dto.Status,
            RedesSociaisJson = dto.RedesSociaisJson,
            QrCodeDizimosUrl = dto.QrCodeDizimosUrl,
        };
        var created = await _repo.CriarAsync(entity);
        return ToDto(created);
    }

    public async Task<ComunidadeDto?> AtualizarAsync(Guid id, CriarComunidadeDto dto)
    {
        var entity = await _repo.ObterPorIdAsync(id);
        if (entity is null) return null;

        entity.Nome = dto.Nome;
        entity.Slogan = dto.Slogan;
        entity.Descricao = dto.Descricao;
        entity.QtdPastores = dto.QtdPastores;
        entity.QtdProfetas = dto.QtdProfetas;
        entity.QtdMembros = dto.QtdMembros;
        entity.CapacidadeAssentos = dto.CapacidadeAssentos;
        entity.EnderecoCompleto = dto.EnderecoCompleto;
        entity.Latitude = dto.Latitude;
        entity.Longitude = dto.Longitude;
        entity.Status = dto.Status;
        entity.RedesSociaisJson = dto.RedesSociaisJson;
        entity.QrCodeDizimosUrl = dto.QrCodeDizimosUrl;

        var updated = await _repo.AtualizarAsync(entity);
        return ToDto(updated);
    }

    public Task<bool> EliminarAsync(Guid id) => _repo.EliminarAsync(id);

    private static ComunidadeDto ToDto(Comunidade c) => new()
    {
        Id = c.Id,
        Nome = c.Nome,
        Slogan = c.Slogan,
        Descricao = c.Descricao,
        QtdPastores = c.QtdPastores,
        QtdProfetas = c.QtdProfetas,
        QtdMembros = c.QtdMembros,
        CapacidadeAssentos = c.CapacidadeAssentos,
        EnderecoCompleto = c.EnderecoCompleto,
        Latitude = c.Latitude,
        Longitude = c.Longitude,
        Status = c.Status,
        RedesSociaisJson = c.RedesSociaisJson,
        QrCodeDizimosUrl = c.QrCodeDizimosUrl,
        DataCriacao = c.DataCriacao,
        Unidades = c.Unidades.Select(u => new UnidadeIgrejaDto
        {
            Id = u.Id,
            ComunidadeId = u.ComunidadeId,
            TipoUnidade = u.TipoUnidade,
            Nome = u.Nome,
            LiderResponsavel = u.LiderResponsavel,
            EnderecoUnidade = u.EnderecoUnidade,
            Latitude = u.Latitude,
            Longitude = u.Longitude,
            QtdMembros = u.QtdMembros,
            HorarioCultosJson = u.HorarioCultosJson,
        }).ToList(),
        Fotos = c.Fotos.Select(f => new GaleriaFotoDto
        {
            Id = f.Id,
            Url = f.Url,
            Legenda = f.Legenda,
            ComunidadeId = f.ComunidadeId,
        }).ToList(),
    };
}

public class UnidadeIgrejaService : IUnidadeIgrejaService
{
    private readonly IUnidadeIgrejaRepository _repo;

    public UnidadeIgrejaService(IUnidadeIgrejaRepository repo) => _repo = repo;

    public async Task<IEnumerable<UnidadeIgrejaDto>> ObterPorComunidadeAsync(Guid comunidadeId)
    {
        var lista = await _repo.ObterPorComunidadeAsync(comunidadeId);
        return lista.Select(ToDto);
    }

    public async Task<UnidadeIgrejaDto?> ObterPorIdAsync(Guid id)
    {
        var u = await _repo.ObterPorIdAsync(id);
        return u is null ? null : ToDto(u);
    }

    public async Task<UnidadeIgrejaDto> CriarAsync(CriarUnidadeDto dto)
    {
        var entity = new UnidadeIgreja
        {
            ComunidadeId = dto.ComunidadeId,
            TipoUnidade = dto.TipoUnidade,
            Nome = dto.Nome,
            LiderResponsavel = dto.LiderResponsavel,
            EnderecoUnidade = dto.EnderecoUnidade,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            QtdMembros = dto.QtdMembros,
            HorarioCultosJson = dto.HorarioCultosJson,
        };
        var created = await _repo.CriarAsync(entity);
        return ToDto(created);
    }

    public async Task<UnidadeIgrejaDto?> AtualizarAsync(Guid id, CriarUnidadeDto dto)
    {
        var entity = await _repo.ObterPorIdAsync(id);
        if (entity is null) return null;

        entity.ComunidadeId = dto.ComunidadeId;
        entity.TipoUnidade = dto.TipoUnidade;
        entity.Nome = dto.Nome;
        entity.LiderResponsavel = dto.LiderResponsavel;
        entity.EnderecoUnidade = dto.EnderecoUnidade;
        entity.Latitude = dto.Latitude;
        entity.Longitude = dto.Longitude;
        entity.QtdMembros = dto.QtdMembros;
        entity.HorarioCultosJson = dto.HorarioCultosJson;

        var updated = await _repo.AtualizarAsync(entity);
        return ToDto(updated);
    }

    public Task<bool> EliminarAsync(Guid id) => _repo.EliminarAsync(id);

    private static UnidadeIgrejaDto ToDto(UnidadeIgreja u) => new()
    {
        Id = u.Id,
        ComunidadeId = u.ComunidadeId,
        TipoUnidade = u.TipoUnidade,
        Nome = u.Nome,
        LiderResponsavel = u.LiderResponsavel,
        EnderecoUnidade = u.EnderecoUnidade,
        Latitude = u.Latitude,
        Longitude = u.Longitude,
        QtdMembros = u.QtdMembros,
        HorarioCultosJson = u.HorarioCultosJson,
    };
}

public class GaleriaFotoService : IGaleriaFotoService
{
    private readonly IGaleriaFotoRepository _repo;

    public GaleriaFotoService(IGaleriaFotoRepository repo) => _repo = repo;

    public async Task<IEnumerable<GaleriaFotoDto>> ObterPorComunidadeAsync(Guid comunidadeId)
    {
        var lista = await _repo.ObterPorComunidadeAsync(comunidadeId);
        return lista.Select(f => new GaleriaFotoDto
        {
            Id = f.Id,
            Url = f.Url,
            Legenda = f.Legenda,
            ComunidadeId = f.ComunidadeId,
        });
    }

    public async Task<GaleriaFotoDto> CriarAsync(CriarGaleriaFotoDto dto)
    {
        var entity = new GaleriaFoto
        {
            Url = dto.Url,
            Legenda = dto.Legenda,
            ComunidadeId = dto.ComunidadeId,
        };
        var created = await _repo.CriarAsync(entity);
        return new GaleriaFotoDto
        {
            Id = created.Id,
            Url = created.Url,
            Legenda = created.Legenda,
            ComunidadeId = created.ComunidadeId,
        };
    }

    public Task<bool> EliminarAsync(Guid id) => _repo.EliminarAsync(id);
}
