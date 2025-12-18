using Microsoft.AspNetCore.Mvc;
using SICABER.Data;
using Microsoft.EntityFrameworkCore;

namespace SICABER.Controllers
{
    public class CajeroController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CajeroController(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- MÉTODO DE SEGURIDAD ---
        private bool NoEsCajero()
        {
            var rol = HttpContext.Session.GetString("UsuarioRol");
            return string.IsNullOrEmpty(rol) || (rol != "Cajero" && rol != "Administrador");
        }

        // GET: Cajero/Index - Dashboard de Cajero
        public IActionResult Index()
        {
            if (NoEsCajero())
                return RedirectToAction("Login", "Acceso");

            ViewBag.UsuarioNombre = HttpContext.Session.GetString("UsuarioNombre");
            ViewBag.UsuarioRol = HttpContext.Session.GetString("UsuarioRol");

            return View();
        }

        // GET: Cajero/Ventas
        public IActionResult Ventas()
        {
            if (NoEsCajero())
                return RedirectToAction("Login", "Acceso");

            return View();
        }

        // GET: Cajero/CierreCaja
        public IActionResult CierreCaja()
        {
            if (NoEsCajero())
                return RedirectToAction("Login", "Acceso");

            return View();
        }

        // GET: Cajero/Historial
        public IActionResult Historial()
        {
            if (NoEsCajero())
                return RedirectToAction("Login", "Acceso");

            return View();
        }
    }
}