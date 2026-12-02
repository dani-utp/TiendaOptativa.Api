using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaOptativa.Api.Data;
using TiendaOptativa.Api.Dtos;
using TiendaOptativa.Api.Models;

namespace TiendaOptativa.Api.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly TiendaContext _db;

    public AuthController(TiendaContext db) => _db = db;

    // POST /auth/login   { "login": "usuario o correo", "password": "..." }
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var login = dto.Login.Trim().ToLowerInvariant();

        var usuario = await _db.Usuarios.FirstOrDefaultAsync(u =>
            u.Correo.ToLower() == login || u.NombreUsuario.ToLower() == login);

        if (usuario is null || !PasswordCorrecta(usuario, dto.Password))
            return Unauthorized(new { detail = "Usuario o contraseña incorrectos." });

        // Guarda el hash nuevo si hubo que actualizarlo (ver PasswordCorrecta)
        await _db.SaveChangesAsync();

        return Ok(new
        {
            mensaje = "Inicio de sesión correcto",
            usuario = new { usuario.Id, Usuario = usuario.NombreUsuario, usuario.Correo, usuario.Rol }
        });
    }

    private static bool PasswordCorrecta(Usuario usuario, string password)
    {
        // Contraseña con hash BCrypt (las que crea POST /usuarios)
        if (usuario.Password.StartsWith("$2"))
            return BCrypt.Net.BCrypt.Verify(password, usuario.Password);

        // Usuario antiguo con la contraseña en texto plano: se compara y,
        // si coincide, se guarda convertida a hash para no dejarla expuesta.
        var coincide = CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(usuario.Password),
            Encoding.UTF8.GetBytes(password));

        if (coincide)
            usuario.Password = BCrypt.Net.BCrypt.HashPassword(password);

        return coincide;
    }
}
