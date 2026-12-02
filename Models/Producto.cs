using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TiendaOptativa.Api.Models;

[Table("productos")]
public class Producto
{
    [Key, Column("id_producto")]
    public int IdProducto { get; set; }

    [Column("codigo_barras")]
    public string? CodigoBarras { get; set; }

    [Column("nombre")]
    public string Nombre { get; set; } = null!;

    [Column("descripcion")]
    public string? Descripcion { get; set; }

    [Column("id_categoria")]
    public int? IdCategoria { get; set; }

    [Column("id_proveedor")]
    public int? IdProveedor { get; set; }

    [Column("precio_compra", TypeName = "numeric(10,2)")]
    public decimal PrecioCompra { get; set; }

    [Column("precio_venta", TypeName = "numeric(10,2)")]
    public decimal PrecioVenta { get; set; }

    [Column("stock_actual")]
    public int StockActual { get; set; }

    [Column("stock_minimo")]
    public int StockMinimo { get; set; } = 5;

    [Column("fecha_creacion", TypeName = "timestamp without time zone")]
    public DateTime? FechaCreacion { get; set; }

    public Categoria? Categoria { get; set; }
    public Proveedor? Proveedor { get; set; }
    public List<HistorialInventario> Historial { get; set; } = new();
}
