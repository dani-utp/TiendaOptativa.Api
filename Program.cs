using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaOptativa.Api.Data;
using TiendaOptativa.Api.Filters;

var builder = WebApplication.CreateBuilder(args);

// --- BASE DE DATOS (Neon / PostgreSQL) ---
// La cadena se guarda en User Secrets, NO en el código (ver README).
var connectionString = builder.Configuration.GetConnectionString("Neon");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException(
        "Falta la cadena de conexión 'ConnectionStrings:Neon'. Configúrala con User Secrets (ver README).");

builder.Services.AddDbContext<TiendaContext>(o => o.UseNpgsql(connectionString));

// --- CONTROLADORES ---
// JSON en snake_case (id_producto, stock_actual...) igual que el main.py de Python.
builder.Services
    .AddControllers(o => o.Filters.Add<ApiExceptionFilter>())
    .AddJsonOptions(o => o.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower);

// Errores de validación en el mismo formato de FastAPI: { "detail": "..." }
builder.Services.Configure<ApiBehaviorOptions>(o =>
{
    o.InvalidModelStateResponseFactory = ctx =>
    {
        var errores = ctx.ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .Where(m => !string.IsNullOrWhiteSpace(m))
            .Distinct();

        return new BadRequestObjectResult(new { detail = string.Join(" | ", errores) });
    };
});

// --- PERMISOS CORS ---
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

// --- SWAGGER (equivalente a /docs de FastAPI) ---
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseCors();
app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
app.MapControllers();

app.Run();
