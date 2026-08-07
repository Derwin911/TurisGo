using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TurisGO.Data;

namespace TurisGO.Controllers
{
    [Authorize]
    public class NotificacionesController : Controller
    {
        private readonly TurisGoDbContext _context;

        public NotificacionesController(TurisGoDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            int idUsuario = int.Parse(User.FindFirst("IdUsuario")!.Value);

            var notificaciones = await _context.Notificaciones
                .Where(n => n.IdUsuario == idUsuario)
                .OrderByDescending(n => n.Fecha)
                .ToListAsync();

            // Marcar todas como leídas
            foreach (var item in notificaciones)
            {
                item.Leida = true;
            }

            await _context.SaveChangesAsync();

            return View(notificaciones);
        }
    }
}