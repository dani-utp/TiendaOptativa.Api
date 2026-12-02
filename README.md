# API de Inventario – Tienda_Optativa (ASP.NET Core + Neon)

Mismos endpoints y formato de respuesta que el `main.py` (FastAPI), más los que faltaban
para tener CRUD completo (PUT / DELETE / GET por id).

## 1. Abrir el proyecto
Visual Studio 2026 → *Abrir un proyecto* → `TiendaOptativa.Api.csproj`.
Los paquetes NuGet (Npgsql EF Core y Swashbuckle) se restauran solos.

## 2. Cadena de conexión (User Secrets, NO en el código)
Clic derecho al proyecto → **Administrar secretos de usuario** y pega:

```json
{
  "ConnectionStrings": {
    "Neon": "Host=TU-HOST.neon.tech;Database=neondb;Username=TU_USUARIO;Password=TU_PASSWORD;SSL Mode=Require"
  }
}
```

Toma los datos del botón **Connect** de Neon. Si la cadena de Neon trae `channel_binding=require`
puedes omitirlo. `Database` es el nombre real de la base (en Neon suele ser `neondb`;
"Tienda_Optativa" es el nombre del proyecto).

Por consola sería:
`dotnet user-secrets set "ConnectionStrings:Neon" "Host=...;Database=...;Username=...;Password=...;SSL Mode=Require"`

## 3. Ejecutar
F5 → abre Swagger en `http://localhost:8000/swagger` para probar los endpoints.

> No uses migraciones: las tablas ya existen en Neon. Los modelos de `Models/` ya las reflejan.

## Endpoints
| Método | Ruta | Descripción |
|---|---|---|
| GET | /productos | Inventario con categoría y proveedor |
| GET | /productos/alertas | Stock <= stock mínimo |
| GET | /productos/{id} | Detalle de un producto |
| POST | /productos | Crear producto |
| PUT | /productos/{id} | Actualizar producto (no toca el stock) |
| DELETE | /productos/{id} | Eliminar producto (y su historial) |
| GET / POST | /categorias | Listar / crear |
| GET / PUT / DELETE | /categorias/{id} | Detalle / actualizar / eliminar |
| GET / POST | /proveedores | Listar / crear |
| GET / PUT / DELETE | /proveedores/{id} | Detalle / actualizar / eliminar |
| GET | /movimientos?id_producto=5 | Historial (filtro opcional) |
| POST | /movimientos | ENTRADA / SALIDA / AJUSTE (transaccional) |

Errores: `{ "detail": "..." }` con 400 (datos inválidos), 404 (no existe) o 409 (duplicado).
