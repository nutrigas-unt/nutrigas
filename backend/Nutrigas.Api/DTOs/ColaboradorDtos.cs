using System.ComponentModel.DataAnnotations;

namespace Nutrigas.Api.DTOs;

/// <summary>
/// Datos que envía un postulante al inscribirse. No incluye Id ni Estado a propósito:
/// el servidor siempre fija el estado en "pendiente".
/// </summary>
public class RegistrarColaboradorRequestDto
{
    [Required(ErrorMessage = "El DNI es obligatorio.")]
    [MaxLength(20)]
    public string Dni { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [MaxLength(200)]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required(ErrorMessage = "La carrera es obligatoria.")]
    [MaxLength(150)]
    public string Carrera { get; set; } = string.Empty;
}

public class ColaboradorResponseDto
{
    public int Id { get; set; }
    public string Dni { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public string Carrera { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public DateTime FechaInscripcion { get; set; }
}
