using InventarioAccesorios.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace InventarioApp.Models
{
    public class InventarioContext : DbContext
    {
        public InventarioContext(DbContextOptions<InventarioContext> options)
            : base(options)
        {
        }

        public DbSet<Producto> Productos { get; set; }

        public DbSet<Venta> Ventas { get; set; }

        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<HistorialMovimiento> HistorialMovimientos { get; set; }
    }
} 