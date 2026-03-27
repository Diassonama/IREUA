using IREUA.Application.Interfaces;
using IREUA.Application.Services;
using IREUA.Domain.Interfaces;
using IREUA.Infrastructure.Data;
using IREUA.Infrastructure.Repositories;
using IREUA.Infrastructure.Services;using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IREUA.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString,
        string webRootPath)
    {
        // EF Core
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString,
                sql => sql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));

        // Repositories
        services.AddScoped<IRubricaRepository, RubricaRepository>();
        services.AddScoped<IMembroLiderancaRepository, MembroLiderancaRepository>();
        services.AddScoped<IEventoRepository, EventoRepository>();
        services.AddScoped<IPedidoOracaoRepository, PedidoOracaoRepository>();
        services.AddScoped<IComunidadeRepository, ComunidadeRepository>();
        services.AddScoped<IUnidadeIgrejaRepository, UnidadeIgrejaRepository>();
        services.AddScoped<IGaleriaFotoRepository, GaleriaFotoRepository>();

        // Application Services
        services.AddScoped<IRubricaService, RubricaService>();
        services.AddScoped<IMembroLiderancaService, MembroLiderancaService>();
        services.AddScoped<IEventoService, EventoService>();
        services.AddScoped<IPedidoOracaoService, PedidoOracaoService>();
        services.AddScoped<IComunidadeService, ComunidadeService>();
        services.AddScoped<IUnidadeIgrejaService, UnidadeIgrejaService>();
        services.AddScoped<IGaleriaFotoService, GaleriaFotoService>();

        // Photo service (local file system – swap for Azure Blob in production)
        services.AddSingleton<IFotoService>(_ => new LocalFotoService(webRootPath));

        return services;
    }
}
