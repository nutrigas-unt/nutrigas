using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Nutrigas.Api.Models;

namespace Nutrigas.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");
        var db = scope.ServiceProvider.GetRequiredService<NutrigasDbContext>();

        try
        {
            await db.Database.MigrateAsync();

            var hasher = new PasswordHasher<UsuarioAdmin>();

            if (!await db.UsuariosAdmin.AnyAsync(u => u.Rol == "admin-informatico"))
            {
                var adminInformatico = new UsuarioAdmin
                {
                    Nombre = "Admin Informático NUTRIGAS",
                    Email = "informatico@nutrigas.unt.edu.ar",
                    Rol = "admin-informatico",
                    Activo = true,
                    FechaCreacion = DateTime.UtcNow
                };
                adminInformatico.PasswordHash = hasher.HashPassword(adminInformatico, "Nutrigas2026!");
                db.UsuariosAdmin.Add(adminInformatico);
            }

            if (!await db.UsuariosAdmin.AnyAsync(u => u.Rol == "admin-general"))
            {
                var adminGeneral = new UsuarioAdmin
                {
                    Nombre = "Admin General NUTRIGAS",
                    Email = "admin@nutrigas.unt.edu.ar",
                    Rol = "admin-general",
                    Activo = true,
                    FechaCreacion = DateTime.UtcNow
                };
                adminGeneral.PasswordHash = hasher.HashPassword(adminGeneral, "Nutrigas2026!");
                db.UsuariosAdmin.Add(adminGeneral);
            }

            if (!await db.Colaboradores.AnyAsync())
            {
                db.Colaboradores.AddRange(
                    new Colaborador
                    {
                        Dni = "40123456",
                        NombreCompleto = "Colaborador Demo",
                        Carrera = "Ingeniería Agronómica",
                        Estado = "habilitado",
                        FechaInscripcion = DateTime.UtcNow
                    },
                    new Colaborador
                    {
                        Dni = "41000111",
                        NombreCompleto = "Postulante Pendiente",
                        Carrera = "Biotecnología",
                        Estado = "pendiente",
                        FechaInscripcion = DateTime.UtcNow
                    },
                    new Colaborador
                    {
                        Dni = "42000222",
                        NombreCompleto = "Colaborador Dado de Baja",
                        Carrera = "Ingeniería Química",
                        Estado = "baja",
                        FechaInscripcion = DateTime.UtcNow
                    }
                );
            }

            if (!await db.Turnos.AnyAsync())
            {
                db.Turnos.Add(new Turno
                {
                    Fecha = DateOnly.FromDateTime(DateTime.UtcNow),
                    Horario = "09:00 - 11:00",
                    CupoMinimo = 2,
                    CupoMaximo = 3,
                    Estado = "disponible"
                });
            }

            await db.SaveChangesAsync();
            logger.LogInformation("Migraciones y semilla inicial verificadas correctamente.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al aplicar migraciones o ejecutar la semilla inicial de la base de datos.");
        }
    }
}
