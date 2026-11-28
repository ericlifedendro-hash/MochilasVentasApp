using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace MochilasVentasApp.Models;
public class Cliente {
    public int Id { get; set; }
    [Required, StringLength(120)] public string Nombre { get; set; } = "";
    [StringLength(30)] public string? Telefono { get; set; }
    [EmailAddress, StringLength(150)] public string? Correo { get; set; }
}
public class Producto {
    public int Id { get; set; }
    [Required, StringLength(120)] public string Nombre { get; set; } = "";
    [StringLength(60)] public string? Categoria { get; set; }
    [Range(typeof(decimal), "0.01", "1000000")] public decimal Precio { get; set; }
    [Range(0, 1000000)] public int Stock { get; set; }
    [Range(0, 1000000)] public int StockMinimo { get; set; } = 5;
}
public class VentaCabecera {
    public int Id { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Now;
    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;
    public decimal Descuento { get; set; }
    public bool Pagada { get; set; }
    public List<VentaDetalle> Detalles { get; set; } = new();
    [NotMapped] public decimal Subtotal => Detalles.Sum(d => d.Importe);
    [NotMapped] public decimal Total => Money.Round(Subtotal * (1 - Descuento / 100m));
}
public class VentaDetalle {
    public int Id { get; set; }
    public int VentaCabeceraId { get; set; }
    public VentaCabecera Venta { get; set; } = null!;
    public int ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    [NotMapped] public decimal Importe => Money.Round(Cantidad * PrecioUnitario);
}
public static class Money { public static decimal Round(decimal n) => Math.Round(n, 2, MidpointRounding.AwayFromZero); }
public class VentaInput {
    [Range(1,int.MaxValue,ErrorMessage="Selecciona un cliente.")] public int ClienteId { get; set; }
    [Range(typeof(decimal),"0","100",ErrorMessage="El descuento debe estar entre 0 y 100.")] public decimal Descuento { get; set; }
    public bool Pagada { get; set; }
    public List<LineaInput> Lineas { get; set; } = new();
}
public class LineaInput {
    [Range(1,int.MaxValue)] public int ProductoId { get; set; }
    [Range(1,1000000)] public int Cantidad { get; set; } = 1;
}
