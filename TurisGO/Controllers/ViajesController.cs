using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TurisGO.Data;
using TurisGO.Models;

namespace TurisGO.Controllers
{
    public class ViajesController : Controller
    {
        private readonly TurisGoDbContext _context;

        public ViajesController(TurisGoDbContext context)
        {
            _context = context;
        }

        // GET: Viajes
        public async Task<IActionResult> Index()
        {
            var turisGoDbContext = _context.Viajes.Include(v => v.IdChoferNavigation).Include(v => v.IdReservacionNavigation).Include(v => v.IdVehiculoNavigation);
            return View(await turisGoDbContext.ToListAsync());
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
        public IActionResult Create()
        {
            ViewData["IdChofer"] = new SelectList(_context.Usuarios, "IdUsuario", "Nombre");
            ViewData["IdReservacion"] = new SelectList(_context.Reservaciones, "IdReservacion", "IdReservacion");
            ViewData["IdVehiculo"] = new SelectList(_context.Vehiculos, "IdVehiculo", "Placa");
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
                _context.Add(viaje);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdChofer"] = new SelectList(_context.Usuarios, "IdUsuario", "Nombre", viaje.IdChofer);
            ViewData["IdReservacion"] = new SelectList(_context.Reservaciones, "IdReservacion", "IdReservacion", viaje.IdReservacion);
            ViewData["IdVehiculo"] = new SelectList(_context.Vehiculos, "IdVehiculo", "Placa", viaje.IdVehiculo);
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
            ViewData["IdChofer"] = new SelectList(_context.Usuarios, "IdUsuario", "Nombre", viaje.IdChofer);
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
                    _context.Update(viaje);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ViajeExists(viaje.IdViaje))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdChofer"] = new SelectList(_context.Usuarios, "IdUsuario", "Nombre", viaje.IdChofer);
            ViewData["IdReservacion"] = new SelectList(_context.Reservaciones, "IdReservacion", "IdReservacion", viaje.IdReservacion);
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
            return RedirectToAction(nameof(Index));
        }

        private bool ViajeExists(int id)
        {
            return _context.Viajes.Any(e => e.IdViaje == id);
        }
    }
}
