using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MochilasVentasApp.Data;
using MochilasVentasApp.Models;
using MochilasVentasApp.Services;
namespace MochilasVentasApp.Pages;
public class ProductosModel(AppDbContext db, VentasService ventas):PageModel {
 [BindProperty(SupportsGet=true)] public string? Q {get;set;}
 [BindProperty(SupportsGet=true)] public string? Sort {get;set;}
 [BindProperty] public int Id {get;set;}
 [BindProperty] public EditInput Input {get;set;}=new();
 public List<Producto> Items {get;set;}=new();
 public List<VentaCabecera> Historial {get;set;}=new();
 public string? HistorialNombre {get;set;}
 public class EditInput {
    [Required, StringLength(120)] public string Nombre {get;set;}="";
    [StringLength(60)] public string? Categoria {get;set;}
    [Range(typeof(decimal),"0.01","1000000")] public decimal Precio {get;set;}
    [Range(0,1000000)] public int Stock {get;set;}
    [Range(0,1000000)] public int StockMinimo {get;set;}=5;
 }
 private async Task LoadAsync() {var query=db.Productos.AsNoTracking();if(!string.IsNullOrWhiteSpace(Q))query=query.Where(c=>c.Nombre.Contains(Q) || (c.Categoria != null && c.Categoria.Contains(Q))); Items=await (Sort=="desc"?query.OrderByDescending(c=>c.Nombre):query.OrderBy(c=>c.Nombre)).ToListAsync();}
 public async Task<IActionResult> OnGetAsync(int? edit,int? historial) {await LoadAsync(); if(edit.HasValue){var item=await db.Productos.FindAsync(edit.Value);if(item==null)return NotFound();Id=item.Id;Input=new(){Nombre=item.Nombre,Categoria=item.Categoria,Precio=item.Precio,Stock=item.Stock,StockMinimo=item.StockMinimo};} return Page();}
 public async Task<IActionResult> OnPostGuardarAsync() {if(string.IsNullOrWhiteSpace(Input.Nombre))ModelState.AddModelError("Input.Nombre","Escribe un nombre.");if(!ModelState.IsValid){await LoadAsync();return Page();}var item=Id==0?new Producto():await db.Productos.FindAsync(Id);if(item==null)return NotFound();Input.Nombre=Input.Nombre.Trim();item.Nombre=Input.Nombre;item.Categoria=Input.Categoria;item.Precio=Input.Precio;item.Stock=Input.Stock;item.StockMinimo=Input.StockMinimo;item.Precio=Money.Round(item.Precio);if(Id==0)db.Productos.Add(item);await db.SaveChangesAsync();TempData["Ok"]="Registro guardado.";return RedirectToPage();}
 public async Task<IActionResult> OnPostEliminarAsync(int id) {var item=await db.Productos.FindAsync(id);if(item==null)return NotFound();if(await db.Detalles.AnyAsync(d=>d.ProductoId==id)){TempData["Error"]="No se puede eliminar: está asociado a ventas registradas.";return RedirectToPage();}db.Productos.Remove(item);try{await db.SaveChangesAsync();TempData["Ok"]="Registro eliminado.";}catch(DbUpdateException){TempData["Error"]="No se pudo eliminar el registro relacionado.";}return RedirectToPage();}
}
