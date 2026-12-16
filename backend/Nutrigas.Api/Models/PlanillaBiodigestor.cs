using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nutrigas.Api.Models;

[Table("planillas_biodigestor")]
public class PlanillaBiodigestor
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("turno_id")]
    public int TurnoId { get; set; }

    [Column("colaborador_id")]
    public int ColaboradorId { get; set; }

    [Column("kilos_residuos", TypeName = "numeric(10,2)")]
    public decimal KilosResiduos { get; set; }

    [Column("litros_biol", TypeName = "numeric(10,2)")]
    public decimal LitrosBiol { get; set; }

    [Column("ph", TypeName = "numeric(4,2)")]
    public decimal Ph { get; set; }

    [Column("temperatura", TypeName = "numeric(5,2)")]
    public decimal Temperatura { get; set; }

    [MaxLength(500)]
    [Column("observaciones")]
    public string? Observaciones { get; set; }

    [Column("fecha_carga")]
    public DateTime FechaCarga { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(TurnoId))]
    public Turno Turno { get; set; } = null!;

    [ForeignKey(nameof(ColaboradorId))]
    public Colaborador Colaborador { get; set; } = null!;
}
