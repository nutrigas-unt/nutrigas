using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nutrigas.Api.Models;

[Table("imagenes_carrusel")]
public class ImagenCarrusel
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    [Column("titulo")]
    public string Titulo { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    [Column("url_imagen")]
    public string UrlImagen { get; set; } = string.Empty;

    [Column("orden")]
    public int Orden { get; set; }

    [Column("activo")]
    public bool Activo { get; set; } = true;

    [Column("usuario_admin_id")]
    public int UsuarioAdminId { get; set; }

    [ForeignKey(nameof(UsuarioAdminId))]
    public UsuarioAdmin UsuarioAdmin { get; set; } = null!;
}
