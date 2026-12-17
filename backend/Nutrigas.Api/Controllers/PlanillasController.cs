using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nutrigas.Api.DTOs;
using Nutrigas.Api.Interfaces;

namespace Nutrigas.Api.Controllers;

/// <summary>
/// Endpoints para carga mobile-first de planillas del biodigestor (sin fotos), corrección administrativa y exportación CSV/Excel.
/// Tarjetas Trello asociadas: [DEMO-10], [ETAPA2-05].
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class PlanillasController : ControllerBase
{
    private readonly IPlanillaService _planillaService;

    public PlanillasController(IPlanillaService planillaService)
    {
        _planillaService = planillaService;
    }

    [HttpGet("status")]
    public IActionResult GetStatus()
    {
        return Ok(new { module = "Planillas", cards = new[] { "DEMO-10", "ETAPA2-05" }, status = "Operativo" });
    }

    [Authorize(Roles = "colaborador,admin-general,admin-informatico")]
    [HttpGet]
    public async Task<IActionResult> GetPlanillas(
        [FromQuery] int? colaboradorId,
        [FromQuery] int? turnoId,
        [FromQuery] DateOnly? desde,
        [FromQuery] DateOnly? hasta)
    {
        var (authenticatedUserId, authenticatedRole) = GetAuthenticatedUser();
        var effectiveColaboradorId = string.Equals(authenticatedRole, "colaborador", StringComparison.OrdinalIgnoreCase)
            ? authenticatedUserId
            : colaboradorId;

        var items = await _planillaService.GetPlanillasAsync(effectiveColaboradorId, turnoId, desde, hasta);
        return Ok(items);
    }

    [Authorize(Roles = "colaborador,admin-general,admin-informatico")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetPlanillaById(int id)
    {
        var planilla = await _planillaService.GetPlanillaByIdAsync(id);
        if (planilla is null)
        {
            return NotFound(new { message = "Planilla no encontrada." });
        }

        var (authenticatedUserId, authenticatedRole) = GetAuthenticatedUser();
        if (string.Equals(authenticatedRole, "colaborador", StringComparison.OrdinalIgnoreCase) &&
            planilla.ColaboradorId != authenticatedUserId)
        {
            return Forbid();
        }

        return Ok(planilla);
    }

    [Authorize(Roles = "colaborador,admin-general,admin-informatico")]
    [HttpPost]
    public async Task<IActionResult> CreatePlanilla([FromBody] CreatePlanillaRequestDto request)
    {
        var (authenticatedUserId, authenticatedRole) = GetAuthenticatedUser();
        if (authenticatedUserId <= 0 || string.IsNullOrWhiteSpace(authenticatedRole))
        {
            return Unauthorized(new { message = "No se pudo identificar al usuario autenticado." });
        }

        var result = await _planillaService.CreatePlanillaAsync(request, authenticatedUserId, authenticatedRole);
        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { message = result.ErrorMessage });
        }

        return CreatedAtAction(nameof(GetPlanillaById), new { id = result.Data!.Id }, result.Data);
    }

    [Authorize(Roles = "admin-general,admin-informatico")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdatePlanilla(int id, [FromBody] UpdatePlanillaRequestDto request)
    {
        var result = await _planillaService.UpdatePlanillaAsync(id, request);
        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { message = result.ErrorMessage });
        }

        return Ok(result.Data);
    }

    private (int UserId, string Role) GetAuthenticatedUser()
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        int.TryParse(idClaim, out var userId);
        var role = User.FindFirstValue(ClaimTypes.Role) ?? User.FindFirstValue("rol") ?? string.Empty;
        return (userId, role);
    }
}
