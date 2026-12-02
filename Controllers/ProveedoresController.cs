using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaOptativa.Api.Data;
using TiendaOptativa.Api.Dtos;
using TiendaOptativa.Api.Models;

namespace TiendaOptativa.Api.Controllers;

[ApiController]
[Route("proveedores")]
public class ProveedoresController : ControllerBase
{
    private readonly TiendaContext _db;

    public ProveedoresController(TiendaContext db) => _db = db;

    // GET /proveedores
    [HttpGet]
    public async Task<IActionResult> ObtenerProveedores()
    {
        var proveedores = await _db.Proveedores.AsNoTracking()
            .OrderBy(p => p.IdProveedor)
            .Select(p => new { p.IdProveedor, p.NombreEmpresa })
            .ToListAsync();

        return Ok(new { proveedores });
    }

    // GET /proveedores/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerProveedor(int id)
    {
        var proveedor = await _db.Proveedores.AsNoTracking()
            .Where(p => p.IdProveedor == id)
            .Select(p => new
            {
                p.IdProveedor, p.NombreEmpresa, p.ContactoNombre, p.Telefono, p.Email, p.Direccion
            })
            .FirstOrDefaultAsync();

        if (proveedor is null)
            return NotFound(new { detail = "Proveedor no encontrado." });

        return Ok(new { proveedor });
    }

    // POST /proveedores
    [HttpPost]
    public async Task<IActionResult> CrearProveedor([FromBody] ProveedorDto dto)
    {
        var nuevo = new Proveedor
        {
            NombreEmpresa = dto.NombreEmpresa.Trim(),
            ContactoNombre = dto.ContactoNombre,
            Telefono = dto.Telefono,
            Email = dto.Email,
            Direccion = dto.Direccion
        };

        _db.Proveedores.Add(nuevo);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(ObtenerProveedor), new { id = nuevo.IdProveedor }, new
        {
            mensaje = "Proveedor registrado con éxito",
            proveedor = new { nuevo.IdProveedor, nuevo.NombreEmpresa }
        });
    }

    // PUT /proveedores/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> ActualizarProveedor(int id, [FromBody] ProveedorDto dto)
    {
        var proveedor = await _db.Proveedores.FindAsync(id);
        if (proveedor is null)
            return NotFound(new { detail = "Proveedor no encontrado." });

        proveedor.NombreEmpresa = dto.NombreEmpresa.Trim();
        proveedor.ContactoNombre = dto.ContactoNombre;
        proveedor.Telefono = dto.Telefono;
        proveedor.Email = dto.Email;
        proveedor.Direccion = dto.Direccion;
        await _db.SaveChangesAsync();

        return Ok(new
        {
            mensaje = "Proveedor actualizado con éxito",
            proveedor = new { proveedor.IdProveedor, proveedor.NombreEmpresa }
        });
    }

    // DELETE /proveedores/5  (sus productos quedan sin proveedor)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> EliminarProveedor(int id)
    {
        var proveedor = await _db.Proveedores.FindAsync(id);
        if (proveedor is null)
            return NotFound(new { detail = "Proveedor no encontrado." });

        _db.Proveedores.Remove(proveedor);
        await _db.SaveChangesAsync();

        return Ok(new { mensaje = "Proveedor eliminado con éxito" });
    }
}
