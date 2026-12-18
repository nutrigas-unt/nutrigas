using Microsoft.AspNetCore.Mvc;
using Nutrigas.Api.Interfaces;


namespace Nutrigas.Api.Controllers;

/// <summary>
/// Endpoints de calendario hábil (lunes a viernes), reserva/baja de turnos (cupo 2 a 3, máx. 1/semana) y gestión administrativa.
/// Tarjetas Trello asociadas: [DEMO-06], [DEMO-07], [DEMO-08].
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TurnosController : ControllerBase
{
    private readonly ICalendarioService _calendarioService;

    public TurnosController(ICalendarioService calendarioService)
    {
        _calendarioService = calendarioService;
    }

    [HttpGet("calendario")]
    public async Task<IActionResult> ObtenerCalendario(
        [FromQuery] DateOnly desde,
        [FromQuery] DateOnly hasta)
    {
        if (desde == default || hasta == default)
        {
            return BadRequest(new
            {
                mensaje = "Debe indicar las fechas desde y hasta."
            });
        }

        if (desde > hasta)
        {
            return BadRequest(new
            {
                mensaje = "La fecha desde no puede ser posterior a hasta."
            });
        }

        var calendario = await _calendarioService
            .ObtenerCalendarioAsync(desde, hasta);

        return Ok(calendario);
    }
}
