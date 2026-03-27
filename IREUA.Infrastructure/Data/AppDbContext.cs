using IREUA.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace IREUA.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Rubrica> Rubricas => Set<Rubrica>();
    public DbSet<MembroLideranca> MembrosLideranca => Set<MembroLideranca>();
    public DbSet<Evento> Eventos => Set<Evento>();
    public DbSet<PedidoOracao> PedidosOracao => Set<PedidoOracao>();
    public DbSet<Comunidade> Comunidades => Set<Comunidade>();
    public DbSet<UnidadeIgreja> UnidadesIgreja => Set<UnidadeIgreja>();
    public DbSet<GaleriaFoto> GaleriaFotos => Set<GaleriaFoto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── Rubrica ────────────────────────────────────────────────────────────
        modelBuilder.Entity<Rubrica>(e =>
        {
            e.HasKey(r => r.Id);
            e.Property(r => r.Titulo).IsRequired().HasMaxLength(200);
            e.Property(r => r.Conteudo).IsRequired().HasColumnType("nvarchar(max)");
            e.Property(r => r.ReferenciaBiblica).HasMaxLength(100);
            e.Property(r => r.Categoria).HasMaxLength(80);
            e.HasIndex(r => r.DataPublicacao);
            e.HasIndex(r => r.Ativo);
        });

        // ── MembroLideranca ────────────────────────────────────────────────────
        modelBuilder.Entity<MembroLideranca>(e =>
        {
            e.HasKey(m => m.Id);
            e.Property(m => m.Nome).IsRequired().HasMaxLength(150);
            e.Property(m => m.Cargo).IsRequired().HasMaxLength(100);
            e.Property(m => m.FotoUrl).HasColumnType("nvarchar(max)");
            e.Property(m => m.BiografiaCurta).HasMaxLength(500);
            e.Property(m => m.RedesSociaisJson).HasColumnType("nvarchar(max)");
            e.HasIndex(m => m.OrdemExibicao);
        });

        // ── Evento ─────────────────────────────────────────────────────────────
        modelBuilder.Entity<Evento>(e =>
        {
            e.HasKey(ev => ev.Id);
            e.Property(ev => ev.Titulo).IsRequired().HasMaxLength(200);
            e.Property(ev => ev.Descricao).HasColumnType("nvarchar(max)");
            e.Property(ev => ev.Local).HasMaxLength(200);
            e.HasIndex(ev => ev.DataInicio);
            e.HasIndex(ev => ev.Ativo);
        });

        // ── PedidoOracao ───────────────────────────────────────────────────────
        modelBuilder.Entity<PedidoOracao>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.NomeSolicitante).IsRequired().HasMaxLength(150);
            e.Property(p => p.Email).HasMaxLength(200);
            e.Property(p => p.Pedido).IsRequired().HasColumnType("nvarchar(max)");
            e.HasIndex(p => p.Atendido);
        });

        // ── Comunidade ─────────────────────────────────────────────────────────
        modelBuilder.Entity<Comunidade>(e =>
        {
            e.HasKey(c => c.Id);
            e.Property(c => c.Nome).IsRequired().HasMaxLength(150);
            e.Property(c => c.Slogan).HasMaxLength(200);
            e.Property(c => c.Descricao).HasColumnType("nvarchar(max)");
            e.Property(c => c.Latitude).HasPrecision(10, 8);
            e.Property(c => c.Longitude).HasPrecision(11, 8);
            e.Property(c => c.RedesSociaisJson).HasColumnType("nvarchar(max)");
            e.Property(c => c.QrCodeDizimosUrl).HasColumnType("nvarchar(max)");
            e.Property(c => c.Status).HasConversion<string>();
            e.HasIndex(c => c.Status);

            e.HasMany(c => c.Unidades)
             .WithOne(u => u.Comunidade)
             .HasForeignKey(u => u.ComunidadeId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasMany(c => c.Fotos)
             .WithOne(f => f.Comunidade)
             .HasForeignKey(f => f.ComunidadeId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        // ── UnidadeIgreja ──────────────────────────────────────────────────────
        modelBuilder.Entity<UnidadeIgreja>(e =>
        {
            e.HasKey(u => u.Id);
            e.Property(u => u.Nome).IsRequired().HasMaxLength(150);
            e.Property(u => u.TipoUnidade).HasMaxLength(50);
            e.Property(u => u.LiderResponsavel).HasMaxLength(150);
            e.Property(u => u.EnderecoUnidade).HasMaxLength(300);
            e.Property(u => u.Latitude).HasPrecision(10, 8);
            e.Property(u => u.Longitude).HasPrecision(11, 8);
            e.Property(u => u.HorarioCultosJson).HasColumnType("nvarchar(max)");
            e.HasIndex(u => u.ComunidadeId);
        });

        // ── GaleriaFoto ────────────────────────────────────────────────────────
        modelBuilder.Entity<GaleriaFoto>(e =>
        {
            e.HasKey(f => f.Id);
            e.Property(f => f.Url).IsRequired().HasColumnType("nvarchar(max)");
            e.Property(f => f.Legenda).HasMaxLength(300);
            e.HasIndex(f => f.ComunidadeId);
        });
    }
}
