using Nutrigas.Api.DTOs;

namespace Nutrigas.Api.Interfaces;

public record AuthResult(bool Success, int StatusCode, string? ErrorMessage, AuthResponseDto? Data);

public interface IAuthService
{
    Task<AuthResult> LoginPorDniAsync(string dni);
    Task<AuthResult> LoginAdminAsync(string email, string password);
}
