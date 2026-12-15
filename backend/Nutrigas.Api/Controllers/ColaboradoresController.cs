using Microsoft.AspNetCore.Mvc;

namespace Nutrigas.Api.Controllers;

/// <summary>
/// Endpoints de inscripción pública de colaboradores (DNI, nombre completo, carrera) y habilitación/baja administrativa.
/// Tarjetas Trello asociadas: [DEMO-04], [ETAPA2-01].
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ColaboradoresController : ControllerBase
{
    [HttpGet("status")]
    public IActionResult GetStatus()
    {
        return Ok(new { module = "Colaboradores", card = "DEMO-04", status = "Inicializado" });
    }
}
