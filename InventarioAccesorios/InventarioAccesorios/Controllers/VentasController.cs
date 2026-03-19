using Microsoft.AspNetCore.Mvc;
using InventarioApp.Models;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace InventarioApp.Controllers
{
    public class VentasController : Controller
    {
        private readonly InventarioContext _context;

        public VentasController(InventarioContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("Usuario") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var ventas = _context.Ventas
        .Include(v => v.Producto) // 👈 ESTO ES LA CLAVE
        .ToList();

            return View(ventas);
        }
    }
}