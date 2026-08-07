using TurisGO.Data;
using TurisGO.Models;

namespace TurisGO.Helpers
{
    public static class NotificacionHelper
    {
        public static async Task CrearNotificacion(
            TurisGoDbContext context,
            int idUsuario,
            string mensaje)
        {
            var notificacion = new Notificacione
            {
                IdUsuario = idUsuario,
                Mensaje = mensaje,
                Fecha = DateTime.Now,
                Leida = false
            };

            context.Notificaciones.Add(notificacion);

            await context.SaveChangesAsync();
        }
    }
}