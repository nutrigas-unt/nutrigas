using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nutrigas.Api.Models;

[Table("colaboradores")]
public class Colaborador
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(20)]
    [Column("dni")]
    public string Dni { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    [Column("nombre_completo")]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    [Column("carrera")]
    public string Carrera { get; set; } = string.Empty;

    /// <summary>
    /// Estados permitidos: "pendiente", "habilitado", "baja".
    /// Solo colaboradores en estado "habilitado" pueden iniciar sesión con su DNI.
    /// </summary>
    [Required]
    [MaxLength(20)]
    [Column("estado")]
    public string Estado { get; set; } = "pendiente";

    [Column("fecha_inscripcion")]
    public DateTime FechaInscripcion { get; set; } = DateTime.UtcNow;

    public ICollection<TurnoColaborador> TurnoColaboradores { get; set; } = new List<TurnoColaborador>();
    public ICollection<PlanillaBiodigestor> PlanillasBiodigestor { get; set; } = new List<PlanillaBiodigestor>();
    public ICollection<RegistroActividad> RegistrosActividad { get; set; } = new List<RegistroActividad>();
}
