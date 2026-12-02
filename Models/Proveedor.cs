using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TiendaOptativa.Api.Models;

[Table("proveedores")]
public class Proveedor
{
    [Key, Column("id_proveedor")]
    public int IdProveedor { get; set; }

    [Column("nombre_empresa")]
    public string NombreEmpresa { get; set; } = null!;

    [Column("contacto_nombre")]
    public string? ContactoNombre { get; set; }

    [Column("telefono")]
    public string? Telefono { get; set; }

    [Column("email")]
    public string? Email { get; set; }

    [Column("direccion")]
    public string? Direccion { get; set; }

    public List<Producto> Productos { get; set; } = new();
}
