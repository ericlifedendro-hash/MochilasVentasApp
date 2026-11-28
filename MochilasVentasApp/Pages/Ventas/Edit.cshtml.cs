using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MochilasVentasApp.Data;
using MochilasVentasApp.Models;
using MochilasVentasApp.Services;
namespace MochilasVentasApp.Pages.Ventas;
public class EditModel(AppDbContext db,VentasService service):PageModel {
 [BindProperty] public int? Id {get;set;}
 [BindProperty] public VentaInput Input {get;set;}=new();
 public List<Cliente> Clientes {get;set;}=new();public List<Producto> Productos {get;set;}=new();
 public Dictionary<int,VentaDetalle> Originales {get;set;}=new();
 private async Task LoadAsync(){Clientes=await db.Clientes.AsNoTracking().OrderBy(c=>c.Nombre).ToListAsync();Productos=await db.Productos.AsNoTracking().OrderBy(p=>p.Nombre).ToListAsync();if(Id.HasValue){var v=await service.Query().SingleOrDefaultAsync(v=>v.Id==Id.Value);if(v!=null)Originales=v.Detalles.ToDictionary(d=>d.ProductoId);}}
 public async Task<IActionResult> OnGetAsync(int? id){Id=id;await LoadAsync();if(id.HasValue){var v=await service.Query().SingleOrDefaultAsync(v=>v.Id==id.Value);if(v==null)return NotFound();Input=new(){ClienteId=v.ClienteId,Descuento=v.Descuento,Pagada=v.Pagada,Lineas=v.Detalles.Select(d=>new LineaInput{ProductoId=d.ProductoId,Cantidad=d.Cantidad}).ToList()};}else Input.Lineas.Add(new());return Page();}
 public async Task<IActionResult> OnPostAsync(){if(Input.Lineas.Count==0)ModelState.AddModelError("","Agrega al menos un producto.");if(ModelState.IsValid){try{await service.GuardarAsync(Id,Input);TempData["Ok"]="Venta guardada correctamente.";return RedirectToPage("Index");}catch(InvalidOperationException ex){ModelState.AddModelError("",ex.Message);}catch(DbUpdateException){ModelState.AddModelError("","No se pudo guardar la venta. Revisa los datos e intenta nuevamente.");}}await LoadAsync();if(Input.Lineas.Count==0)Input.Lineas.Add(new());return Page();}
 // Alta rápida: el formulario de venta permanece en el navegador.
 public async Task<IActionResult> OnPostAgregarClienteAsync(string? nombre)
 {
     nombre = nombre?.Trim();
     if (string.IsNullOrWhiteSpace(nombre) || nombre.Length > 120)
         return new JsonResult(new { mensaje = "Escribe un nombre de 1 a 120 caracteres." }) { StatusCode = 400 };

     // SQLite NOCASE no cubre todos los caracteres Unicode. Se compara en .NET.
     var candidatos = await db.Clientes.AsNoTracking().Select(c => new { c.Id, c.Nombre }).ToListAsync();
     var coincidencias = candidatos.Where(c => string.Equals(c.Nombre.Trim(), nombre, StringComparison.OrdinalIgnoreCase)).ToList();
     if (coincidencias.Count > 1)
         return new JsonResult(new { mensaje = "Hay varios clientes con ese nombre. Selecciona el registro correcto de la lista." }) { StatusCode = 409 };
     if (coincidencias.Count == 1)
         return new JsonResult(new { id = coincidencias[0].Id, nombre = coincidencias[0].Nombre, existente = true });

     var cliente = new Cliente { Nombre = nombre };
     db.Clientes.Add(cliente);
     try { await db.SaveChangesAsync(); }
     catch (DbUpdateException)
     {
         return new JsonResult(new { mensaje = "No se pudo registrar el cliente. Intenta nuevamente." }) { StatusCode = 500 };
     }
     return new JsonResult(new { id = cliente.Id, nombre = cliente.Nombre, existente = false });
 }
}
