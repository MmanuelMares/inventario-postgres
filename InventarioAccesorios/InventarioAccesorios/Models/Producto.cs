using System.ComponentModel.DataAnnotations;

namespace InventarioApp.Models
{
    public class Producto
    {
        public int Id { get; set; }

        public string? Nombre { get; set; }

        public string? Modelo { get; set; }

        public decimal PrecioCompra { get; set; }

        public decimal PrecioVenta { get; set; }

        public int Cantidad { get; set; }

        public string? Imagen { get; set; }
    }
}