using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nutrigas.Api.Models;

[Table("turnos")]
public class Turno
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("fecha")]
    public DateOnly Fecha { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("horario")]
    public string Horario { get; set; } = string.Empty;

    [Column("cupo_minimo")]
    public int CupoMinimo { get; set; } = 2;

    [Column("cupo_maximo")]
    public int CupoMaximo { get; set; } = 3;

    /// <summary>
    /// Estados permitidos: "disponible", "completo", "cancelado_paro", "cancelado_feriado".
    /// </summary>
    [Required]
    [MaxLength(30)]
    [Column("estado")]
    public string Estado { get; set; } = "disponible";

    [MaxLength(500)]
    [Column("motivo_estado")]
    public string? MotivoEstado { get; set; }

    public ICollection<TurnoColaborador> TurnoColaboradores { get; set; } = new List<TurnoColaborador>();
    public ICollection<PlanillaBiodigestor> PlanillasBiodigestor { get; set; } = new List<PlanillaBiodigestor>();
    public ICollection<RegistroActividad> RegistrosActividad { get; set; } = new List<RegistroActividad>();
}
