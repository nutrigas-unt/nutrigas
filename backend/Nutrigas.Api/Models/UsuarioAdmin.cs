using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nutrigas.Api.Models;

[Table("usuarios_admin")]
public class UsuarioAdmin
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    [Column("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    [Column("email")]
    public string Email { get; set; } = string.Empty;

    [Required]
    [Column("password_hash")]
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>
    /// Roles permitidos: "admin-informatico" o "admin-general".
    /// </summary>
    [Required]
    [MaxLength(30)]
    [Column("rol")]
    public string Rol { get; set; } = "admin-general";

    [Column("activo")]
    public bool Activo { get; set; } = true;

    [Column("fecha_creacion")]
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    public ICollection<DiaBloqueado> DiasBloqueados { get; set; } = new List<DiaBloqueado>();
    public ICollection<ImagenCarrusel> ImagenesCarrusel { get; set; } = new List<ImagenCarrusel>();
    public ICollection<EstadisticaPublica> EstadisticasPublicas { get; set; } = new List<EstadisticaPublica>();
}
