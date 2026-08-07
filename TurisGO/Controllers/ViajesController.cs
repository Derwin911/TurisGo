using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TurisGO.Data;
using TurisGO.Models;
using Microsoft.AspNetCore.Authorization;
using TurisGO.Helpers;

namespace TurisGO.Controllers
{
    [Authorize(Roles = "Administrador,Empleado,Chofer")]
    public class ViajesController : Controller
    {
        private readonly TurisGoDbContext _context;

        public ViajesController(TurisGoDbContext context)
        {
            _context = context;
        }

        // GET: Viajes
        public async Task<IActionResult> Index(string buscar)
        {
            var viajes = _context.Viajes
                .Include(v => v.IdChoferNavigation)
                .Include(v => v.IdVehiculoNavigation)
                .Include(v => v.IdReservacionNavigation)
                .AsQueryable();

            // Si es chofer, solo mostrar sus viajes
            if (User.IsInRole("Chofer"))
            {
                int idUsuario = int.Parse(User.FindFirst("IdUsuario")!.Value);

                viajes = viajes.Where(v => v.IdChofer == idUsuario);
            }

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                viajes = viajes.Where(v =>
                    v.IdChoferNavigation.Nombre.Contains(buscar) ||
                    v.IdChoferNavigation.Apellido.Contains(buscar) ||
                    v.IdVehiculoNavigation.Placa.Contains(buscar));
            }

            ViewBag.Buscar = buscar;

            return View(await viajes.ToListAsync());
        }

        // GET: Viajes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var viaje = await _context.Viajes
                .Include(v => v.IdChoferNavigation)
                .Include(v => v.IdReservacionNavigation)
                .Include(v => v.IdVehiculoNavigation)
                .FirstOrDefaultAsync(m => m.IdViaje == id);
            if (viaje == null)
            {
                return NotFound();
            }

            return View(viaje);
        }

        // GET: Viajes/Create
        public IActionResult Create(int? idReservacion)
        {
            ViewData["IdChofer"] = new SelectList(
                _context.Usuarios
                    .Where(u => u.IdRolNavigation.Nombre == "Chofer" && u.Activo == true)
                    .Select(u => new
                    {
                        u.IdUsuario,
                        NombreCompleto = u.Nombre + " " + u.Apellido
                    }),
                "IdUsuario",
                "NombreCompleto");

            ViewData["IdVehiculo"] = new SelectList(
                _context.Vehiculos
                    .Where(v => v.Estado == "Disponible"),
                "IdVehiculo",
                "Placa");

            ViewData["IdReservacion"] = new SelectList(
                _context.Reservaciones,
                "IdReservacion",
                "IdReservacion",
                idReservacion);

            return View();
        }

        // POST: Viajes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdViaje,IdReservacion,IdVehiculo,IdChofer,FechaSalida,FechaLlegada,Estado")] Viaje viaje)
        {
            if (ModelState.IsValid)
            {
                // Verificar si la reservación ya tiene un viaje
                bool existeViaje = await _context.Viajes
                    .AnyAsync(v => v.IdReservacion == viaje.IdReservacion);

                if (existeViaje)
                {
                    ModelState.AddModelError("", "Esta reservación ya tiene un viaje asignado.");
                }
                else
                {
                    // Verificar si el chofer ya tiene un viaje activo
                bool choferOcupado = await _context.Viajes.AnyAsync(v =>
                    v.IdChofer == viaje.IdChofer &&
                    (v.Estado == "Programado" || v.Estado == "En Curso"));

                if (choferOcupado)
                {
                    ModelState.AddModelError("", "El chofer seleccionado ya tiene un viaje activo.");

                        ViewData["IdChofer"] = new SelectList(
                            _context.Usuarios
                                .Where(u => u.IdRolNavigation.Nombre == "Chofer" && u.Activo == true)
                                .Select(u => new
                                {
                                    u.IdUsuario,
                                    NombreCompleto = u.Nombre + " " + u.Apellido
                                }),
                            "IdUsuario",
                            "NombreCompleto",
                            viaje.IdChofer);
                        ViewData["IdVehiculo"] = new SelectList(
                        _context.Vehiculos.Where(v => v.Estado == "Disponible"),
                        "IdVehiculo",
                        "Placa",
                        viaje.IdVehiculo);

                    ViewData["IdReservacion"] = new SelectList(
                        _context.Reservaciones,
                        "IdReservacion",
                        "IdReservacion",
                        viaje.IdReservacion);

                    return View(viaje);
                }
                    _context.Add(viaje);

                    var reservacion = await _context.Reservaciones.FindAsync(viaje.IdReservacion);
                    var vehiculo = await _context.Vehiculos.FindAsync(viaje.IdVehiculo);

                    if (vehiculo != null)
                    {
                        vehiculo.Estado = "Ocupado";
                    }

                    if (reservacion != null)
                    {
                        reservacion.Estado = "Confirmada";
                    }

                    await _context.SaveChangesAsync();

                    // Notificar al cliente que su reservación fue confirmada
                    if (reservacion != null)
                    {
                        await NotificacionHelper.CrearNotificacion(
                            _context,
                            reservacion.IdCliente,
                            "Su reservación ha sido confirmada.");
                    }

                    // Notificar al chofer que tiene un nuevo viaje
                    await NotificacionHelper.CrearNotificacion(
                        _context,
                        viaje.IdChofer,
                        "Se le ha asignado un nuevo viaje.");

                    TempData["Success"] = "Viaje creado correctamente.";

                    return RedirectToAction(nameof(Index));
                }
            }

            ViewData["IdChofer"] = new SelectList(
                _context.Usuarios
                    .Where(u => u.IdRolNavigation.Nombre == "Chofer" && u.Activo == true)
                    .Select(u => new
                    {
                        u.IdUsuario,
                        NombreCompleto = u.Nombre + " " + u.Apellido
                    }),
                "IdUsuario",
                "NombreCompleto",
                viaje.IdChofer);

            ViewData["IdVehiculo"] = new SelectList(
                _context.Vehiculos
                    .Where(v => v.Estado == "Disponible"),
                "IdVehiculo",
                "Placa",
                viaje.IdVehiculo);
            ViewData["IdReservacion"] = new SelectList(_context.Reservaciones, "IdReservacion", "IdReservacion", viaje.IdReservacion);

            return View(viaje);
        }

        // GET: Viajes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var viaje = await _context.Viajes.FindAsync(id);

            if (viaje == null)
            {
                return NotFound();
            }

            ViewData["IdChofer"] = new SelectList(
                _context.Usuarios
                    .Where(u => u.IdRolNavigation.Nombre == "Chofer" && u.Activo == true)
                    .Select(u => new
                    {
                        u.IdUsuario,
                        NombreCompleto = u.Nombre + " " + u.Apellido
                    }),
                "IdUsuario",
                "NombreCompleto",
                viaje.IdChofer);

            ViewData["IdReservacion"] = new SelectList(_context.Reservaciones, "IdReservacion", "IdReservacion", viaje.IdReservacion);

            ViewData["IdVehiculo"] = new SelectList(_context.Vehiculos, "IdVehiculo", "Placa", viaje.IdVehiculo);

            return View(viaje);
        }

        // POST: Viajes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdViaje,IdReservacion,IdVehiculo,IdChofer,FechaSalida,FechaLlegada,Estado")] Viaje viaje)
        {

            if (id != viaje.IdViaje)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Verificar si el chofer ya tiene otro viaje activo
                    bool choferOcupado = await _context.Viajes.AnyAsync(v =>
                        v.IdChofer == viaje.IdChofer &&
                        v.IdViaje != viaje.IdViaje &&
                        (v.Estado == "Programado" || v.Estado == "En Curso"));

                    if (choferOcupado)
                    {
                        ModelState.AddModelError("", "El chofer seleccionado ya tiene un viaje activo.");

                        ViewData["IdChofer"] = new SelectList(
                            _context.Usuarios
                                .Where(u => u.IdRolNavigation.Nombre == "Chofer" && u.Activo == true)
                                .Select(u => new
                                {
                                    u.IdUsuario,
                                    NombreCompleto = u.Nombre + " " + u.Apellido
                                }),
                            "IdUsuario",
                            "NombreCompleto",
                            viaje.IdChofer);

                        ViewData["IdVehiculo"] = new SelectList(
                            _context.Vehiculos.Where(v => v.Estado == "Disponible"),
                            "IdVehiculo",
                            "Placa",
                            viaje.IdVehiculo);

                        ViewData["IdReservacion"] = new SelectList(
                            _context.Reservaciones,
                            "IdReservacion",
                            "IdReservacion",
                            viaje.IdReservacion);

                        return View(viaje);
                    }

                    _context.Update(viaje);

                    if (viaje.Estado == "Finalizado")
                    {
                        var vehiculo = await _context.Vehiculos.FindAsync(viaje.IdVehiculo);

                        if (vehiculo != null)
                        {
                            vehiculo.Estado = "Disponible";
                        }
                    }

                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Viaje actualizado correctamente.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ViajeExists(viaje.IdViaje))
                    {
                        return NotFound();
                    }

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["IdChofer"] = new SelectList(
                _context.Usuarios
                    .Where(u => u.IdRolNavigation.Nombre == "Chofer" && u.Activo == true)
                    .Select(u => new
                    {
                        u.IdUsuario,
                        NombreCompleto = u.Nombre + " " + u.Apellido
                    }),
                "IdUsuario",
                "NombreCompleto",
                viaje.IdChofer);

            ViewData["IdVehiculo"] = new SelectList(
                _context.Vehiculos
                    .Where(v => v.Estado == "Disponible"),
                "IdVehiculo",
                "Placa",
                viaje.IdVehiculo);

            ViewData["IdVehiculo"] = new SelectList(_context.Vehiculos, "IdVehiculo", "Placa", viaje.IdVehiculo);

            return View(viaje);
        }


        // GET: Viajes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var viaje = await _context.Viajes
                .Include(v => v.IdChoferNavigation)
                .Include(v => v.IdReservacionNavigation)
                .Include(v => v.IdVehiculoNavigation)
                .FirstOrDefaultAsync(m => m.IdViaje == id);
            if (viaje == null)
            {
                return NotFound();
            }

            return View(viaje);
        }

        // POST: Viajes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var viaje = await _context.Viajes.FindAsync(id);
            if (viaje != null)
            {
                _context.Viajes.Remove(viaje);
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Viaje eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        private bool ViajeExists(int id)
        {
            return _context.Viajes.Any(e => e.IdViaje == id);
        }
    }
}
