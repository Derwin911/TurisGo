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
    public class ReservacionesController : Controller
    {
        private readonly TurisGoDbContext _context;

        public ReservacionesController(TurisGoDbContext context)
        {
            _context = context;
        }

        // GET: Reservaciones
        public async Task<IActionResult> Index()
        {
            var turisGoDbContext = _context.Reservaciones.Include(r => r.IdClienteNavigation).Include(r => r.IdDestinoNavigation);
            return View(await turisGoDbContext.ToListAsync());
        }

        // GET: Reservaciones/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservacione = await _context.Reservaciones
                .Include(r => r.IdClienteNavigation)
                .Include(r => r.IdDestinoNavigation)
                .FirstOrDefaultAsync(m => m.IdReservacion == id);
            if (reservacione == null)
            {
                return NotFound();
            }

            return View(reservacione);
        }

        // GET: Reservaciones/Create
        public IActionResult Create()
        {
            ViewData["IdCliente"] = new SelectList(_context.Usuarios, "IdUsuario", "Nombre");
            ViewData["IdDestino"] = new SelectList(_context.Destinos, "IdDestino", "Nombre");
            return View();
        }

        // POST: Reservaciones/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdReservacion,IdCliente,IdDestino,FechaReserva,FechaViaje,CantidadPasajeros,Estado,Observaciones")] Reservacione reservacione)
        {
            if (ModelState.IsValid)
            {
                _context.Add(reservacione);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdCliente"] = new SelectList(_context.Usuarios, "IdUsuario", "Nombre", reservacione.IdCliente);
            ViewData["IdDestino"] = new SelectList(_context.Destinos, "IdDestino", "Nombre", reservacione.IdDestino);
            return View(reservacione);
        }

        // GET: Reservaciones/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var reservacione = await _context.Reservaciones.FindAsync(id);
            if (reservacione == null)
            {
                return NotFound();
            }
            ViewData["IdCliente"] = new SelectList(_context.Usuarios, "IdUsuario", "Nombre", reservacione.IdCliente);
            ViewData["IdDestino"] = new SelectList(_context.Destinos, "IdDestino", "Nombre", reservacione.IdDestino);
            return View(reservacione);
        }

        // POST: Reservaciones/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdReservacion,IdCliente,IdDestino,FechaReserva,FechaViaje,CantidadPasajeros,Estado,Observaciones")] Reservacione reservacione)
        {
            if (id != reservacione.IdReservacion)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(reservacione);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReservacioneExists(reservacione.IdReservacion))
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
            ViewData["IdCliente"] = new SelectList(_context.Usuarios, "IdUsuario", "Nombre", reservacione.IdCliente);
            ViewData["IdDestino"] = new SelectList(_context.Destinos, "IdDestino", "Nombre", reservacione.IdDestino);
            return View(reservacione);
        }

        // GET: Reservaciones/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var reservacione = await _context.Reservaciones
                .Include(r => r.IdClienteNavigation)
                .Include(r => r.IdDestinoNavigation)
                .FirstOrDefaultAsync(m => m.IdReservacion == id);
            if (reservacione == null)
            {
                return NotFound();
            }

            return View(reservacione);
        }

        // POST: Reservaciones/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reservacione = await _context.Reservaciones.FindAsync(id);
            if (reservacione != null)
            {
                _context.Reservaciones.Remove(reservacione);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ReservacioneExists(int id)
        {
            return _context.Reservaciones.Any(e => e.IdReservacion == id);
        }
    }
}
