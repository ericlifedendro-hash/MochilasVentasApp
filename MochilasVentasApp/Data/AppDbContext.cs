using Microsoft.EntityFrameworkCore;
using MochilasVentasApp.Models;
namespace MochilasVentasApp.Data;
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options) {
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<VentaCabecera> Ventas => Set<VentaCabecera>();
    public DbSet<VentaDetalle> Detalles => Set<VentaDetalle>();
    protected override void OnModelCreating(ModelBuilder b) {
        b.Entity<VentaCabecera>().HasOne(v=>v.Cliente).WithMany().HasForeignKey(v=>v.ClienteId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<VentaDetalle>().HasOne(d=>d.Producto).WithMany().HasForeignKey(d=>d.ProductoId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<VentaDetalle>().HasOne(d=>d.Venta).WithMany(v=>v.Detalles).HasForeignKey(d=>d.VentaCabeceraId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<VentaCabecera>().HasIndex(v=>v.Fecha);
        b.Entity<VentaDetalle>().HasIndex(d=>new {d.VentaCabeceraId,d.ProductoId}).IsUnique();
    }
}
