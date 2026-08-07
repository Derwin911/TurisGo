using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using TurisGO.Data;
using TurisGO.Models;


namespace TurisGO.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class UsuariosController : Controller
    {
        private readonly TurisGoDbContext _context;

        public UsuariosController(TurisGoDbContext context)
        {
            _context = context;
        }

        // GET: Usuarios
        public async Task<IActionResult> Index(string buscar)
        {
            var usuarios = _context.Usuarios
                .Include(u => u.IdRolNavigation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                usuarios = usuarios.Where(u =>
                    u.Nombre.Contains(buscar) ||
                    u.Apellido.Contains(buscar) ||
                    u.Cedula.Contains(buscar) ||
                    u.Correo.Contains(buscar));
            }

            ViewBag.Buscar = buscar;

            return View(await usuarios.ToListAsync());
        }

        // GET: Usuarios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuario = await _context.Usuarios
                .Include(u => u.IdRolNavigation)
                .FirstOrDefaultAsync(m => m.IdUsuario == id);
            if (usuario == null)
            {
                return NotFound();
            }

            return View(usuario);
        }

        // GET: Usuarios/Create
        public IActionResult Create()
        {
            ViewData["IdRol"] = new SelectList(_context.Roles, "IdRol", "Nombre");
            return View();
        }

        // POST: Usuarios/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdUsuario,Nombre,Apellido,Cedula,Telefono,Correo,Password,Activo,IdRol")] Usuario usuario)
        {
            try
            {
                // Cifrar la contraseña
                usuario.Password = BCrypt.Net.BCrypt.HashPassword(usuario.Password);

                _context.Add(usuario);

                await _context.SaveChangesAsync();

                await CrearNotificacion(
                    usuario.IdUsuario,
                    "Su cuenta ha sido creada correctamente.");

                TempData["Success"] = "Usuario registrado correctamente.";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                return Content(ex.InnerException?.Message ?? ex.Message);
            }
        }

        // GET: Usuarios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }
            ViewData["IdRol"] = new SelectList(_context.Roles, "IdRol", "Nombre", usuario.IdRol);
            return View(usuario);
        }

        // POST: Usuarios/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdUsuario,Nombre,Apellido,Cedula,Telefono,Correo,Password,Activo,IdRol")] Usuario usuario)
        {
            if (id != usuario.IdUsuario)
            {
                return NotFound();
            }

            if (true)
            {
                try
                {
                    var usuarioActual = await _context.Usuarios
                        .AsNoTracking()
                        .FirstOrDefaultAsync(u => u.IdUsuario == usuario.IdUsuario);

                    if (usuarioActual == null)
                    {
                        return NotFound();
                    }

                    // Si cambió la contraseña, volver a cifrarla
                    if (usuario.Password != usuarioActual.Password)
                    {
                        usuario.Password = BCrypt.Net.BCrypt.HashPassword(usuario.Password);
                    }

                    _context.Update(usuario);

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UsuarioExists(usuario.IdUsuario))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["Success"] = "Usuario actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdRol"] = new SelectList(_context.Roles, "IdRol", "Nombre", usuario.IdRol);
            return View(usuario);
        }

        // GET: Usuarios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuario = await _context.Usuarios
                .Include(u => u.IdRolNavigation)
                .FirstOrDefaultAsync(m => m.IdUsuario == id);
            if (usuario == null)
            {
                return NotFound();
            }

            return View(usuario);
        }

        // POST: Usuarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario != null)
            {
                // Eliminar primero las notificaciones del usuario
                var notificaciones = _context.Notificaciones
                    .Where(n => n.IdUsuario == id);

                _context.Notificaciones.RemoveRange(notificaciones);

                // Ahora eliminar el usuario
                _context.Usuarios.Remove(usuario);

                await _context.SaveChangesAsync();

                TempData["Success"] = "Usuario eliminado correctamente.";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool UsuarioExists(int id)
        {
            return _context.Usuarios.Any(e => e.IdUsuario == id);
        }
        private async Task CrearNotificacion(int idUsuario, string mensaje)
        {
            var notificacion = new Notificacione
            {
                IdUsuario = idUsuario,
                Mensaje = mensaje,
                Fecha = DateTime.Now,
                Leida = false
            };

            _context.Notificaciones.Add(notificacion);

            await _context.SaveChangesAsync();
        }
    }
}
