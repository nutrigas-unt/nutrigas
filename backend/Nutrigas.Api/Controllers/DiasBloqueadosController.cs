using Microsoft.AspNetCore.Mvc;

namespace Nutrigas.Api.Controllers;

/// <summary>
/// Endpoints para feriados nacionales argentinos, días de paro y cierres especiales (cancelación y aviso de motivo).
/// Tarjetas Trello asociadas: [DEMO-06], [DEMO-08].
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class DiasBloqueadosController : ControllerBase
{
    [HttpGet("status")]
    public IActionResult GetStatus()
    {
        return Ok(new { module = "DiasBloqueados", cards = new[] { "DEMO-06", "DEMO-08" }, status = "Inicializado" });
    }
}
