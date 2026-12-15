using Microsoft.AspNetCore.Mvc;

namespace Nutrigas.Api.Controllers;

/// <summary>
/// Endpoints de autenticación y autorización por roles (admin-informatico, admin-general, colaborador por DNI).
/// Tarjeta Trello asociada: [DEMO-02].
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    [HttpGet("status")]
    public IActionResult GetStatus()
    {
        return Ok(new { module = "Auth", card = "DEMO-02", status = "Inicializado" });
    }
}
