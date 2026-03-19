using Microsoft.AspNetCore.Mvc;
using InventarioApp.Models;
using System.Linq;

namespace InventarioApp.Controllers
{
    public class DashboardController : Controller
    {
        private readonly InventarioContext _context;

        public DashboardController(InventarioContext context)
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

            var nombres = productos.Select(p => p.Nombre).ToList();
            var cantidades = productos.Select(p => p.Cantidad).ToList();

            ViewBag.Nombres = nombres;
            ViewBag.Cantidades = cantidades;

            return View();
        }

    }
}