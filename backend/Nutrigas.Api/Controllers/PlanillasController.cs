using Microsoft.AspNetCore.Mvc;

namespace Nutrigas.Api.Controllers;

/// <summary>
/// Endpoints para carga mobile-first de planillas del biodigestor (sin fotos), corrección administrativa y exportación CSV/Excel.
/// Tarjetas Trello asociadas: [DEMO-10], [ETAPA2-05].
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class PlanillasController : ControllerBase
{
    [HttpGet("status")]
    public IActionResult GetStatus()
    {
        return Ok(new { module = "Planillas", cards = new[] { "DEMO-10", "ETAPA2-05" }, status = "Inicializado" });
    }
}
