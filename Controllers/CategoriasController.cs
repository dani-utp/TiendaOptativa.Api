using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaOptativa.Api.Data;
using TiendaOptativa.Api.Dtos;
using TiendaOptativa.Api.Models;

namespace TiendaOptativa.Api.Controllers;

[ApiController]
[Route("categorias")]
public class CategoriasController : ControllerBase
{
    private readonly TiendaContext _db;

    public CategoriasController(TiendaContext db) => _db = db;

    // GET /categorias
    [HttpGet]
    public async Task<IActionResult> ObtenerCategorias()
    {
        var categorias = await _db.Categorias.AsNoTracking()
            .OrderBy(c => c.IdCategoria)
            .Select(c => new { c.IdCategoria, c.Nombre, c.Descripcion })
            .ToListAsync();

        return Ok(new { categorias });
    }

    // GET /categorias/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerCategoria(int id)
    {
        var categoria = await _db.Categorias.AsNoTracking()
            .Where(c => c.IdCategoria == id)
            .Select(c => new { c.IdCategoria, c.Nombre, c.Descripcion })
            .FirstOrDefaultAsync();

        if (categoria is null)
            return NotFound(new { detail = "Categoría no encontrada." });

        return Ok(new { categoria });
    }

    // POST /categorias
    [HttpPost]
    public async Task<IActionResult> CrearCategoria([FromBody] CategoriaDto dto)
    {
        var nombre = dto.Nombre.Trim();

        if (await _db.Categorias.AnyAsync(c => c.Nombre == nombre))
            return Conflict(new { detail = "Ya existe una categoría con ese nombre." });

        var nueva = new Categoria { Nombre = nombre, Descripcion = dto.Descripcion };
        _db.Categorias.Add(nueva);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(ObtenerCategoria), new { id = nueva.IdCategoria }, new
        {
            mensaje = "Categoría creada con éxito",
            categoria = new { nueva.IdCategoria, nueva.Nombre }
        });
    }

    // PUT /categorias/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> ActualizarCategoria(int id, [FromBody] CategoriaDto dto)
    {
        var categoria = await _db.Categorias.FindAsync(id);
        if (categoria is null)
            return NotFound(new { detail = "Categoría no encontrada." });

        var nombre = dto.Nombre.Trim();
        if (await _db.Categorias.AnyAsync(c => c.Nombre == nombre && c.IdCategoria != id))
            return Conflict(new { detail = "Ya existe otra categoría con ese nombre." });

        categoria.Nombre = nombre;
        categoria.Descripcion = dto.Descripcion;
        await _db.SaveChangesAsync();

        return Ok(new
        {
            mensaje = "Categoría actualizada con éxito",
            categoria = new { categoria.IdCategoria, categoria.Nombre }
        });
    }

    // DELETE /categorias/5  (los productos de esa categoría quedan sin categoría)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> EliminarCategoria(int id)
    {
        var categoria = await _db.Categorias.FindAsync(id);
        if (categoria is null)
            return NotFound(new { detail = "Categoría no encontrada." });

        _db.Categorias.Remove(categoria);
        await _db.SaveChangesAsync();

        return Ok(new { mensaje = "Categoría eliminada con éxito" });
    }
}
