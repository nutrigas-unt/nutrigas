using System.ComponentModel.DataAnnotations;

namespace Nutrigas.Api.DTOs;

public class CreatePlanillaRequestDto
{
    public int? TurnoId { get; set; }
    public DateOnly? Fecha { get; set; }
    public int? ColaboradorId { get; set; }

    [Range(0, 100000, ErrorMessage = "Los kilos de residuos deben estar entre 0 y 100000.")]
    public decimal KilosResiduos { get; set; }

    [Range(0, 100000, ErrorMessage = "Los litros de biol deben estar entre 0 y 100000.")]
    public decimal LitrosBiol { get; set; }

    [Range(0, 14, ErrorMessage = "El pH debe estar entre 0 y 14.")]
    public decimal Ph { get; set; }

    [Range(-10, 100, ErrorMessage = "La temperatura debe estar entre -10 y 100 °C.")]
    public decimal Temperatura { get; set; }

    public bool Asistio { get; set; } = true;

    [Range(0, 24, ErrorMessage = "Las horas registradas deben estar entre 0 y 24.")]
    public decimal? HorasRegistradas { get; set; }

    [MaxLength(500)]
    public string? Observaciones { get; set; }
}

public class UpdatePlanillaRequestDto
{
    [Range(0, 100000, ErrorMessage = "Los kilos de residuos deben estar entre 0 y 100000.")]
    public decimal KilosResiduos { get; set; }

    [Range(0, 100000, ErrorMessage = "Los litros de biol deben estar entre 0 y 100000.")]
    public decimal LitrosBiol { get; set; }

    [Range(0, 14, ErrorMessage = "El pH debe estar entre 0 y 14.")]
    public decimal Ph { get; set; }

    [Range(-10, 100, ErrorMessage = "La temperatura debe estar entre -10 y 100 °C.")]
    public decimal Temperatura { get; set; }

    public bool? Asistio { get; set; }

    [Range(0, 24, ErrorMessage = "Las horas registradas deben estar entre 0 y 24.")]
    public decimal? HorasRegistradas { get; set; }

    [MaxLength(500)]
    public string? Observaciones { get; set; }
}

public class PlanillaResponseDto
{
    public int Id { get; set; }
    public int TurnoId { get; set; }
    public DateOnly FechaTurno { get; set; }
    public string HorarioTurno { get; set; } = string.Empty;
    public int ColaboradorId { get; set; }
    public string ColaboradorNombre { get; set; } = string.Empty;
    public string ColaboradorDni { get; set; } = string.Empty;
    public decimal KilosResiduos { get; set; }
    public decimal LitrosBiol { get; set; }
    public decimal Ph { get; set; }
    public decimal Temperatura { get; set; }
    public bool Asistio { get; set; }
    public decimal HorasRegistradas { get; set; }
    public string? Observaciones { get; set; }
    public DateTime FechaCarga { get; set; }
}
