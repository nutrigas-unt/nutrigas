using Microsoft.EntityFrameworkCore;
using Nutrigas.Api.Models;

namespace Nutrigas.Api.Data;

/// <summary>
/// Contexto principal de Entity Framework Core para PostgreSQL (Npgsql).
/// </summary>
public class NutrigasDbContext : DbContext
{
    public NutrigasDbContext(DbContextOptions<NutrigasDbContext> options)
        : base(options)
    {
    }

    public DbSet<UsuarioAdmin> UsuariosAdmin => Set<UsuarioAdmin>();
    public DbSet<Colaborador> Colaboradores => Set<Colaborador>();
    public DbSet<Turno> Turnos => Set<Turno>();
    public DbSet<TurnoColaborador> TurnoColaboradores => Set<TurnoColaborador>();
    public DbSet<DiaBloqueado> DiasBloqueados => Set<DiaBloqueado>();
    public DbSet<PlanillaBiodigestor> PlanillasBiodigestor => Set<PlanillaBiodigestor>();
    public DbSet<RegistroActividad> RegistroActividad => Set<RegistroActividad>();
    public DbSet<ImagenCarrusel> ImagenesCarrusel => Set<ImagenCarrusel>();
    public DbSet<EstadisticaPublica> EstadisticasPublicas => Set<EstadisticaPublica>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Índices únicos obligatorios
        modelBuilder.Entity<UsuarioAdmin>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<Colaborador>()
            .HasIndex(c => c.Dni)
            .IsUnique();

        modelBuilder.Entity<DiaBloqueado>()
            .HasIndex(d => d.Fecha)
            .IsUnique();

        modelBuilder.Entity<TurnoColaborador>()
            .HasIndex(tc => new { tc.TurnoId, tc.ColaboradorId })
            .IsUnique();

        // Relaciones explícitas con comportamiento seguro ante borrado
        modelBuilder.Entity<TurnoColaborador>()
            .HasOne(tc => tc.Turno)
            .WithMany(t => t.TurnoColaboradores)
            .HasForeignKey(tc => tc.TurnoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TurnoColaborador>()
            .HasOne(tc => tc.Colaborador)
            .WithMany(c => c.TurnoColaboradores)
            .HasForeignKey(tc => tc.ColaboradorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DiaBloqueado>()
            .HasOne(d => d.UsuarioAdmin)
            .WithMany(u => u.DiasBloqueados)
            .HasForeignKey(d => d.UsuarioAdminId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PlanillaBiodigestor>()
            .HasOne(p => p.Turno)
            .WithMany(t => t.PlanillasBiodigestor)
            .HasForeignKey(p => p.TurnoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PlanillaBiodigestor>()
            .HasOne(p => p.Colaborador)
            .WithMany(c => c.PlanillasBiodigestor)
            .HasForeignKey(p => p.ColaboradorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RegistroActividad>()
            .HasOne(r => r.Colaborador)
            .WithMany(c => c.RegistrosActividad)
            .HasForeignKey(r => r.ColaboradorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RegistroActividad>()
            .HasOne(r => r.Turno)
            .WithMany(t => t.RegistrosActividad)
            .HasForeignKey(r => r.TurnoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ImagenCarrusel>()
            .HasOne(i => i.UsuarioAdmin)
            .WithMany(u => u.ImagenesCarrusel)
            .HasForeignKey(i => i.UsuarioAdminId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<EstadisticaPublica>()
            .HasOne(e => e.UsuarioAdmin)
            .WithMany(u => u.EstadisticasPublicas)
            .HasForeignKey(e => e.UsuarioAdminId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
