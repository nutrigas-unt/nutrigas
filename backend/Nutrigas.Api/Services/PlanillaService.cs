using Microsoft.EntityFrameworkCore;
using Nutrigas.Api.Data;
using Nutrigas.Api.DTOs;
using Nutrigas.Api.Interfaces;
using Nutrigas.Api.Models;

namespace Nutrigas.Api.Services;

public class PlanillaService : IPlanillaService
{
    private readonly NutrigasDbContext _db;

    public PlanillaService(NutrigasDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<PlanillaResponseDto>> GetPlanillasAsync(
        int? filterColaboradorId,
        int? turnoId,
        DateOnly? desde,
        DateOnly? hasta)
    {
        var query = _db.PlanillasBiodigestor
            .AsNoTracking()
            .Include(p => p.Turno)
            .Include(p => p.Colaborador)
            .AsQueryable();

        if (filterColaboradorId.HasValue)
        {
            query = query.Where(p => p.ColaboradorId == filterColaboradorId.Value);
        }

        if (turnoId.HasValue)
        {
            query = query.Where(p => p.TurnoId == turnoId.Value);
        }

        if (desde.HasValue)
        {
            query = query.Where(p => p.Turno.Fecha >= desde.Value);
        }

        if (hasta.HasValue)
        {
            query = query.Where(p => p.Turno.Fecha <= hasta.Value);
        }

        var planillas = await query
            .OrderByDescending(p => p.Turno.Fecha)
            .ThenByDescending(p => p.FechaCarga)
            .ToListAsync();

        if (planillas.Count == 0)
        {
            return Array.Empty<PlanillaResponseDto>();
        }

        var turnoIds = planillas.Select(p => p.TurnoId).Distinct().ToList();
        var colaboradorIds = planillas.Select(p => p.ColaboradorId).Distinct().ToList();

        var actividades = await _db.RegistroActividad
            .AsNoTracking()
            .Where(r => turnoIds.Contains(r.TurnoId) && colaboradorIds.Contains(r.ColaboradorId))
            .ToListAsync();

        var actividadMap = actividades
            .GroupBy(r => (r.TurnoId, r.ColaboradorId))
            .ToDictionary(g => g.Key, g => g.First());

        return planillas
            .Select(p =>
            {
                actividadMap.TryGetValue((p.TurnoId, p.ColaboradorId), out var actividad);
                return MapToDto(p, actividad);
            })
            .ToList();
    }

    public async Task<PlanillaResponseDto?> GetPlanillaByIdAsync(int id)
    {
        var planilla = await _db.PlanillasBiodigestor
            .AsNoTracking()
            .Include(p => p.Turno)
            .Include(p => p.Colaborador)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (planilla is null)
        {
            return null;
        }

        var actividad = await _db.RegistroActividad
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.TurnoId == planilla.TurnoId && r.ColaboradorId == planilla.ColaboradorId);

        return MapToDto(planilla, actividad);
    }

    public async Task<PlanillaServiceResult<PlanillaResponseDto>> CreatePlanillaAsync(
        CreatePlanillaRequestDto dto,
        int authenticatedUserId,
        string authenticatedRole)
    {
        int colaboradorId;
        if (string.Equals(authenticatedRole, "colaborador", StringComparison.OrdinalIgnoreCase))
        {
            colaboradorId = authenticatedUserId;
        }
        else
        {
            if (!dto.ColaboradorId.HasValue || dto.ColaboradorId.Value <= 0)
            {
                return new PlanillaServiceResult<PlanillaResponseDto>(
                    false,
                    StatusCodes.Status400BadRequest,
                    "Debés indicar un colaboradorId válido para cargar la planilla como administrador.",
                    null);
            }
            colaboradorId = dto.ColaboradorId.Value;
        }

        var colaborador = await _db.Colaboradores.FirstOrDefaultAsync(c => c.Id == colaboradorId);
        if (colaborador is null)
        {
            return new PlanillaServiceResult<PlanillaResponseDto>(
                false,
                StatusCodes.Status404NotFound,
                "No se encontró el colaborador especificado.",
                null);
        }

        if (string.Equals(authenticatedRole, "colaborador", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(colaborador.Estado, "habilitado", StringComparison.OrdinalIgnoreCase))
        {
            return new PlanillaServiceResult<PlanillaResponseDto>(
                false,
                StatusCodes.Status403Forbidden,
                "Acceso denegado: solo los colaboradores habilitados pueden cargar planillas.",
                null);
        }

        Turno? turno;
        if (dto.TurnoId.HasValue && dto.TurnoId.Value > 0)
        {
            turno = await _db.Turnos.FirstOrDefaultAsync(t => t.Id == dto.TurnoId.Value);
            if (turno is null)
            {
                return new PlanillaServiceResult<PlanillaResponseDto>(
                    false,
                    StatusCodes.Status404NotFound,
                    "No se encontró el turno especificado.",
                    null);
            }
        }
        else
        {
            var fecha = dto.Fecha ?? DateOnly.FromDateTime(DateTime.UtcNow);
            turno = await _db.Turnos
                .OrderBy(t => t.Id)
                .FirstOrDefaultAsync(t => t.Fecha == fecha);

            if (turno is null)
            {
                turno = new Turno
                {
                    Fecha = fecha,
                    Horario = "09:00 - 11:00",
                    CupoMinimo = 2,
                    CupoMaximo = 3,
                    Estado = "disponible"
                };
                _db.Turnos.Add(turno);
                await _db.SaveChangesAsync();
            }
        }

        var planilla = new PlanillaBiodigestor
        {
            TurnoId = turno.Id,
            ColaboradorId = colaborador.Id,
            KilosResiduos = dto.KilosResiduos,
            LitrosBiol = dto.LitrosBiol,
            Ph = dto.Ph,
            Temperatura = dto.Temperatura,
            Observaciones = string.IsNullOrWhiteSpace(dto.Observaciones) ? null : dto.Observaciones.Trim(),
            FechaCarga = DateTime.UtcNow
        };
        _db.PlanillasBiodigestor.Add(planilla);

        var horas = dto.HorasRegistradas ?? (dto.Asistio ? 2.0m : 0m);
        var actividad = await _db.RegistroActividad
            .FirstOrDefaultAsync(r => r.ColaboradorId == colaborador.Id && r.TurnoId == turno.Id);

        if (actividad is null)
        {
            actividad = new RegistroActividad
            {
                ColaboradorId = colaborador.Id,
                TurnoId = turno.Id,
                Asistio = dto.Asistio,
                HorasRegistradas = horas,
                Fecha = turno.Fecha
            };
            _db.RegistroActividad.Add(actividad);
        }
        else
        {
            actividad.Asistio = dto.Asistio;
            actividad.HorasRegistradas = horas;
            actividad.Fecha = turno.Fecha;
        }

        await _db.SaveChangesAsync();

        planilla.Turno = turno;
        planilla.Colaborador = colaborador;

        return new PlanillaServiceResult<PlanillaResponseDto>(
            true,
            StatusCodes.Status201Created,
            null,
            MapToDto(planilla, actividad));
    }

    public async Task<PlanillaServiceResult<PlanillaResponseDto>> UpdatePlanillaAsync(
        int id,
        UpdatePlanillaRequestDto dto)
    {
        var planilla = await _db.PlanillasBiodigestor
            .Include(p => p.Turno)
            .Include(p => p.Colaborador)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (planilla is null)
        {
            return new PlanillaServiceResult<PlanillaResponseDto>(
                false,
                StatusCodes.Status404NotFound,
                "Planilla no encontrada.",
                null);
        }

        planilla.KilosResiduos = dto.KilosResiduos;
        planilla.LitrosBiol = dto.LitrosBiol;
        planilla.Ph = dto.Ph;
        planilla.Temperatura = dto.Temperatura;
        planilla.Observaciones = string.IsNullOrWhiteSpace(dto.Observaciones) ? null : dto.Observaciones.Trim();

        var actividad = await _db.RegistroActividad
            .FirstOrDefaultAsync(r => r.ColaboradorId == planilla.ColaboradorId && r.TurnoId == planilla.TurnoId);

        if (dto.Asistio.HasValue || dto.HorasRegistradas.HasValue)
        {
            if (actividad is null)
            {
                var asistio = dto.Asistio ?? true;
                var horas = dto.HorasRegistradas ?? (asistio ? 2.0m : 0m);
                actividad = new RegistroActividad
                {
                    ColaboradorId = planilla.ColaboradorId,
                    TurnoId = planilla.TurnoId,
                    Asistio = asistio,
                    HorasRegistradas = horas,
                    Fecha = planilla.Turno.Fecha
                };
                _db.RegistroActividad.Add(actividad);
            }
            else
            {
                if (dto.Asistio.HasValue)
                {
                    actividad.Asistio = dto.Asistio.Value;
                    if (!dto.HorasRegistradas.HasValue)
                    {
                        if (!dto.Asistio.Value)
                        {
                            actividad.HorasRegistradas = 0m;
                        }
                        else if (actividad.HorasRegistradas == 0m)
                        {
                            actividad.HorasRegistradas = 2.0m;
                        }
                    }
                }

                if (dto.HorasRegistradas.HasValue)
                {
                    actividad.HorasRegistradas = dto.HorasRegistradas.Value;
                }
            }
        }

        await _db.SaveChangesAsync();

        return new PlanillaServiceResult<PlanillaResponseDto>(
            true,
            StatusCodes.Status200OK,
            null,
            MapToDto(planilla, actividad));
    }

    private static PlanillaResponseDto MapToDto(PlanillaBiodigestor planilla, RegistroActividad? actividad)
    {
        return new PlanillaResponseDto
        {
            Id = planilla.Id,
            TurnoId = planilla.TurnoId,
            FechaTurno = planilla.Turno.Fecha,
            HorarioTurno = planilla.Turno.Horario,
            ColaboradorId = planilla.ColaboradorId,
            ColaboradorNombre = planilla.Colaborador.NombreCompleto,
            ColaboradorDni = planilla.Colaborador.Dni,
            KilosResiduos = planilla.KilosResiduos,
            LitrosBiol = planilla.LitrosBiol,
            Ph = planilla.Ph,
            Temperatura = planilla.Temperatura,
            Asistio = actividad?.Asistio ?? false,
            HorasRegistradas = actividad?.HorasRegistradas ?? 0m,
            Observaciones = planilla.Observaciones,
            FechaCarga = planilla.FechaCarga
        };
    }
}
