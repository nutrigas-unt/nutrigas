using Microsoft.AspNetCore.Mvc;

namespace Nutrigas.Api.Controllers;

/// <summary>
/// Endpoints de estadísticas públicas semanales y mensuales de carga manual (sin sensores).
/// Tarjeta Trello asociada: [ETAPA2-04].
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class EstadisticasController : ControllerBase
{
    [HttpGet("status")]
    public IActionResult GetStatus()
    {
        return Ok(new { module = "Estadisticas", card = "ETAPA2-04", status = "Inicializado" });
    }
}
