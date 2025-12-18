using Microsoft.AspNetCore.Mvc;
using SICABER.Data;
using Microsoft.EntityFrameworkCore;

namespace SICABER.Controllers
{
    public class BaristaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BaristaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- MÉTODO DE SEGURIDAD ---
        private bool NoEsBarista()
        {
            var rol = HttpContext.Session.GetString("UsuarioRol");
            return string.IsNullOrEmpty(rol) || (rol != "Barista" && rol != "Administrador");
        }

        // GET: Barista/Index - Dashboard de Barista
        public IActionResult Index()
        {
            if (NoEsBarista())
                return RedirectToAction("Login", "Acceso");

            ViewBag.UsuarioNombre = HttpContext.Session.GetString("UsuarioNombre");
            ViewBag.UsuarioRol = HttpContext.Session.GetString("UsuarioRol");

            return View();
        }

        // GET: Barista/Pedidos
        public IActionResult Pedidos()
        {
            if (NoEsBarista())
                return RedirectToAction("Login", "Acceso");

            return View();
        }

        // GET: Barista/Produccion
        public IActionResult Produccion()
        {
            if (NoEsBarista())
                return RedirectToAction("Login", "Acceso");

            return View();
        }

        // GET: Barista/Inventario
        public IActionResult Inventario()
        {
            if (NoEsBarista())
                return RedirectToAction("Login", "Acceso");

            return View();
        }
    }
}