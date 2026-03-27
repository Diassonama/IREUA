using IREUA.Domain.Entities;
using IREUA.Domain.Interfaces;
using IREUA.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace IREUA.Infrastructure.Repositories;

public class ComunidadeRepository : IComunidadeRepository
{
    private readonly AppDbContext _ctx;
    public ComunidadeRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<Comunidade>> ObterTodosAsync() =>
        await _ctx.Comunidades
            .AsNoTracking()
            .Include(c => c.Unidades)
            .Include(c => c.Fotos)
            .OrderBy(c => c.Nome)
            .ToListAsync();

    public async Task<Comunidade?> ObterPorIdAsync(Guid id) =>
        await _ctx.Comunidades
            .Include(c => c.Unidades)
            .Include(c => c.Fotos)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<Comunidade> CriarAsync(Comunidade comunidade)
    {
        _ctx.Comunidades.Add(comunidade);
        await _ctx.SaveChangesAsync();
        return comunidade;
    }

    public async Task<Comunidade> AtualizarAsync(Comunidade comunidade)
    {
        _ctx.Comunidades.Update(comunidade);
        await _ctx.SaveChangesAsync();
        return comunidade;
    }

    public async Task<bool> EliminarAsync(Guid id)
    {
        var entity = await _ctx.Comunidades.FindAsync(id);
        if (entity is null) return false;
        _ctx.Comunidades.Remove(entity);
        await _ctx.SaveChangesAsync();
        return true;
    }
}

public class UnidadeIgrejaRepository : IUnidadeIgrejaRepository
{
    private readonly AppDbContext _ctx;
    public UnidadeIgrejaRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<UnidadeIgreja>> ObterPorComunidadeAsync(Guid comunidadeId) =>
        await _ctx.UnidadesIgreja
            .AsNoTracking()
            .Where(u => u.ComunidadeId == comunidadeId)
            .OrderBy(u => u.Nome)
            .ToListAsync();

    public async Task<UnidadeIgreja?> ObterPorIdAsync(Guid id) =>
        await _ctx.UnidadesIgreja.FindAsync(id);

    public async Task<UnidadeIgreja> CriarAsync(UnidadeIgreja unidade)
    {
        _ctx.UnidadesIgreja.Add(unidade);
        await _ctx.SaveChangesAsync();
        return unidade;
    }

    public async Task<UnidadeIgreja> AtualizarAsync(UnidadeIgreja unidade)
    {
        _ctx.UnidadesIgreja.Update(unidade);
        await _ctx.SaveChangesAsync();
        return unidade;
    }

    public async Task<bool> EliminarAsync(Guid id)
    {
        var entity = await _ctx.UnidadesIgreja.FindAsync(id);
        if (entity is null) return false;
        _ctx.UnidadesIgreja.Remove(entity);
        await _ctx.SaveChangesAsync();
        return true;
    }
}

public class GaleriaFotoRepository : IGaleriaFotoRepository
{
    private readonly AppDbContext _ctx;
    public GaleriaFotoRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task<IEnumerable<GaleriaFoto>> ObterPorComunidadeAsync(Guid comunidadeId) =>
        await _ctx.GaleriaFotos
            .AsNoTracking()
            .Where(f => f.ComunidadeId == comunidadeId)
            .ToListAsync();

    public async Task<GaleriaFoto> CriarAsync(GaleriaFoto foto)
    {
        _ctx.GaleriaFotos.Add(foto);
        await _ctx.SaveChangesAsync();
        return foto;
    }

    public async Task<bool> EliminarAsync(Guid id)
    {
        var entity = await _ctx.GaleriaFotos.FindAsync(id);
        if (entity is null) return false;
        _ctx.GaleriaFotos.Remove(entity);
        await _ctx.SaveChangesAsync();
        return true;
    }
}
