using Microsoft.EntityFrameworkCore;
using MochilasVentasApp.Models;
namespace MochilasVentasApp.Data;
public static class DemoData {
    public static async Task SeedAsync(AppDbContext db) {
        if(await db.Clientes.AnyAsync() || await db.Productos.AnyAsync() || await db.Ventas.AnyAsync()) return;
        var clientes=new[]{new Cliente{Nombre="Cliente de ejemplo 01"},new Cliente{Nombre="Cliente de ejemplo 02"},new Cliente{Nombre="Cliente de ejemplo 03"}};
        var productos=new[]{new Producto{Nombre="Mochila Urbana",Categoria="Escolar",Precio=450,Stock=32},new Producto{Nombre="Mochila Expedition",Categoria="Viaje",Precio=890,Stock=18},new Producto{Nombre="Mochila Active",Categoria="Deportiva",Precio=620,Stock=12},new Producto{Nombre="Mochila Mini",Categoria="Escolar",Precio=280,Stock=4}};
        db.AddRange(clientes); db.AddRange(productos); await db.SaveChangesAsync();
        for(int i=0;i<7;i++) { var p=productos[i%3]; int n=i%2+1; p.Stock-=n; db.Ventas.Add(new VentaCabecera{ClienteId=clientes[i%3].Id,Fecha=DateTime.Today.AddDays(-i).AddHours(10),Pagada=i%3!=0,Descuento=i%2==0?10:0,Detalles=new(){new VentaDetalle{ProductoId=p.Id,Cantidad=n,PrecioUnitario=p.Precio}}}); }
        await db.SaveChangesAsync();
    }
}
