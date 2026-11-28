using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MochilasVentasApp.Models;
using MochilasVentasApp.Services;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
namespace MochilasVentasApp.Pages;
public class ReportesModel(VentasService service):PageModel {
 [BindProperty(SupportsGet=true)] public string Periodo {get;set;}="mes";
 [BindProperty(SupportsGet=true)] public DateTime Fecha {get;set;}=DateTime.Today;
 public DateTime Inicio {get;set;} public DateTime Fin {get;set;}
 public List<VentaCabecera> Items {get;set;}=new();
 private async Task LoadAsync(){var f=Fecha.Date;if(f.Year<1900||f.Year>9998)f=DateTime.Today;Fecha=f;Inicio=Periodo switch{"dia"=>f,"semana"=>f.AddDays(-((int)f.DayOfWeek+6)%7),"anio"=>new DateTime(f.Year,1,1),_=>new DateTime(f.Year,f.Month,1)};Fin=Periodo switch{"dia"=>Inicio.AddDays(1),"semana"=>Inicio.AddDays(7),"anio"=>Inicio.AddYears(1),_=>Inicio.AddMonths(1)};Items=await service.Query().Where(v=>v.Fecha>=Inicio&&v.Fecha<Fin).OrderBy(v=>v.Fecha).ToListAsync();}
 public async Task OnGetAsync()=>await LoadAsync();
 public async Task<IActionResult> OnGetPdfAsync(){await LoadAsync();var bytes=Document.Create(doc=>doc.Page(page=>{page.Size(PageSizes.A4);page.Margin(30);page.DefaultTextStyle(t=>t.FontSize(10));page.Header().Column(c=>{c.Item().Text("MOCHILAS / REPORTE DE VENTAS").FontSize(19).Bold().FontColor("#354719");c.Item().Text($"{Inicio:dd/MM/yyyy} – {Fin.AddDays(-1):dd/MM/yyyy} · MXN");c.Item().PaddingBottom(12).Text($"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}").FontSize(9);});page.Content().Column(c=>{c.Spacing(12);c.Item().Text($"Ventas: {Items.Count} | Total: {Items.Sum(v=>v.Total):C} | Cobrado: {Items.Where(v=>v.Pagada).Sum(v=>v.Total):C} | Pendiente: {Items.Where(v=>!v.Pagada).Sum(v=>v.Total):C}").Bold();c.Item().Table(t=>{t.ColumnsDefinition(cols=>{cols.ConstantColumn(42);cols.ConstantColumn(75);cols.RelativeColumn(2);cols.ConstantColumn(75);cols.ConstantColumn(75);});t.Header(h=>{foreach(var s in new[]{"Folio","Fecha","Cliente","Total","Estado"})h.Cell().Background("#26351E").Padding(6).Text(s).FontColor(Colors.White).Bold();});foreach(var v in Items){foreach(var s in new[]{v.Id.ToString("D4"),v.Fecha.ToString("dd/MM/yyyy"),v.Cliente.Nombre,v.Total.ToString("C"),v.Pagada?"Pagada":"Pendiente"})t.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(s);} });if(Items.Count==0)c.Item().Text("No se registraron ventas en el periodo.");});page.Footer().AlignCenter().Text(t=>{t.Span("MochilasVentasApp 2.0 · Página ");t.CurrentPageNumber();t.Span(" de ");t.TotalPages();});})).GeneratePdf();return File(bytes,"application/pdf",$"ventas-{Inicio:yyyyMMdd}-{Fin.AddDays(-1):yyyyMMdd}.pdf");}
}
