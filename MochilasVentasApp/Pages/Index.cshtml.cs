using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MochilasVentasApp.Data;
using MochilasVentasApp.Models;
using MochilasVentasApp.Services;
namespace MochilasVentasApp.Pages;
public class IndexModel(AppDbContext db,VentasService service):PageModel {
 public List<VentaCabecera> Ventas {get;set;}=new(); public List<Producto> Productos {get;set;}=new(); public List<Cliente> Clientes {get;set;}=new();
 public decimal Ingresos=>Ventas.Where(v=>v.Pagada&&v.Fecha>=DateTime.Today.AddDays(1-DateTime.Today.Day)&&v.Fecha<DateTime.Today.AddDays(1-DateTime.Today.Day).AddMonths(1)).Sum(v=>v.Total);
 public decimal Pendiente=>Ventas.Where(v=>!v.Pagada).Sum(v=>v.Total);
 public int Mes=>Ventas.Count(v=>v.Fecha>=DateTime.Today.AddDays(1-DateTime.Today.Day)&&v.Fecha<DateTime.Today.AddDays(1-DateTime.Today.Day).AddMonths(1));
 public int Unidades=>Productos.Sum(p=>p.Stock); public int Pagadas=>Ventas.Count(v=>v.Pagada); public int Porcentaje=>Ventas.Count==0?0:(int)Math.Round(100.0*Pagadas/Ventas.Count);
 public List<(DateTime Dia,decimal Total)> Semana=>Enumerable.Range(0,7).Select(i=>DateTime.Today.AddDays(i-6)).Select(d=>(d,Ventas.Where(v=>v.Fecha.Date==d).Sum(v=>v.Total))).ToList();
 public async Task OnGetAsync(){Ventas=await service.Query().OrderByDescending(v=>v.Fecha).ToListAsync(); Productos=await db.Productos.AsNoTracking().OrderBy(p=>p.Stock).ToListAsync(); Clientes=await db.Clientes.AsNoTracking().ToListAsync();}
}
