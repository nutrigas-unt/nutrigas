namespace Nutrigas.Api.DTOs;

public class CalendarioDiaDto
{
    public DateOnly Fecha { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string? TipoBloqueo { get; set; }
    public string? Motivo { get; set; }
}