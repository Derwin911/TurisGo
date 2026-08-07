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
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace TurisGO.Controllers
{
    [Authorize(Roles = "Administrador,Empleado,Cliente")]
    public class ReservacionesController : Controller
    {
        private readonly TurisGoDbContext _context;

        public ReservacionesController(TurisGoDbContext context)
        {
            _context = context;
        }

        // GET: Reservaciones
        public async Task<IActionResult> Index(string buscar)
        {
            var reservaciones = _context.Reservaciones
                .Include(r => r.IdClienteNavigation)
                .Include(r => r.IdDestinoNavigation)
                .AsQueryable();

            // Si es cliente, solo mostrar sus reservaciones
            if (User.IsInRole("Cliente"))
            {
                int idUsuario = int.Parse(User.FindFirst("IdUsuario")!.Value);

                reservaciones = reservaciones.Where(r => r.IdCliente == idUsuario);
            }

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                reservaciones = reservaciones.Where(r =>
                    r.IdClienteNavigation.Nombre.Contains(buscar) ||
                    r.IdClienteNavigation.Apellido.Contains(buscar) ||
                    r.IdDestinoNavigation.Nombre.Contains(buscar));
            }

            ViewBag.Buscar = buscar;

            return View(await reservaciones.ToListAsync());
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
            // Solo Administrador y Empleado pueden escoger el cliente
            if (!User.IsInRole("Cliente"))
            {
                ViewData["IdCliente"] = new SelectList(
                    _context.Usuarios.Where(u => u.IdRolNavigation.Nombre == "Cliente"),
                    "IdUsuario",
                    "Nombre");
            }

            ViewData["IdDestino"] = new SelectList(
                _context.Destinos,
                "IdDestino",
                "Nombre");

            return View();
        }

        // POST: Reservaciones/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
    [Bind("IdReservacion,IdCliente,IdDestino,FechaReserva,FechaViaje,CantidadPasajeros,Estado,Observaciones")]
    Reservacione reservacione)
        {
            // Si el usuario es Cliente, asignar automáticamente su Id
            if (User.IsInRole("Cliente"))
            {
                reservacione.IdCliente = int.Parse(User.FindFirst("IdUsuario")!.Value);

                // Como el IdCliente no viene del formulario, quitamos su validación
                ModelState.Remove("IdCliente");
            }

            if (ModelState.IsValid)
            {
                _context.Reservaciones.Add(reservacione);

                await _context.SaveChangesAsync();
                await NotificacionHelper.CrearNotificacion(
                    _context,
                    reservacione.IdCliente,
                    "Su reservación fue registrada correctamente.");

                TempData["Success"] = "Reservación creada correctamente.";

                return RedirectToAction(nameof(Index));
            }

            // Si hay errores, volver a cargar los combos
            if (!User.IsInRole("Cliente"))
            {
                ViewData["IdCliente"] = new SelectList(
                    _context.Usuarios.Where(u => u.IdRolNavigation.Nombre == "Cliente"),
                    "IdUsuario",
                    "Nombre",
                    reservacione.IdCliente);
            }

            ViewData["IdDestino"] = new SelectList(
                _context.Destinos,
                "IdDestino",
                "Nombre",
                reservacione.IdDestino);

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

            // Si es cliente, validar que la reservación le pertenezca
            if (User.IsInRole("Cliente"))
            {
                int idUsuario = int.Parse(User.FindFirst("IdUsuario")!.Value);

                if (reservacione.IdCliente != idUsuario)
                {
                    return RedirectToAction("AccesoDenegado", "Error");
                }

                // Solo puede editar si está pendiente o en revisión
                if (reservacione.Estado != "Pendiente" &&
                    reservacione.Estado != "En Revision")
                {
                    TempData["Error"] = "Esta reservación ya no puede modificarse.";

                    return RedirectToAction(nameof(Index));
                }
            }

            ViewData["IdCliente"] = new SelectList(
                _context.Usuarios,
                "IdUsuario",
                "Nombre",
                reservacione.IdCliente);

            ViewData["IdDestino"] = new SelectList(
                _context.Destinos,
                "IdDestino",
                "Nombre",
                reservacione.IdDestino);

            return View(reservacione);
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        // POST: Reservaciones/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("IdReservacion,IdCliente,IdDestino,FechaReserva,FechaViaje,CantidadPasajeros,Estado,Observaciones")] Reservacione reservacione)
        {
            if (id != reservacione.IdReservacion)
            {
                return NotFound();
            }

            // Validaciones para clientes
            if (User.IsInRole("Cliente"))
            {
                int idUsuario = int.Parse(User.FindFirst("IdUsuario")!.Value);

                var reservaActual = await _context.Reservaciones
                    .AsNoTracking()
                    .FirstOrDefaultAsync(r => r.IdReservacion == reservacione.IdReservacion);

                if (reservaActual == null)
                {
                    return NotFound();
                }

                if (reservaActual.IdCliente != idUsuario)
                {
                    return RedirectToAction("AccesoDenegado", "Error");
                }

                if (reservaActual.Estado != "Pendiente" &&
                    reservaActual.Estado != "En Revision")
                {
                    TempData["Error"] = "Esta reservación ya no puede modificarse.";

                    return RedirectToAction(nameof(Index));
                }

                // Evitar que el cliente cambie el propietario de la reservación
                reservacione.IdCliente = idUsuario;
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(reservacione);
                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Reservación actualizada correctamente.";

                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ReservacioneExists(reservacione.IdReservacion))
                    {
                        return NotFound();
                    }

                    throw;
                }
            }

            ViewData["IdCliente"] = new SelectList(
                _context.Usuarios,
                "IdUsuario",
                "Nombre",
                reservacione.IdCliente);

            ViewData["IdDestino"] = new SelectList(
                _context.Destinos,
                "IdDestino",
                "Nombre",
                reservacione.IdDestino);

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

            // Si es Cliente, validar que la reservación sea suya
            if (User.IsInRole("Cliente"))
            {
                int idUsuario = int.Parse(User.FindFirst("IdUsuario")!.Value);

                if (reservacione.IdCliente != idUsuario)
                {
                    return RedirectToAction("AccesoDenegado", "Error");
                }

                // Solo puede eliminar si está Pendiente o En Revision
                if (reservacione.Estado != "Pendiente" &&
                    reservacione.Estado != "En Revision")
                {
                    TempData["Error"] = "Esta reservación ya no puede eliminarse.";

                    return RedirectToAction(nameof(Index));
                }
            }

            return View(reservacione);
        }

        // POST: Reservaciones/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var reservacione = await _context.Reservaciones.FindAsync(id);

            if (reservacione == null)
            {
                return NotFound();
            }

            if (User.IsInRole("Cliente"))
            {
                int idUsuario = int.Parse(User.FindFirst("IdUsuario")!.Value);

                // Verificar que sea el dueño
                if (reservacione.IdCliente != idUsuario)
                {
                    return RedirectToAction("AccesoDenegado", "Error");
                }

                // Solo puede eliminar si está Pendiente o En Revision
                if (reservacione.Estado != "Pendiente" &&
                    reservacione.Estado != "En Revision")
                {
                    TempData["Error"] = "Esta reservación ya no puede eliminarse.";

                    return RedirectToAction(nameof(Index));
                }
            }

            _context.Reservaciones.Remove(reservacione);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Reservación eliminada correctamente.";

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> DescargarPdf(int id)
        {
            var reservacion = await _context.Reservaciones
                .Include(r => r.IdClienteNavigation)
                .Include(r => r.IdDestinoNavigation)
                .Include(r => r.Viajes)
                    .ThenInclude(v => v.IdChoferNavigation)
                .Include(r => r.Viajes)
                    .ThenInclude(v => v.IdVehiculoNavigation)
                .FirstOrDefaultAsync(r => r.IdReservacion == id);

            if (reservacion == null)
            {
                return NotFound();
            }

            var pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Header()
                        .Text("🚐 TURISGO")
                        .FontSize(24)
                        .Bold()
                        .FontColor(Colors.Blue.Darken2);

                    page.Content().Column(col =>
                    {
                        col.Spacing(10);

                        col.Item().Text($"Reservación Nº {reservacion.IdReservacion}")
                            .Bold()
                            .FontSize(18);

                        col.Item().Text($"Cliente: {reservacion.IdClienteNavigation.Nombre} {reservacion.IdClienteNavigation.Apellido}");

                        col.Item().Text($"Destino: {reservacion.IdDestinoNavigation.Nombre}");

                        col.Item().Text($"Fecha de Reserva: {reservacion.FechaReserva:dd/MM/yyyy}");

                        col.Item().Text($"Fecha del Viaje: {reservacion.FechaViaje:dd/MM/yyyy}");

                        col.Item().Text($"Cantidad de Pasajeros: {reservacion.CantidadPasajeros}");

                        col.Item().Text($"Estado: {reservacion.Estado}");

                        if (!string.IsNullOrWhiteSpace(reservacion.Observaciones))
                        {
                            col.Item().Text($"Observaciones: {reservacion.Observaciones}");
                        }

                        if (reservacion.Viajes.Any())
                        {
                            var viaje = reservacion.Viajes.First();

                            col.Item().PaddingTop(20);

                            col.Item().Text("Información del Viaje")
                                .Bold()
                                .FontSize(16);

                            col.Item().Text($"Chofer: {viaje.IdChoferNavigation.Nombre} {viaje.IdChoferNavigation.Apellido}");

                            col.Item().Text($"Vehículo: {viaje.IdVehiculoNavigation.Marca} {viaje.IdVehiculoNavigation.Modelo}");

                            col.Item().Text($"Placa: {viaje.IdVehiculoNavigation.Placa}");

                            col.Item().Text($"Salida: {viaje.FechaSalida:dd/MM/yyyy HH:mm}");

                            if (viaje.FechaLlegada.HasValue)
                            {
                                col.Item().Text($"Llegada: {viaje.FechaLlegada:dd/MM/yyyy HH:mm}");
                            }
                        }
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text("Gracias por elegir TurisGO")
                        .Italic();
                });
            }).GeneratePdf();

            return File(pdf, "application/pdf", $"Reservacion_{id}.pdf");
        }
        private bool ReservacioneExists(int id)
        {
            return _context.Reservaciones.Any(e => e.IdReservacion == id);
        }
    }
}
