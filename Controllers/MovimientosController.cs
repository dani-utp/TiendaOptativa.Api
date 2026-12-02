using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaOptativa.Api.Data;
using TiendaOptativa.Api.Dtos;
using TiendaOptativa.Api.Models;

namespace TiendaOptativa.Api.Controllers;

[ApiController]
[Route("movimientos")]
public class MovimientosController : ControllerBase
{
    private readonly TiendaContext _db;

    public MovimientosController(TiendaContext db) => _db = db;

    // GET /movimientos            -> historial completo
    // GET /movimientos?id_producto=5 -> historial de un producto
    [HttpGet]
    public async Task<IActionResult> ObtenerHistorial([FromQuery(Name = "id_producto")] int? idProducto)
    {
        var consulta = _db.HistorialInventario.AsNoTracking().AsQueryable();

        if (idProducto is not null)
            consulta = consulta.Where(h => h.IdProducto == idProducto);

        var movimientos = await consulta
            .OrderByDescending(h => h.FechaMovimiento)
            .Select(h => new
            {
                h.IdMovimiento,
                h.IdProducto,
                Producto = h.Producto != null ? h.Producto.Nombre : null,
                h.TipoMovimiento,
                h.Cantidad,
                h.FechaMovimiento,
                h.Motivo
            })
            .ToListAsync();

        return Ok(new { movimientos });
    }

    // POST /movimientos  (transaccional: si algo falla, no se guarda nada)
    [HttpPost]
    public async Task<IActionResult> RegistrarMovimiento([FromBody] MovimientoDto dto)
    {
        var tipo = dto.TipoMovimiento.Trim().ToUpperInvariant();
        if (tipo is not ("ENTRADA" or "SALIDA" or "AJUSTE"))
            return BadRequest(new { detail = "Tipo de movimiento inválido." });

        // Si algo falla antes del Commit, al salir del método se hace rollback automático.
        await using var tx = await _db.Database.BeginTransactionAsync();

        // 1. Bloquear y obtener el producto (equivale al SELECT ... FOR UPDATE de Python)
        var producto = (await _db.Productos
            .FromSqlInterpolated($"SELECT * FROM productos WHERE id_producto = {dto.IdProducto} FOR UPDATE")
            .ToListAsync())
            .FirstOrDefault();

        if (producto is null)
            return NotFound(new { detail = "Producto no encontrado." });

        var stockAnterior = producto.StockActual;

        // 2. Calcular el nuevo stock
        int nuevoStock;
        switch (tipo)
        {
            case "ENTRADA":
                if ((long)stockAnterior + dto.Cantidad > int.MaxValue)
                    return BadRequest(new { detail = "La cantidad hace que el stock sobrepase el máximo permitido." });
                nuevoStock = stockAnterior + dto.Cantidad;
                break;

            case "SALIDA":
                nuevoStock = stockAnterior - dto.Cantidad;
                if (nuevoStock < 0)
                    return BadRequest(new
                    {
                        detail = $"Stock insuficiente. Stock actual: {stockAnterior}, Intentando retirar: {dto.Cantidad}"
                    });
                break;

            default: // AJUSTE: la cantidad es el nuevo stock total
                nuevoStock = dto.Cantidad;
                break;
        }

        // 3. Actualizar el stock del producto
        producto.StockActual = nuevoStock;

        // 4. Registrar en el historial
        var movimiento = new HistorialInventario
        {
            IdProducto = producto.IdProducto,
            TipoMovimiento = tipo,
            Cantidad = dto.Cantidad,
            Motivo = dto.Motivo
        };
        _db.HistorialInventario.Add(movimiento);

        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        return StatusCode(StatusCodes.Status201Created, new
        {
            mensaje = $"Movimiento '{tipo}' registrado con éxito.",
            stockAnterior,
            stockActual = nuevoStock,
            detalle = new { movimiento.IdMovimiento, movimiento.FechaMovimiento }
        });
    }
}
