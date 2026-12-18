using Nutrigas.Api.DTOs;

namespace Nutrigas.Api.Interfaces;

public interface ICalendarioService
{
    Task<List<CalendarioDiaDto>> ObtenerCalendarioAsync(
        DateOnly desde,
        DateOnly hasta);
}