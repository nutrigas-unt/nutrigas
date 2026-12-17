using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Nutrigas.Api.Data;
using Nutrigas.Api.DTOs;
using Nutrigas.Api.Interfaces;
using Nutrigas.Api.Models;

namespace Nutrigas.Api.Services;

public class AuthService : IAuthService
{
    private readonly NutrigasDbContext _db;
    private readonly IConfiguration _configuration;
    private readonly PasswordHasher<UsuarioAdmin> _passwordHasher = new();

    public AuthService(NutrigasDbContext db, IConfiguration configuration)
    {
        _db = db;
        _configuration = configuration;
    }

    public async Task<AuthResult> LoginPorDniAsync(string dni)
    {
        var cleanDni = (dni ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(cleanDni))
        {
            return new AuthResult(false, StatusCodes.Status400BadRequest, "Ingresá tu DNI.", null);
        }

        var colaborador = await _db.Colaboradores
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Dni == cleanDni);

        if (colaborador is null)
        {
            return new AuthResult(false, StatusCodes.Status401Unauthorized, "No existe un colaborador registrado con ese DNI.", null);
        }

        if (string.Equals(colaborador.Estado, "pendiente", StringComparison.OrdinalIgnoreCase))
        {
            return new AuthResult(false, StatusCodes.Status403Forbidden, "Tu inscripción aún está pendiente de aprobación por un administrador.", null);
        }

        if (!string.Equals(colaborador.Estado, "habilitado", StringComparison.OrdinalIgnoreCase))
        {
            return new AuthResult(false, StatusCodes.Status403Forbidden, "Acceso denegado: el colaborador no se encuentra habilitado.", null);
        }

        const string rol = "colaborador";
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, colaborador.Id.ToString()),
            new(ClaimTypes.Name, colaborador.NombreCompleto),
            new(ClaimTypes.Role, rol),
            new("rol", rol),
            new("dni", colaborador.Dni)
        };

        var token = GenerateJwtToken(claims);

        var response = new AuthResponseDto
        {
            Token = token,
            User = new AuthUserDto
            {
                Id = colaborador.Id,
                Nombre = colaborador.NombreCompleto,
                Rol = rol,
                Dni = colaborador.Dni,
                Carrera = colaborador.Carrera
            }
        };

        return new AuthResult(true, StatusCodes.Status200OK, null, response);
    }

    public async Task<AuthResult> LoginAdminAsync(string email, string password)
    {
        var normalizedEmail = (email ?? string.Empty).Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(normalizedEmail) || string.IsNullOrEmpty(password))
        {
            return new AuthResult(false, StatusCodes.Status400BadRequest, "Completá correo y contraseña.", null);
        }

        var admin = await _db.UsuariosAdmin
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail);

        if (admin is null || !admin.Activo)
        {
            return new AuthResult(false, StatusCodes.Status401Unauthorized, "Credenciales inválidas o cuenta inactiva.", null);
        }

        var verificationResult = _passwordHasher.VerifyHashedPassword(admin, admin.PasswordHash, password);
        if (verificationResult == PasswordVerificationResult.Failed)
        {
            return new AuthResult(false, StatusCodes.Status401Unauthorized, "Credenciales inválidas.", null);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, admin.Id.ToString()),
            new(ClaimTypes.Name, admin.Nombre),
            new(ClaimTypes.Email, admin.Email),
            new(ClaimTypes.Role, admin.Rol),
            new("rol", admin.Rol)
        };

        var token = GenerateJwtToken(claims);

        var response = new AuthResponseDto
        {
            Token = token,
            User = new AuthUserDto
            {
                Id = admin.Id,
                Nombre = admin.Nombre,
                Rol = admin.Rol,
                Email = admin.Email
            }
        };

        return new AuthResult(true, StatusCodes.Status200OK, null, response);
    }

    private string GenerateJwtToken(IEnumerable<Claim> claims)
    {
        var jwtSection = _configuration.GetSection("Jwt");
        var key = jwtSection["Key"] ?? throw new InvalidOperationException("La clave Jwt:Key no está configurada.");
        var issuer = jwtSection["Issuer"] ?? "Nutrigas.Api";
        var audience = jwtSection["Audience"] ?? "Nutrigas.Frontend";
        var expireHours = int.TryParse(jwtSection["ExpireHours"], out var hours) ? hours : 12;

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var tokenDescriptor = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(expireHours),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
    }
}
