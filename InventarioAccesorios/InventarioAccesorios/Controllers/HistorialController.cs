using Microsoft.AspNetCore.Mvc;
using InventarioApp.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore;


namespace InventarioApp.Controllers
{
    public class HistorialController : Controller
    {
        private readonly InventarioContext _context;

        public HistorialController(InventarioContext context)
        {
            _context = context;
        }

        public IActionResult Index(string buscar, DateTime? fechaInicio, DateTime? fechaFin)
        {
            if (HttpContext.Session.GetString("Usuario") == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            var historial = _context.HistorialMovimientos
                .Include(h => h.Producto)
                .OrderByDescending(h => h.Fecha)
                .AsQueryable();

            if (!string.IsNullOrEmpty(buscar))
            {
                historial = historial.Where(h =>
                    h.Accion.Contains(buscar) ||
                    h.Usuario.Contains(buscar));
            }

            if (fechaInicio.HasValue)
                historial = historial.Where(h => h.Fecha >= fechaInicio);

            if (fechaFin.HasValue)
                historial = historial.Where(h => h.Fecha <= fechaFin);

            return View(historial.ToList());
        }
    }
}