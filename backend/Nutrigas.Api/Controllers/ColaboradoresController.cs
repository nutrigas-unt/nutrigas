using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nutrigas.Api.DTOs;
using Nutrigas.Api.Interfaces;

namespace Nutrigas.Api.Controllers;

/// <summary>
/// Endpoints de inscripción pública de colaboradores (DNI, nombre completo, carrera) y habilitación/baja administrativa.
/// Tarjetas Trello asociadas: [DEMO-04], [ETAPA2-01].
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ColaboradoresController : ControllerBase
{
    private readonly IColaboradorService _colaboradorService;

    public ColaboradoresController(IColaboradorService colaboradorService)
    {
        _colaboradorService = colaboradorService;
    }

    [HttpGet("status")]
    public IActionResult GetStatus()
    {
        return Ok(new { module = "Colaboradores", card = "DEMO-04", status = "Operativo" });
    }

    /// <summary>Inscripción pública: crea el colaborador en estado "pendiente".</summary>
    [AllowAnonymous]
    [HttpPost("inscripcion")]
    public async Task<IActionResult> Inscribir([FromBody] RegistrarColaboradorRequestDto request)
    {
        var result = await _colaboradorService.RegistrarAsync(request);
        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { message = result.ErrorMessage });
        }

        return StatusCode(result.StatusCode, result.Data);
    }

    /// <summary>Lista colaboradores; filtro opcional ?estado=pendiente|habilitado|baja.</summary>
    [Authorize(Roles = "admin-general,admin-informatico")]
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] string? estado)
    {
        var result = await _colaboradorService.ListarAsync(estado);
        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { message = result.ErrorMessage });
        }

        return Ok(result.Data);
    }

    [Authorize(Roles = "admin-general,admin-informatico")]
    [HttpPatch("{id:int}/habilitar")]
    public async Task<IActionResult> Habilitar(int id)
    {
        var result = await _colaboradorService.HabilitarAsync(id);
        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { message = result.ErrorMessage });
        }

        return Ok(result.Data);
    }

    [Authorize(Roles = "admin-general,admin-informatico")]
    [HttpPatch("{id:int}/baja")]
    public async Task<IActionResult> DarDeBaja(int id)
    {
        var result = await _colaboradorService.DarDeBajaAsync(id);
        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { message = result.ErrorMessage });
        }

        return Ok(result.Data);
    }
}
