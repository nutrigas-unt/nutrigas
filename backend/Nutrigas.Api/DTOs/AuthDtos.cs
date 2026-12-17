using System.ComponentModel.DataAnnotations;

namespace Nutrigas.Api.DTOs;

public class LoginDniRequestDto
{
    [Required(ErrorMessage = "El DNI es obligatorio.")]
    [MaxLength(20)]
    public string Dni { get; set; } = string.Empty;
}

public class LoginAdminRequestDto
{
    [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
    [EmailAddress(ErrorMessage = "El formato del correo electrónico no es válido.")]
    [MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    public string Password { get; set; } = string.Empty;
}

public class AuthUserDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public string? Dni { get; set; }
    public string? Email { get; set; }
    public string? Carrera { get; set; }
}

public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public AuthUserDto User { get; set; } = null!;
}
