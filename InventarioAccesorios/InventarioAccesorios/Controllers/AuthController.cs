using Microsoft.AspNetCore.Mvc;
using InventarioAccesorios.Models;
using System.Linq;
using InventarioApp.Models;

namespace InventarioAccesorios.Controllers
{
    public class AuthController : Controller
    {
        private readonly InventarioContext _context;

        public AuthController(InventarioContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var user = _context.Usuarios
                .FirstOrDefault(u => u.Username == username && u.Password == password);

            if (user != null)
            {
                HttpContext.Session.SetString("Usuario", user.Username);
                return RedirectToAction("Index", "Dashboard");
            }

            ViewBag.Error = "Usuario o contraseña incorrectos";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // borra toda la sesión
            return RedirectToAction("Login", "Auth"); // regresa al login
        }

    }
}