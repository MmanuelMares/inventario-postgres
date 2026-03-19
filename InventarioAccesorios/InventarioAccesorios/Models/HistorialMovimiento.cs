namespace InventarioApp.Models
{
    public class HistorialMovimiento
    {
        public int Id { get; set; }

        public int ProductoId { get; set; }

        public Producto? Producto { get; set; } 

        public string Accion { get; set; }

        public int Cantidad { get; set; }

        public string Usuario { get; set; }

        public DateTime Fecha { get; set; }
    }
}