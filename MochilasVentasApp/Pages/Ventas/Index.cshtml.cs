using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MochilasVentasApp.Models;
using MochilasVentasApp.Services;
namespace MochilasVentasApp.Pages.Ventas;
public class IndexModel(VentasService service):PageModel {
 [BindProperty(SupportsGet=true)] public string? Q {get;set;}
 [BindProperty(SupportsGet=true)] public string? Estado {get;set;}
 [BindProperty(SupportsGet=true)] public DateTime? Desde {get;set;}
 [BindProperty(SupportsGet=true)] public DateTime? Hasta {get;set;}
 [BindProperty(SupportsGet=true)] public string? Sort {get;set;}
 public List<VentaCabecera> Items {get;set;}=new();
 public async Task OnGetAsync(){var query=service.Query();if(!string.IsNullOrWhiteSpace(Q)){if(int.TryParse(Q.TrimStart('#'),out var id))query=query.Where(v=>v.Id==id||v.Cliente.Nombre.Contains(Q));else query=query.Where(v=>v.Cliente.Nombre.Contains(Q));}if(Estado=="paid")query=query.Where(v=>v.Pagada);if(Estado=="pending")query=query.Where(v=>!v.Pagada);if(Desde.HasValue)query=query.Where(v=>v.Fecha>=Desde.Value.Date);if(Hasta.HasValue && Hasta.Value.Date<DateTime.MaxValue.Date)query=query.Where(v=>v.Fecha<Hasta.Value.Date.AddDays(1));Items=await query.OrderByDescending(v=>v.Fecha).ToListAsync();Items=Sort switch{"asc"=>Items.OrderBy(v=>v.Fecha).ToList(),"total"=>Items.OrderByDescending(v=>v.Total).ToList(),"cliente"=>Items.OrderBy(v=>v.Cliente.Nombre).ToList(),_=>Items};}
 public async Task<IActionResult> OnPostPagoAsync(int id,bool pagada){try{await service.CambiarPagoAsync(id,pagada);TempData["Ok"]="Estado de pago actualizado.";}catch(InvalidOperationException ex){TempData["Error"]=ex.Message;}return RedirectToPage();}
 public async Task<IActionResult> OnPostEliminarAsync(int id){try{await service.EliminarAsync(id);TempData["Ok"]="Venta eliminada y existencias restituidas.";}catch(InvalidOperationException ex){TempData["Error"]=ex.Message;}return RedirectToPage();}
}
