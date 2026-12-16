using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nutrigas.Api.Models;

[Table("registro_actividad")]
public class RegistroActividad
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("colaborador_id")]
    public int ColaboradorId { get; set; }

    [Column("turno_id")]
    public int TurnoId { get; set; }

    [Column("asistio")]
    public bool Asistio { get; set; }

    [Column("horas_registradas", TypeName = "numeric(5,2)")]
    public decimal HorasRegistradas { get; set; }

    [Column("fecha")]
    public DateOnly Fecha { get; set; }

    [ForeignKey(nameof(ColaboradorId))]
    public Colaborador Colaborador { get; set; } = null!;

    [ForeignKey(nameof(TurnoId))]
    public Turno Turno { get; set; } = null!;
}
