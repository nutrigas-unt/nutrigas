using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nutrigas.Api.Models;

[Table("dias_bloqueados")]
public class DiaBloqueado
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("fecha")]
    public DateOnly Fecha { get; set; }

    /// <summary>
    /// Tipos permitidos: "feriado", "paro", "cierre_especial".
    /// </summary>
    [Required]
    [MaxLength(30)]
    [Column("tipo")]
    public string Tipo { get; set; } = "feriado";

    [Required]
    [MaxLength(500)]
    [Column("motivo")]
    public string Motivo { get; set; } = string.Empty;

    [Column("usuario_admin_id")]
    public int UsuarioAdminId { get; set; }

    [ForeignKey(nameof(UsuarioAdminId))]
    public UsuarioAdmin UsuarioAdmin { get; set; } = null!;
}
