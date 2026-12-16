using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nutrigas.Api.Models;

[Table("estadisticas_publicas")]
public class EstadisticaPublica
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Frecuencia: "semanal" o "mensual".
    /// </summary>
    [Required]
    [MaxLength(20)]
    [Column("periodo")]
    public string Periodo { get; set; } = "semanal";

    [Required]
    [MaxLength(150)]
    [Column("indicador")]
    public string Indicador { get; set; } = string.Empty;

    [Column("valor", TypeName = "numeric(12,2)")]
    public decimal Valor { get; set; }

    [Required]
    [MaxLength(30)]
    [Column("unidad")]
    public string Unidad { get; set; } = string.Empty;

    [Column("fecha_referencia")]
    public DateOnly FechaReferencia { get; set; }

    [Column("usuario_admin_id")]
    public int UsuarioAdminId { get; set; }

    [ForeignKey(nameof(UsuarioAdminId))]
    public UsuarioAdmin UsuarioAdmin { get; set; } = null!;
}
