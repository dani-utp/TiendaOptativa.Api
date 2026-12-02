using Microsoft.EntityFrameworkCore;
using TiendaOptativa.Api.Models;

namespace TiendaOptativa.Api.Data;

public class TiendaContext : DbContext
{
    public TiendaContext(DbContextOptions<TiendaContext> options) : base(options) { }

    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Proveedor> Proveedores => Set<Proveedor>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<HistorialInventario> HistorialInventario => Set<HistorialInventario>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Producto>(e =>
        {
            // La BD pone la fecha sola (DEFAULT CURRENT_TIMESTAMP)
            e.Property(p => p.FechaCreacion).HasDefaultValueSql("CURRENT_TIMESTAMP");

            // ON DELETE SET NULL en ambas llaves foráneas
            e.HasOne(p => p.Categoria).WithMany(c => c.Productos)
                .HasForeignKey(p => p.IdCategoria)
                .OnDelete(DeleteBehavior.SetNull);

            e.HasOne(p => p.Proveedor).WithMany(v => v.Productos)
                .HasForeignKey(p => p.IdProveedor)
                .OnDelete(DeleteBehavior.SetNull);
        });

        mb.Entity<HistorialInventario>(e =>
        {
            e.Property(h => h.FechaMovimiento).HasDefaultValueSql("CURRENT_TIMESTAMP");

            // ON DELETE CASCADE: al borrar un producto se borra su historial
            e.HasOne(h => h.Producto).WithMany(p => p.Historial)
                .HasForeignKey(h => h.IdProducto)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
