using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaOptativa.Api.Data;
using TiendaOptativa.Api.Dtos;
using TiendaOptativa.Api.Models;

namespace TiendaOptativa.Api.Controllers;

[ApiController]
[Route("productos")]
public class ProductosController : ControllerBase
{
    private readonly TiendaContext _db;

    public ProductosController(TiendaContext db) => _db = db;

    // GET /productos  -> inventario con categoría y proveedor (LEFT JOIN)
    [HttpGet]
    public async Task<IActionResult> ObtenerInventario()
    {
        var productos = await _db.Productos.AsNoTracking()
            .OrderByDescending(p => p.IdProducto)
            .Select(p => new
            {
                p.IdProducto,
                p.CodigoBarras,
                Producto = p.Nombre,
                Categoria = p.Categoria != null ? p.Categoria.Nombre : null,
                Proveedor = p.Proveedor != null ? p.Proveedor.NombreEmpresa : null,
                p.StockActual,
                p.StockMinimo,
                p.PrecioVenta
            })
            .ToListAsync();

        return Ok(new { productos });
    }

    // GET /productos/alertas  -> productos con stock_actual <= stock_minimo
    [HttpGet("alertas")]
    public async Task<IActionResult> ObtenerAlertasStock()
    {
        var alertasStock = await _db.Productos.AsNoTracking()
            .Where(p => p.StockActual <= p.StockMinimo)
            .OrderBy(p => p.StockActual)
            .Select(p => new { p.IdProducto, p.CodigoBarras, p.Nombre, p.StockActual, p.StockMinimo })
            .ToListAsync();

        return Ok(new { alertasStock });
    }

    // GET /productos/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerProducto(int id)
    {
        var producto = await _db.Productos.AsNoTracking()
            .Where(p => p.IdProducto == id)
            .Select(p => new
            {
                p.IdProducto,
                p.CodigoBarras,
                p.Nombre,
                p.Descripcion,
                p.IdCategoria,
                Categoria = p.Categoria != null ? p.Categoria.Nombre : null,
                p.IdProveedor,
                Proveedor = p.Proveedor != null ? p.Proveedor.NombreEmpresa : null,
                p.PrecioCompra,
                p.PrecioVenta,
                p.StockActual,
                p.StockMinimo,
                p.FechaCreacion
            })
            .FirstOrDefaultAsync();

        if (producto is null)
            return NotFound(new { detail = "Producto no encontrado." });

        return Ok(new { producto });
    }

    // POST /productos
    [HttpPost]
    public async Task<IActionResult> CrearProducto([FromBody] ProductoCreateDto dto)
    {
        var codigo = dto.CodigoBarras.Trim();

        var errorReferencia = await ValidarReferenciasAsync(dto.IdCategoria, dto.IdProveedor);
        if (errorReferencia is not null)
            return BadRequest(new { detail = errorReferencia });

        if (await _db.Productos.AnyAsync(p => p.CodigoBarras == codigo))
            return Conflict(new { detail = "Ya existe un producto con ese código de barras." });

        var nuevo = new Producto
        {
            CodigoBarras = codigo,
            Nombre = dto.Nombre.Trim(),
            Descripcion = dto.Descripcion,
            IdCategoria = dto.IdCategoria,
            IdProveedor = dto.IdProveedor,
            PrecioCompra = dto.PrecioCompra,
            PrecioVenta = dto.PrecioVenta,
            StockActual = dto.StockActual,
            StockMinimo = dto.StockMinimo
        };

        _db.Productos.Add(nuevo);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(ObtenerProducto), new { id = nuevo.IdProducto }, new
        {
            mensaje = "Producto creado con éxito",
            producto = new { nuevo.IdProducto, nuevo.Nombre, nuevo.StockActual }
        });
    }

    // PUT /productos/5  (no modifica el stock; para eso está POST /movimientos)
    [HttpPut("{id:int}")]
    public async Task<IActionResult> ActualizarProducto(int id, [FromBody] ProductoUpdateDto dto)
    {
        var producto = await _db.Productos.FindAsync(id);
        if (producto is null)
            return NotFound(new { detail = "Producto no encontrado." });

        var codigo = dto.CodigoBarras.Trim();

        var errorReferencia = await ValidarReferenciasAsync(dto.IdCategoria, dto.IdProveedor);
        if (errorReferencia is not null)
            return BadRequest(new { detail = errorReferencia });

        if (await _db.Productos.AnyAsync(p => p.CodigoBarras == codigo && p.IdProducto != id))
            return Conflict(new { detail = "Ya existe otro producto con ese código de barras." });

        producto.CodigoBarras = codigo;
        producto.Nombre = dto.Nombre.Trim();
        producto.Descripcion = dto.Descripcion;
        producto.IdCategoria = dto.IdCategoria;
        producto.IdProveedor = dto.IdProveedor;
        producto.PrecioCompra = dto.PrecioCompra;
        producto.PrecioVenta = dto.PrecioVenta;
        producto.StockMinimo = dto.StockMinimo;

        await _db.SaveChangesAsync();

        return Ok(new
        {
            mensaje = "Producto actualizado con éxito",
            producto = new { producto.IdProducto, producto.Nombre, producto.StockActual }
        });
    }

    // DELETE /productos/5  (¡borra también su historial: ON DELETE CASCADE!)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> EliminarProducto(int id)
    {
        var producto = await _db.Productos.FindAsync(id);
        if (producto is null)
            return NotFound(new { detail = "Producto no encontrado." });

        _db.Productos.Remove(producto);
        await _db.SaveChangesAsync();

        return Ok(new { mensaje = "Producto eliminado con éxito" });
    }

    private async Task<string?> ValidarReferenciasAsync(int? idCategoria, int? idProveedor)
    {
        if (idCategoria is not null && !await _db.Categorias.AnyAsync(c => c.IdCategoria == idCategoria))
            return "La categoría indicada no existe.";

        if (idProveedor is not null && !await _db.Proveedores.AnyAsync(p => p.IdProveedor == idProveedor))
            return "El proveedor indicado no existe.";

        return null;
    }
}
