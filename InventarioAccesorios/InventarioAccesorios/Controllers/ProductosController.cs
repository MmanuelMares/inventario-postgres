using Microsoft.AspNetCore.Mvc;
using InventarioApp.Models;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace InventarioApp.Controllers
{
    public class ProductosController : Controller
    {
        private readonly InventarioContext _context;

        public ProductosController(InventarioContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Usuario") == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            var productos = _context.Productos.ToList();

            ViewBag.TotalProductos = _context.Productos.Count();

            ViewBag.InventarioBajo = _context.Productos
                .Where(p => p.Cantidad <= 3)
                .Count();

            ViewBag.ValorInventario = _context.Productos
                .Sum(p => p.PrecioCompra * p.Cantidad);

            var ventas = _context.Ventas.ToList();

            if (ventas.Any())
            {
                var masVendido = ventas
                    .GroupBy(v => v.ProductoId)
                    .Select(g => new
                    {
                        ProductoId = g.Key,
                        Total = g.Sum(x => x.Cantidad)
                    })
                    .OrderByDescending(x => x.Total)
                    .First();

                var producto = _context.Productos
                    .FirstOrDefault(p => p.Id == masVendido.ProductoId);

                ViewBag.ProductoMasVendido = producto != null
                    ? producto.Nombre + " (" + masVendido.Total + " ventas)"
                    : "Sin ventas";
            }
            else
            {
                ViewBag.ProductoMasVendido = "Sin ventas";
            }
            // 💰 TOTAL COMPRA INVENTARIO
            ViewBag.TotalCompraInventario = _context.Productos
                .Sum(p => p.PrecioCompra * p.Cantidad);

            // 💸 TOTAL GASTADO EN VENTAS (costo)
            ViewBag.TotalCostoVentas = _context.Ventas
                .Sum(v => v.Cantidad * (v.PrecioVenta - v.Ganancia));

            // 💵 TOTAL VENTAS
            ViewBag.TotalVentas = _context.Ventas
                .Sum(v => v.PrecioVenta);

            // 📈 GANANCIA TOTAL
            ViewBag.GananciaTotal = _context.Ventas
                .Sum(v => v.Ganancia);
            return View(productos);
        }

        
        public IActionResult Crear()
         {
             return View();
         }
        
        [HttpPost]
        public async Task<IActionResult> Crear(Producto producto, IFormFile archivoImagen)
        {
            if (archivoImagen != null && archivoImagen.Length > 0)
            {
                // Generar nombre único
                var nombreArchivo = Guid.NewGuid().ToString() + Path.GetExtension(archivoImagen.FileName);

                // Ruta física donde se guardará
                var ruta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/imagenes/productos", nombreArchivo);

                // Guardar archivo en la carpeta
                using (var stream = new FileStream(ruta, FileMode.Create))
                {
                    await archivoImagen.CopyToAsync(stream);
                }

                // Guardar ruta en la base de datos
                producto.Imagen = "/imagenes/productos/" + nombreArchivo;
            }

            _context.Add(producto);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public IActionResult Editar(int id)
        {
            var producto = _context.Productos.Find(id);

            if (producto == null)
                return NotFound();

            return View(producto);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Producto producto, IFormFile archivoImagen)
        {
            var productoBD = _context.Productos.Find(producto.Id);

            if (productoBD == null)
                return NotFound();

            productoBD.Nombre = producto.Nombre;
            productoBD.Modelo = producto.Modelo;
            productoBD.PrecioCompra = producto.PrecioCompra;
            productoBD.PrecioVenta = producto.PrecioVenta;
            productoBD.Cantidad = producto.Cantidad;

            if (archivoImagen != null && archivoImagen.Length > 0)
            {
                var nombreArchivo = Guid.NewGuid().ToString() + Path.GetExtension(archivoImagen.FileName);

                var ruta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/imagenes/productos", nombreArchivo);

                using (var stream = new FileStream(ruta, FileMode.Create))
                {
                    await archivoImagen.CopyToAsync(stream);
                }

                productoBD.Imagen = "/imagenes/productos/" + nombreArchivo;
            }

            _context.SaveChanges();

            return RedirectToAction("Index");
        }
        // GET
        public IActionResult Vender(int id)
        {
            var producto = _context.Productos.Find(id);

            if (producto == null)
                return NotFound();

            return View(producto);
        }

        // POST
        [HttpPost]
        public IActionResult Vender(int id, int cantidad)
        {
            var producto = _context.Productos.Find(id);

            if (producto == null)
                return NotFound();

            if (cantidad > producto.Cantidad)
            {
                return BadRequest("No hay suficiente stock");
            }

            producto.Cantidad -= cantidad;

            var venta = new Venta
            {
                ProductoId = producto.Id,
                Cantidad = cantidad,
                PrecioVenta = producto.PrecioVenta * cantidad,
                Ganancia = (producto.PrecioVenta - producto.PrecioCompra) * cantidad,
                Fecha = DateTime.Now
            };

            _context.Ventas.Add(venta);

            var historial = new HistorialMovimiento
            {
                ProductoId = producto.Id,
                Accion = "Venta",
                Cantidad = cantidad,
                Usuario = HttpContext.Session.GetString("Usuario") ?? "Desconocido",
                Fecha = DateTime.Now
            };

            _context.HistorialMovimientos.Add(historial);

            _context.SaveChanges();

            return RedirectToAction("Index");
        }
        public IActionResult Eliminar(int id)
        {
            var producto = _context.Productos.Find(id);

            if (producto == null)
                return NotFound();

            var historial = new HistorialMovimiento
            {
                ProductoId = producto.Id,
                Accion = "Producto eliminado",
                Cantidad = producto.Cantidad,
                Usuario = HttpContext.Session.GetString("Usuario") ?? "Desconocido",
                Fecha = DateTime.Now
            };

            _context.HistorialMovimientos.Add(historial);

            if (!string.IsNullOrEmpty(producto.Imagen))
            {
                var ruta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", producto.Imagen.TrimStart('/'));

                if (System.IO.File.Exists(ruta))
                {
                    System.IO.File.Delete(ruta);
                }
            }

            _context.Productos.Remove(producto);

            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}