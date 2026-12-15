using Microsoft.AspNetCore.Mvc;

namespace Nutrigas.Api.Controllers;

/// <summary>
/// Endpoints del carrusel público de imágenes (carga/edición exclusiva de admin-general y admin-informatico).
/// Tarjeta Trello asociada: [ETAPA2-03].
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CarruselController : ControllerBase
{
    [HttpGet("status")]
    public IActionResult GetStatus()
    {
        return Ok(new { module = "Carrusel", card = "ETAPA2-03", status = "Inicializado" });
    }
}
