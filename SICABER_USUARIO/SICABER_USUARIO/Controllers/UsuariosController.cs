using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SICABER.Data;
using SICABER.Models;
using Microsoft.AspNetCore.Http;

namespace SICABER_USUARIO.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsuariosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- MÉTODO DE SEGURIDAD MEJORADO ---
        private bool NoEsAdministrador()
        {
            // Devuelve TRUE si NO está logueado O si el Rol NO es "Administrador"
            var rol = HttpContext.Session.GetString("UsuarioRol");
            return string.IsNullOrEmpty(rol) || rol != "Administrador";
        }

        // GET: Usuarios
        public async Task<IActionResult> Index()
        {
            if (NoEsAdministrador())
                return RedirectToAction("Login", "Acceso");

            return View(await _context.Usuarios.ToListAsync());
        }

        // GET: Usuarios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (NoEsAdministrador())
                return RedirectToAction("Login", "Acceso");

            if (id == null)
                return NotFound();

            var usuario = await _context.Usuarios.FirstOrDefaultAsync(m => m.IdUsuario == id);

            if (usuario == null)
                return NotFound();

            return View(usuario);
        }

        // GET: Usuarios/Create
        public IActionResult Create()
        {
            if (NoEsAdministrador())
                return RedirectToAction("Login", "Acceso");

            return View();
        }

        // POST: Usuarios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdUsuario,NombreCompleto,Correo,Password,Estado,Rol")] Usuario usuario)
        {
            if (NoEsAdministrador())
                return RedirectToAction("Login", "Acceso");

            // 🔒 VALIDACIÓN: No permitir crear usuarios con rol "Administrador"
            if (usuario.Rol == "Administrador")
            {
                TempData["Error"] = "⚠️ No se pueden crear usuarios con rol de Administrador. Solo existe un administrador principal en el sistema.";
                return View(usuario);
            }

            // Validar que el correo no exista
            if (_context.Usuarios.Any(u => u.Correo == usuario.Correo))
            {
                TempData["Error"] = "⚠️ El correo electrónico ya está registrado.";
                return View(usuario);
            }

            if (ModelState.IsValid)
            {
                _context.Add(usuario);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"✅ Usuario '{usuario.NombreCompleto}' creado correctamente con rol de {usuario.Rol}.";
                return RedirectToAction(nameof(Index));
            }

            return View(usuario);
        }

        // GET: Usuarios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (NoEsAdministrador())
                return RedirectToAction("Login", "Acceso");

            if (id == null)
                return NotFound();

            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
                return NotFound();

            return View(usuario);
        }

        // POST: Usuarios/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdUsuario,NombreCompleto,Correo,Password,Estado,Rol")] Usuario usuario)
        {
            if (NoEsAdministrador())
                return RedirectToAction("Login", "Acceso");

            if (id != usuario.IdUsuario)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(usuario);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UsuarioExists(usuario.IdUsuario))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(usuario);
        }

        // GET: Usuarios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (NoEsAdministrador())
                return RedirectToAction("Login", "Acceso");

            if (id == null)
                return NotFound();

            var usuario = await _context.Usuarios.FirstOrDefaultAsync(m => m.IdUsuario == id);

            if (usuario == null)
                return NotFound();

            return View(usuario);
        }

        // POST: Usuarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (NoEsAdministrador())
                return RedirectToAction("Login", "Acceso");

            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario != null)
            {
                // 🔒 PROTECCIÓN: No permitir eliminar al Administrador Principal
                if (usuario.Correo == "admin@sicaber.com")
                {
                    TempData["Error"] = "⚠️ No se puede eliminar al Administrador Principal del sistema.";
                    return RedirectToAction(nameof(Index));
                }

                _context.Usuarios.Remove(usuario);
                await _context.SaveChangesAsync();
                TempData["Success"] = "✅ Usuario eliminado correctamente.";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool UsuarioExists(int id)
        {
            return _context.Usuarios.Any(e => e.IdUsuario == id);
        }

        // GET: Usuarios/ReporteUsuarios
        public async Task<IActionResult> ReporteUsuarios()
        {
            if (NoEsAdministrador())
                return RedirectToAction("Login", "Acceso");

            return View(await _context.Usuarios.OrderBy(u => u.NombreCompleto).ToListAsync());
        }

        // POST: Usuarios/ToggleEstado - Activar/Desactivar usuario
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleEstado(int id, bool nuevoEstado)
        {
            if (NoEsAdministrador())
                return RedirectToAction("Login", "Acceso");

            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario != null)
            {
                // 🔒 PROTECCIÓN: No permitir desactivar al Administrador Principal
                if (usuario.Correo == "admin@sicaber.com")
                {
                    TempData["Error"] = "⚠️ No se puede desactivar al Administrador Principal del sistema.";
                    return RedirectToAction(nameof(Index));
                }

                usuario.Estado = nuevoEstado;
                await _context.SaveChangesAsync();

                TempData["Success"] = nuevoEstado
                    ? $"✅ Usuario '{usuario.NombreCompleto}' activado correctamente."
                    : $"⚠️ Usuario '{usuario.NombreCompleto}' desactivado correctamente.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}