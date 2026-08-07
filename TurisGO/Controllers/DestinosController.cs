using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TurisGO.Data;
using TurisGO.Models;

namespace TurisGO.Controllers
{
    [Authorize(Roles = "Administrador,Empleado")]
    public class DestinosController : Controller
    {
        private readonly TurisGoDbContext _context;
        public DestinosController(TurisGoDbContext context)
        {
            _context = context;
        }
        // GET: Destinos
        public async Task<IActionResult> Index(string buscar)
        {
            var destinos = _context.Destinos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                destinos = destinos.Where(d =>
                    d.Nombre.Contains(buscar));
            }

            ViewBag.Buscar = buscar;

            return View(await destinos.ToListAsync());
        }
        // GET: Destinos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var destino = await _context.Destinos
                .FirstOrDefaultAsync(m => m.IdDestino == id);
            if (destino == null)
            {
                return NotFound();
            }
            return View(destino);
        }
        // GET: Destinos/Create
        public IActionResult Create()
        {
            return View();
        }
        // POST: Destinos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdDestino,Nombre,Provincia,Descripcion,PrecioBase")] Destino destino)
        {
            if (ModelState.IsValid)
            {
                _context.Add(destino);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Destino registrado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            return View(destino);
        }
        // GET: Destinos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var destino = await _context.Destinos.FindAsync(id);
            if (destino == null)
            {
                return NotFound();
            }
            return View(destino);
        }
        // POST: Destinos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdDestino,Nombre,Provincia,Descripcion,PrecioBase")] Destino destino)
        {
            if (id != destino.IdDestino)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(destino);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DestinoExists(destino.IdDestino))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["Success"] = "Destino actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }
            return View(destino);
        }
        // GET: Destinos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var destino = await _context.Destinos
                .FirstOrDefaultAsync(m => m.IdDestino == id);
            if (destino == null)
            {
                return NotFound();
            }

            return View(destino);
        }
        // POST: Destinos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var destino = await _context.Destinos.FindAsync(id);
            if (destino != null)
            {
                _context.Destinos.Remove(destino);
            }
            await _context.SaveChangesAsync();
            TempData["Success"] = "Destino eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }
        private bool DestinoExists(int id)
        {
            return _context.Destinos.Any(e => e.IdDestino == id);
        }
    }
}
