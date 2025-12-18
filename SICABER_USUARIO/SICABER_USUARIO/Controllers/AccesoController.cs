using Microsoft.AspNetCore.Mvc;
using SICABER.Data;
using SICABER.Models;

namespace SICABER.Controllers
{
    public class AccesoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccesoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ------------------------ LOGIN (GET) ------------------------
        public IActionResult Login() => View();

        // ------------------------ LOGIN (POST) ------------------------
        [HttpPost]
        public IActionResult Login(string correo, string password)
        {
            var user = _context.Usuarios.FirstOrDefault(u => u.Correo == correo && u.Password == password);

            if (user != null)
            {
                // 🔒 VALIDAR SI EL USUARIO ESTÁ ACTIVO
                if (!user.Estado)
                {
                    ViewBag.Error = "⚠️ Tu cuenta ha sido desactivada. Contacta al administrador.";
                    return View();
                }

                // --- GUARDAR DATOS EN SESIÓN ---
                HttpContext.Session.SetString("UsuarioNombre", user.NombreCompleto);
                HttpContext.Session.SetString("UsuarioRol", user.Rol);
                HttpContext.Session.SetInt32("UsuarioId", user.IdUsuario);

                // --- REDIRECCIÓN POR ROL ---
                if (user.Rol == "Administrador")
                {
                    // Administrador → Panel de gestión de usuarios
                    return RedirectToAction("Index", "Usuarios");
                }
                else if (user.Rol == "Cajero")
                {
                    // Cajero → Dashboard de Cajero
                    return RedirectToAction("Index", "Cajero");
                }
                else if (user.Rol == "Barista")
                {
                    // Barista → Dashboard de Barista
                    return RedirectToAction("Index", "Barista");
                }
                else // Cliente
                {
                    // Cliente → Página de inicio
                    return RedirectToAction("Index", "Home");
                }
            }

            ViewBag.Error = "❌ Credenciales incorrectas";
            return View();
        }

        // ------------------------ LOGOUT ------------------------
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // ------------------------ RECUPERAR PASSWORD (GET) ------------------------
        public IActionResult RecuperarPassword()
        {
            return View();
        }

        // ------------------------ RECUPERAR PASSWORD (POST) ------------------------
        [HttpPost]
        public IActionResult RecuperarPassword(string correo)
        {
            // En producción se debe:
            // 1. Generar un token.
            // 2. Guardarlo en la BD con expiración.
            // 3. Enviar correo con enlace de recuperación.
            var user = _context.Usuarios.FirstOrDefault(u => u.Correo == correo);

            // Mensaje genérico por seguridad
            ViewBag.Message = "Si el correo electrónico está registrado, recibirás un mensaje con instrucciones para reestablecer tu contraseña.";
            return View();
        }

        // ------------------------ REGISTRO (GET) ------------------------
        public IActionResult Registro()
        {
            return View();
        }

        // ------------------------ REGISTRO (POST) ------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registro([Bind("NombreCompleto,Correo,Password")] Usuario usuario)
        {
            // Validamos si el correo ya existe para evitar duplicados
            var existe = _context.Usuarios.Any(u => u.Correo == usuario.Correo);
            if (existe)
            {
                ViewBag.Error = "Este correo ya está registrado.";
                return View(usuario);
            }

            if (ModelState.IsValid)
            {
                // Valores predeterminados para un nuevo cliente
                usuario.Rol = "Cliente";
                usuario.Estado = true;

                _context.Add(usuario);
                await _context.SaveChangesAsync();

                // Enviar al login luego de registrarse
                return RedirectToAction(nameof(Login));
            }

            return View(usuario);
        }
    }
}