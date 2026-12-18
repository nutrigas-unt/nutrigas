using Microsoft.EntityFrameworkCore;
using Npgsql;
using Nutrigas.Api.Data;
using Nutrigas.Api.DTOs;
using Nutrigas.Api.Interfaces;
using Nutrigas.Api.Models;

namespace Nutrigas.Api.Services;

public class ColaboradorService : IColaboradorService
{
    private const string Pendiente = "pendiente";
    private const string Habilitado = "habilitado";
    private const string Baja = "baja";
    private static readonly string[] EstadosValidos = { Pendiente, Habilitado, Baja };

    private readonly NutrigasDbContext _db;

    public ColaboradorService(NutrigasDbContext db)
    {
        _db = db;
    }

    public async Task<ColaboradorServiceResult<ColaboradorResponseDto>> RegistrarAsync(RegistrarColaboradorRequestDto dto)
    {
        // AuthService busca el DNI por igualdad exacta, así que lo guardamos solo con dígitos
        // ("40.123.456" -> "40123456"). Sin esto, ese colaborador nunca podría iniciar sesión.
        var dni = new string((dto.Dni ?? string.Empty).Where(char.IsDigit).ToArray());
        if (dni.Length is < 7 or > 8)
        {
            return Fail<ColaboradorResponseDto>(StatusCodes.Status400BadRequest, "El DNI debe tener 7 u 8 dígitos numéricos.");
        }

        var nombre = (dto.NombreCompleto ?? string.Empty).Trim();
        var carrera = (dto.Carrera ?? string.Empty).Trim();
        if (nombre.Length == 0 || carrera.Length == 0)
        {
            return Fail<ColaboradorResponseDto>(StatusCodes.Status400BadRequest, "El nombre completo y la carrera son obligatorios.");
        }

        if (await _db.Colaboradores.AnyAsync(c => c.Dni == dni))
        {
            return Fail<ColaboradorResponseDto>(StatusCodes.Status409Conflict, "Ya existe una inscripción con ese DNI.");
        }

        var colaborador = new Colaborador
        {
            Dni = dni,
            NombreCompleto = nombre,
            Carrera = carrera,
            Estado = Pendiente, // siempre pendiente: lo aprueba un administrador
            FechaInscripcion = DateTime.UtcNow
        };

        _db.Colaboradores.Add(colaborador);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            // Dos pedidos simultáneos pueden pasar el AnyAsync; el índice único de la BD es la garantía final.
            return Fail<ColaboradorResponseDto>(StatusCodes.Status409Conflict, "Ya existe una inscripción con ese DNI.");
        }

        return Ok(StatusCodes.Status201Created, ToDto(colaborador));
    }

    public async Task<ColaboradorServiceResult<IReadOnlyList<ColaboradorResponseDto>>> ListarAsync(string? estado)
    {
        var query = _db.Colaboradores.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(estado))
        {
            var estadoNormalizado = estado.Trim().ToLowerInvariant();
            if (!EstadosValidos.Contains(estadoNormalizado))
            {
                return Fail<IReadOnlyList<ColaboradorResponseDto>>(
                    StatusCodes.Status400BadRequest,
                    "Estado inválido. Valores permitidos: pendiente, habilitado, baja.");
            }

            query = query.Where(c => c.Estado == estadoNormalizado);
        }

        var items = await query
            .OrderByDescending(c => c.FechaInscripcion)
            .Select(c => new ColaboradorResponseDto
            {
                Id = c.Id,
                Dni = c.Dni,
                NombreCompleto = c.NombreCompleto,
                Carrera = c.Carrera,
                Estado = c.Estado,
                FechaInscripcion = c.FechaInscripcion
            })
            .ToListAsync();

        return Ok<IReadOnlyList<ColaboradorResponseDto>>(StatusCodes.Status200OK, items);
    }

    public Task<ColaboradorServiceResult<ColaboradorResponseDto>> HabilitarAsync(int id) =>
        CambiarEstadoAsync(id, Habilitado);

    public Task<ColaboradorServiceResult<ColaboradorResponseDto>> DarDeBajaAsync(int id) =>
        CambiarEstadoAsync(id, Baja);

    private async Task<ColaboradorServiceResult<ColaboradorResponseDto>> CambiarEstadoAsync(int id, string nuevoEstado)
    {
        // Sin AsNoTracking: EF "rastrea" esta entidad y, al cambiar Estado, genera el UPDATE en SaveChanges.
        var colaborador = await _db.Colaboradores.FirstOrDefaultAsync(c => c.Id == id);
        if (colaborador is null)
        {
            return Fail<ColaboradorResponseDto>(StatusCodes.Status404NotFound, "Colaborador no encontrado.");
        }

        if (string.Equals(colaborador.Estado, nuevoEstado, StringComparison.OrdinalIgnoreCase))
        {
            return Fail<ColaboradorResponseDto>(StatusCodes.Status409Conflict, $"El colaborador ya está en estado '{nuevoEstado}'.");
        }

        colaborador.Estado = nuevoEstado;
        await _db.SaveChangesAsync();

        return Ok(StatusCodes.Status200OK, ToDto(colaborador));
    }

    private static ColaboradorResponseDto ToDto(Colaborador c) => new()
    {
        Id = c.Id,
        Dni = c.Dni,
        NombreCompleto = c.NombreCompleto,
        Carrera = c.Carrera,
        Estado = c.Estado,
        FechaInscripcion = c.FechaInscripcion
    };

    private static ColaboradorServiceResult<T> Ok<T>(int statusCode, T data) =>
        new(true, statusCode, null, data);

    private static ColaboradorServiceResult<T> Fail<T>(int statusCode, string message) =>
        new(false, statusCode, message, default);
}
