using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TiendaOptativa.Api.Models;

[Table("categorias")]
public class Categoria
{
    [Key, Column("id_categoria")]
    public int IdCategoria { get; set; }

    [Column("nombre")]
    public string Nombre { get; set; } = null!;

    [Column("descripcion")]
    public string? Descripcion { get; set; }

    public List<Producto> Productos { get; set; } = new();
}
