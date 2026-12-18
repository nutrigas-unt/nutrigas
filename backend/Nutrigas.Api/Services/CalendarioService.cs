using Microsoft.EntityFrameworkCore;
using Nutrigas.Api.Data;
using Nutrigas.Api.DTOs;
using Nutrigas.Api.Interfaces;

namespace Nutrigas.Api.Services;

public class CalendarioService : ICalendarioService
{
    private readonly NutrigasDbContext _context;

    public CalendarioService(NutrigasDbContext context)
    {
        _context = context;
    }

    public async Task<List<CalendarioDiaDto>> ObtenerCalendarioAsync(
        DateOnly desde,
        DateOnly hasta)
    {
        var diasBloqueados = await _context.DiasBloqueados
            .Where(d => d.Fecha >= desde && d.Fecha <= hasta)
            .ToListAsync();

        var bloqueosPorFecha = diasBloqueados
            .ToDictionary(d => d.Fecha);

        var calendario = new List<CalendarioDiaDto>();

        for (var fecha = desde; fecha <= hasta; fecha = fecha.AddDays(1))
        {
            var dia = new CalendarioDiaDto
            {
                Fecha = fecha
            };

            if (fecha.DayOfWeek == DayOfWeek.Saturday ||
                fecha.DayOfWeek == DayOfWeek.Sunday)
            {
                dia.Estado = "fin_de_semana";
            }
            else if (bloqueosPorFecha.TryGetValue(fecha, out var bloqueo))
            {
                dia.Estado = "bloqueado";
                dia.TipoBloqueo = bloqueo.Tipo;
                dia.Motivo = bloqueo.Motivo;
            }
            else
            {
                dia.Estado = "disponible";
            }

            calendario.Add(dia);
        }

        return calendario;
    }
}