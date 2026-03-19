using System;
using System.ComponentModel.DataAnnotations;

namespace InventarioApp.Models
{
    public class Venta
    {
        [Key]
        public int Id { get; set; }

        public int ProductoId { get; set; }

        public Producto? Producto { get; set; } 

        public int Cantidad { get; set; }

        public decimal PrecioVenta { get; set; }

        public decimal Ganancia { get; set; }

        public DateTime Fecha { get; set; }
    }
}