using System.ComponentModel.DataAnnotations;

namespace TiendaOptativa.Api.Dtos;

// El JSON usa snake_case (nombre_empresa, precio_venta...) por la configuración de Program.cs.

public class CategoriaDto
{
    [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre de la categoría no puede pasar de 100 caracteres.")]
    public string Nombre { get; set; } = "";

    public string? Descripcion { get; set; }
}

public class ProveedorDto
{
    [Required(ErrorMessage = "El nombre de la empresa es obligatorio.")]
    [StringLength(150, ErrorMessage = "El nombre de la empresa no puede pasar de 150 caracteres.")]
    public string NombreEmpresa { get; set; } = "";

    [StringLength(100, ErrorMessage = "El nombre de contacto no puede pasar de 100 caracteres.")]
    public string? ContactoNombre { get; set; }

    [StringLength(20, ErrorMessage = "El teléfono no puede pasar de 20 caracteres.")]
    [RegularExpression(@"^[0-9+\-\s()]*$", ErrorMessage = "El teléfono solo puede tener números, espacios, +, - y paréntesis.")]
    public string? Telefono { get; set; }

    [StringLength(100, ErrorMessage = "El email no puede pasar de 100 caracteres.")]
    [EmailAddress(ErrorMessage = "El email no tiene un formato válido.")]
    public string? Email { get; set; }

    public string? Direccion { get; set; }
}

/// <summary>Cuerpo del POST /productos (igual que ProductoCreate del main.py).</summary>
public class ProductoCreateDto
{
    [Required(ErrorMessage = "El código de barras es obligatorio.")]
    [StringLength(50, ErrorMessage = "El código de barras no puede pasar de 50 caracteres.")]
    public string CodigoBarras { get; set; } = "";

    [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
    [StringLength(150, ErrorMessage = "El nombre del producto no puede pasar de 150 caracteres.")]
    public string Nombre { get; set; } = "";

    public string? Descripcion { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "id_categoria no es válido.")]
    public int? IdCategoria { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "id_proveedor no es válido.")]
    public int? IdProveedor { get; set; }

    [Range(0.0, 99999999.99, ErrorMessage = "El precio de compra debe estar entre 0 y 99,999,999.99.")]
    public decimal PrecioCompra { get; set; }

    [Range(0.0, 99999999.99, ErrorMessage = "El precio de venta debe estar entre 0 y 99,999,999.99.")]
    public decimal PrecioVenta { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El stock actual no puede ser negativo.")]
    public int StockActual { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El stock mínimo no puede ser negativo.")]
    public int StockMinimo { get; set; } = 5;
}

/// <summary>
/// Cuerpo del PUT /productos/{id}. No incluye stock_actual: el stock solo cambia
/// con movimientos (ENTRADA / SALIDA / AJUSTE) para que quede registro en el historial.
/// </summary>
public class ProductoUpdateDto
{
    [Required(ErrorMessage = "El código de barras es obligatorio.")]
    [StringLength(50, ErrorMessage = "El código de barras no puede pasar de 50 caracteres.")]
    public string CodigoBarras { get; set; } = "";

    [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
    [StringLength(150, ErrorMessage = "El nombre del producto no puede pasar de 150 caracteres.")]
    public string Nombre { get; set; } = "";

    public string? Descripcion { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "id_categoria no es válido.")]
    public int? IdCategoria { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "id_proveedor no es válido.")]
    public int? IdProveedor { get; set; }

    [Range(0.0, 99999999.99, ErrorMessage = "El precio de compra debe estar entre 0 y 99,999,999.99.")]
    public decimal PrecioCompra { get; set; }

    [Range(0.0, 99999999.99, ErrorMessage = "El precio de venta debe estar entre 0 y 99,999,999.99.")]
    public decimal PrecioVenta { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El stock mínimo no puede ser negativo.")]
    public int StockMinimo { get; set; } = 5;
}

public class MovimientoDto
{
    [Range(1, int.MaxValue, ErrorMessage = "id_producto no es válido.")]
    public int IdProducto { get; set; }

    [Required(ErrorMessage = "El tipo de movimiento es obligatorio.")]
    public string TipoMovimiento { get; set; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a cero.")]
    public int Cantidad { get; set; }

    [Required(ErrorMessage = "El motivo es obligatorio.")]
    [StringLength(500, ErrorMessage = "El motivo no puede pasar de 500 caracteres.")]
    public string Motivo { get; set; } = "";
}
