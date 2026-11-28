using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using MochilasVentasApp.Data;
using MochilasVentasApp.Services;
using QuestPDF.Infrastructure;

var culture = CultureInfo.GetCultureInfo("es-MX");
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;
var builder = WebApplication.CreateBuilder(args);
var dir = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
Directory.CreateDirectory(dir);
var cs = new SqliteConnectionStringBuilder { DataSource = Path.Combine(dir, "mochilas-v2.db"), ForeignKeys = true }.ToString();
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite(cs));
builder.Services.AddRazorPages();
builder.Services.AddScoped<VentasService>();
QuestPDF.Settings.License = LicenseType.Community;
var app = builder.Build();
app.UseRequestLocalization(new RequestLocalizationOptions().SetDefaultCulture("es-MX").AddSupportedCultures("es-MX").AddSupportedUICultures("es-MX"));
if (!app.Environment.IsDevelopment()) app.UseExceptionHandler("/Error");
app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();
using (var scope = app.Services.CreateScope()) {
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.EnsureCreatedAsync();
    if (app.Configuration.GetValue<bool>("Demo:Enabled")) await DemoData.SeedAsync(db);
}
app.Run();
