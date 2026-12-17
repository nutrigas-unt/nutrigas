using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Nutrigas.Api.DTOs;
using Nutrigas.Api.Interfaces;

namespace Nutrigas.Api.Controllers;

/// <summary>
/// Endpoints de autenticación y autorización por roles (admin-informatico, admin-general, colaborador por DNI).
/// Tarjeta Trello asociada: [DEMO-02].
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpGet("status")]
    public IActionResult GetStatus()
    {
        return Ok(new { module = "Auth", card = "DEMO-02", status = "Operativo" });
    }

    [HttpPost("login-dni")]
    public async Task<IActionResult> LoginDni([FromBody] LoginDniRequestDto request)
    {
        var result = await _authService.LoginPorDniAsync(request.Dni);
        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { message = result.ErrorMessage });
        }

        return Ok(result.Data);
    }

    [HttpPost("login-admin")]
    public async Task<IActionResult> LoginAdmin([FromBody] LoginAdminRequestDto request)
    {
        var result = await _authService.LoginAdminAsync(request.Email, request.Password);
        if (!result.Success)
        {
            return StatusCode(result.StatusCode, new { message = result.ErrorMessage });
        }

        return Ok(result.Data);
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult GetCurrentUser()
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        int.TryParse(idClaim, out var userId);

        var nombre = User.FindFirstValue(ClaimTypes.Name) ?? string.Empty;
        var rol = User.FindFirstValue(ClaimTypes.Role) ?? User.FindFirstValue("rol") ?? string.Empty;
        var dni = User.FindFirstValue("dni");
        var email = User.FindFirstValue(ClaimTypes.Email);

        return Ok(new AuthUserDto
        {
            Id = userId,
            Nombre = nombre,
            Rol = rol,
            Dni = dni,
            Email = email
        });
    }
}
