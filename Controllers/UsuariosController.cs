using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaOptativa.Api.Data;
using TiendaOptativa.Api.Dtos;
using TiendaOptativa.Api.Models;

namespace TiendaOptativa.Api.Controllers;

[ApiController]
[Route("usuarios")]
public class UsuariosController : ControllerBase
{
    private readonly TiendaContext _db;

    public UsuariosController(TiendaContext db) => _db = db;

    // GET /usuarios
    [HttpGet]
    public async Task<IActionResult> ObtenerUsuarios()
    {
        var usuarios = await _db.Usuarios.AsNoTracking()
            .OrderBy(u => u.Id)
            .Select(u => new { u.Id, Usuario = u.NombreUsuario, u.Correo, u.Rol })
            .ToListAsync();

        return Ok(new { usuarios });
    }

    // GET /usuarios/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerUsuario(int id)
    {
        var usuario = await _db.Usuarios.AsNoTracking()
            .Where(u => u.Id == id)
            .Select(u => new { u.Id, Usuario = u.NombreUsuario, u.Correo, u.Rol })
            .FirstOrDefaultAsync();

        if (usuario is null)
            return NotFound(new { detail = "Usuario no encontrado." });

        return Ok(new { usuario });
    }

    // POST /usuarios
    [HttpPost]
    public async Task<IActionResult> CrearUsuario([FromBody] UsuarioCreateDto dto)
    {
        var correo = dto.Correo.Trim().ToLowerInvariant();

        if (await _db.Usuarios.AnyAsync(u => u.Correo.ToLower() == correo))
            return Conflict(new { detail = "Ya existe un usuario con ese correo." });

        var nuevo = new Usuario
        {
            NombreUsuario = dto.Usuario.Trim(),
            Correo = correo,
            Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Rol = NormalizarRol(dto.Rol)
        };

        _db.Usuarios.Add(nuevo);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(ObtenerUsuario), new { id = nuevo.Id }, new
        {
            mensaje = "Usuario creado con éxito",
            usuario = new { nuevo.Id, Usuario = nuevo.NombreUsuario, nuevo.Correo, nuevo.Rol }
        });
    }

    // PUT /usuarios/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> ActualizarUsuario(int id, [FromBody] UsuarioUpdateDto dto)
    {
        var usuario = await _db.Usuarios.FindAsync(id);
        if (usuario is null)
            return NotFound(new { detail = "Usuario no encontrado." });

        var correo = dto.Correo.Trim().ToLowerInvariant();

        if (await _db.Usuarios.AnyAsync(u => u.Correo.ToLower() == correo && u.Id != id))
            return Conflict(new { detail = "Ya existe otro usuario con ese correo." });

        usuario.NombreUsuario = dto.Usuario.Trim();
        usuario.Correo = correo;
        usuario.Rol = NormalizarRol(dto.Rol);

        if (!string.IsNullOrEmpty(dto.Password))
            usuario.Password = BCrypt.Net.BCrypt.HashPassword(dto.Password);

        await _db.SaveChangesAsync();

        return Ok(new
        {
            mensaje = "Usuario actualizado con éxito",
            usuario = new { usuario.Id, Usuario = usuario.NombreUsuario, usuario.Correo, usuario.Rol }
        });
    }

    // DELETE /usuarios/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> EliminarUsuario(int id)
    {
        var usuario = await _db.Usuarios.FindAsync(id);
        if (usuario is null)
            return NotFound(new { detail = "Usuario no encontrado." });

        _db.Usuarios.Remove(usuario);
        await _db.SaveChangesAsync();

        return Ok(new { mensaje = "Usuario eliminado con éxito" });
    }

    private static string? NormalizarRol(string? rol) =>
        string.IsNullOrWhiteSpace(rol) ? null : rol.Trim().ToLowerInvariant();
}
