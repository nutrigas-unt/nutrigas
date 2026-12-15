using Microsoft.EntityFrameworkCore;

namespace Nutrigas.Api.Data;

/// <summary>
/// Contexto principal de Entity Framework Core para PostgreSQL (Npgsql).
/// Entidades base planificadas en Documento de Organización Técnica v0.4 ([DEMO-01]):
/// - UsuariosAdmin (id, nombre, email, password_hash, rol, activo)
/// - Colaboradores (id, dni único, nombre_completo, carrera, estado, fecha_inscripcion)
/// - Turnos (id, fecha, horario, cupo_minimo, cupo_maximo, estado, motivo_estado)
/// - TurnoColaboradores (id, turno_id, colaborador_id, fecha_reserva, estado)
/// - DiasBloqueados (id, fecha, tipo, motivo, usuario_admin_id)
/// - PlanillasBiodigestor (id, turno_id, colaborador_id, kilos_residuos, litros_biol, ph, temperatura, fecha_carga)
/// - RegistroActividad (id, colaborador_id, turno_id, asistio, horas_registradas, fecha)
/// - ImagenesCarrusel (id, titulo, url_imagen, orden, activo, usuario_admin_id)
/// - EstadisticasPublicas (id, periodo, indicador, valor, unidad, fecha_referencia, usuario_admin_id)
/// </summary>
public class NutrigasDbContext : DbContext
{
    public NutrigasDbContext(DbContextOptions<NutrigasDbContext> options)
        : base(options)
    {
    }

    // TODO [DEMO-01]: Declarar DbSet<T> para cada una de las 9 entidades principales y configurar restricciones en OnModelCreating.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}
