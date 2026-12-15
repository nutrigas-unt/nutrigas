using Microsoft.AspNetCore.Mvc;

namespace Nutrigas.Api.Controllers;

/// <summary>
/// Endpoints de calendario hábil (lunes a viernes), reserva/baja de turnos (cupo 2 a 3, máx. 1/semana) y gestión administrativa.
/// Tarjetas Trello asociadas: [DEMO-06], [DEMO-07], [DEMO-08].
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TurnosController : ControllerBase
{
    [HttpGet("status")]
    public IActionResult GetStatus()
    {
        return Ok(new { module = "Turnos", cards = new[] { "DEMO-06", "DEMO-07", "DEMO-08" }, status = "Inicializado" });
    }
}
