using Microsoft.EntityFrameworkCore;
using MochilasVentasApp.Data;
using MochilasVentasApp.Models;
namespace MochilasVentasApp.Services;
public class VentasService(AppDbContext db) {
    public IQueryable<VentaCabecera> Query() => db.Ventas.AsNoTracking().Include(v=>v.Cliente).Include(v=>v.Detalles).ThenInclude(d=>d.Producto);
    public async Task GuardarAsync(int? id, VentaInput input) {
        if (input.Descuento < 0 || input.Descuento > 100 || input.Lineas.Count is < 1 or > 100 || input.Lineas.Any(l=>l.ProductoId<=0 || l.Cantidad<=0 || l.Cantidad>1000000)) throw new InvalidOperationException("Revisa las cantidades y el descuento.");
        if (input.Lineas.GroupBy(l=>l.ProductoId).Any(g=>g.Count()>1)) throw new InvalidOperationException("No repitas productos; modifica su cantidad.");
        await using var tx = await db.Database.BeginTransactionAsync();
        if (!await db.Clientes.AnyAsync(c=>c.Id==input.ClienteId)) throw new InvalidOperationException("El cliente no existe.");
        VentaCabecera venta = id.HasValue ? await db.Ventas.Include(v=>v.Detalles).ThenInclude(d=>d.Producto).SingleOrDefaultAsync(v=>v.Id==id.Value) ?? throw new InvalidOperationException("Venta no encontrada.") : new();
        var anteriores = venta.Detalles.ToDictionary(d=>d.ProductoId);
        var ids = anteriores.Keys.Concat(input.Lineas.Select(l=>l.ProductoId)).Distinct().ToList();
        var productos = await db.Productos.Where(p=>ids.Contains(p.Id)).ToDictionaryAsync(p=>p.Id);
        foreach(var l in input.Lineas) {
            if (!productos.TryGetValue(l.ProductoId,out var p)) throw new InvalidOperationException("Producto no encontrado.");
            int anterior = anteriores.GetValueOrDefault(l.ProductoId)?.Cantidad ?? 0;
            if (l.Cantidad > p.Stock + anterior) throw new InvalidOperationException($"Existencias insuficientes: {p.Nombre}. Disponibles para esta venta: {p.Stock + anterior}.");
        }
        foreach(var d in anteriores.Values) d.Producto.Stock += d.Cantidad;
        foreach(var d in anteriores.Values.Where(d=>!input.Lineas.Any(l=>l.ProductoId==d.ProductoId))) { venta.Detalles.Remove(d); db.Detalles.Remove(d); }
        foreach(var l in input.Lineas) {
            var p = productos[l.ProductoId]; p.Stock -= l.Cantidad;
            if (anteriores.TryGetValue(l.ProductoId,out var d)) d.Cantidad=l.Cantidad;
            else venta.Detalles.Add(new VentaDetalle { ProductoId=p.Id, Cantidad=l.Cantidad, PrecioUnitario=p.Precio });
        }
        venta.ClienteId=input.ClienteId; venta.Descuento=Money.Round(input.Descuento); venta.Pagada=input.Pagada;
        if (!id.HasValue) db.Ventas.Add(venta);
        await db.SaveChangesAsync(); await tx.CommitAsync();
    }
    public async Task EliminarAsync(int id) {
        await using var tx=await db.Database.BeginTransactionAsync();
        var v=await db.Ventas.Include(x=>x.Detalles).ThenInclude(d=>d.Producto).SingleOrDefaultAsync(x=>x.Id==id) ?? throw new InvalidOperationException("Venta no encontrada.");
        foreach(var d in v.Detalles) d.Producto.Stock+=d.Cantidad;
        db.Ventas.Remove(v); await db.SaveChangesAsync(); await tx.CommitAsync();
    }
    public async Task CambiarPagoAsync(int id,bool pagada) {
        var v=await db.Ventas.FindAsync(id) ?? throw new InvalidOperationException("Venta no encontrada."); v.Pagada=pagada; await db.SaveChangesAsync();
    }
}
