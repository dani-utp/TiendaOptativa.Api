using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TiendaOptativa.Api.Models;

[Table("Usuarios")]
public class Usuario
{
    [Key, Column("id")]
    public int Id { get; set; }

    // La columna se llama "Usuario", pero una propiedad no puede llamarse igual que su clase
    [Column("Usuario")]
    public string NombreUsuario { get; set; } = null!;

    [Column("correo")]
    public string Correo { get; set; } = null!;

    [Column("password")]
    public string Password { get; set; } = null!;

    [Column("rol")]
    public string? Rol { get; set; }
}