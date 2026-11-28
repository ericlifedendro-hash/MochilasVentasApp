using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MochilasVentasApp.Data;
using MochilasVentasApp.Models;
using MochilasVentasApp.Services;
namespace MochilasVentasApp.Pages;
public class ClientesModel(AppDbContext db, VentasService ventas):PageModel {
 [BindProperty(SupportsGet=true)] public string? Q {get;set;}
 [BindProperty(SupportsGet=true)] public string? Sort {get;set;}
 [BindProperty] public int Id {get;set;}
 [BindProperty] public EditInput Input {get;set;}=new();
 public List<Cliente> Items {get;set;}=new();
 public List<VentaCabecera> Historial {get;set;}=new();
 public string? HistorialNombre {get;set;}
 public class EditInput {
    [Required, StringLength(120)] public string Nombre {get;set;}="";
    [StringLength(30)] public string? Telefono {get;set;}
    [EmailAddress, StringLength(150)] public string? Correo {get;set;}
 }
 private async Task LoadAsync() {var query=db.Clientes.AsNoTracking();if(!string.IsNullOrWhiteSpace(Q))query=query.Where(c=>c.Nombre.Contains(Q) || (c.Telefono != null && c.Telefono.Contains(Q)) || (c.Correo != null && c.Correo.Contains(Q))); Items=await (Sort=="desc"?query.OrderByDescending(c=>c.Nombre):query.OrderBy(c=>c.Nombre)).ToListAsync();}
 public async Task<IActionResult> OnGetAsync(int? edit,int? historial) {await LoadAsync(); if(edit.HasValue){var item=await db.Clientes.FindAsync(edit.Value);if(item==null)return NotFound();Id=item.Id;Input=new(){Nombre=item.Nombre,Telefono=item.Telefono,Correo=item.Correo};} if(historial.HasValue){var c=await db.Clientes.FindAsync(historial.Value);if(c==null)return NotFound();HistorialNombre=c.Nombre;Historial=await ventas.Query().Where(v=>v.ClienteId==c.Id).OrderByDescending(v=>v.Fecha).ToListAsync();}return Page();}
 public async Task<IActionResult> OnPostGuardarAsync() {if(string.IsNullOrWhiteSpace(Input.Nombre))ModelState.AddModelError("Input.Nombre","Escribe un nombre.");if(!ModelState.IsValid){await LoadAsync();return Page();}var item=Id==0?new Cliente():await db.Clientes.FindAsync(Id);if(item==null)return NotFound();Input.Nombre=Input.Nombre.Trim();item.Nombre=Input.Nombre;item.Telefono=Input.Telefono;item.Correo=Input.Correo;if(Id==0)db.Clientes.Add(item);await db.SaveChangesAsync();TempData["Ok"]="Registro guardado.";return RedirectToPage();}
 public async Task<IActionResult> OnPostEliminarAsync(int id) {var item=await db.Clientes.FindAsync(id);if(item==null)return NotFound();if(await db.Ventas.AnyAsync(v=>v.ClienteId==id)){TempData["Error"]="No se puede eliminar: está asociado a ventas registradas.";return RedirectToPage();}db.Clientes.Remove(item);try{await db.SaveChangesAsync();TempData["Ok"]="Registro eliminado.";}catch(DbUpdateException){TempData["Error"]="No se pudo eliminar el registro relacionado.";}return RedirectToPage();}
}
