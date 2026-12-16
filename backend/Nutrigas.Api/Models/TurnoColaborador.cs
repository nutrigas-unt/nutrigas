using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nutrigas.Api.Models;

[Table("turno_colaboradores")]
public class TurnoColaborador
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("turno_id")]
    public int TurnoId { get; set; }

    [Column("colaborador_id")]
    public int ColaboradorId { get; set; }

    [Column("fecha_reserva")]
    public DateTime FechaReserva { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Estados permitidos: "activo", "baja", "cancelado_paro".
    /// </summary>
    [Required]
    [MaxLength(30)]
    [Column("estado")]
    public string Estado { get; set; } = "activo";

    [ForeignKey(nameof(TurnoId))]
    public Turno Turno { get; set; } = null!;

    [ForeignKey(nameof(ColaboradorId))]
    public Colaborador Colaborador { get; set; } = null!;
}
