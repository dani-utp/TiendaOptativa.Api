using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TiendaOptativa.Api.Models;

[Table("historial_inventario")]
public class HistorialInventario
{
    [Key, Column("id_movimiento")]
    public int IdMovimiento { get; set; }

    [Column("id_producto")]
    public int? IdProducto { get; set; }

    [Column("tipo_movimiento")]
    public string? TipoMovimiento { get; set; }

    [Column("cantidad")]
    public int Cantidad { get; set; }

    [Column("fecha_movimiento", TypeName = "timestamp without time zone")]
    public DateTime? FechaMovimiento { get; set; }

    [Column("motivo")]
    public string? Motivo { get; set; }

    public Producto? Producto { get; set; }
}
