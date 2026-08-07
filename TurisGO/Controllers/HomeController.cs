using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TurisGO.Data;
using TurisGO.Models;
using TurisGO.ViewModels;

namespace TurisGO.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly TurisGoDbContext _context;

        public HomeController(
            ILogger<HomeController> logger,
            TurisGoDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            DashboardViewModel vm = new DashboardViewModel();

            vm.TotalUsuarios = _context.Usuarios.Count();

            vm.TotalVehiculos = _context.Vehiculos.Count();

            vm.TotalDestinos = _context.Destinos.Count();

            vm.TotalReservaciones = _context.Reservaciones.Count();

            vm.TotalViajes = _context.Viajes.Count();

            vm.ReservacionesPendientes = _context.Reservaciones
                .Count(r => r.Estado == "Pendiente");

            vm.ReservacionesConfirmadas = _context.Reservaciones
                .Count(r => r.Estado == "Confirmada");

            vm.ReservacionesCanceladas = _context.Reservaciones
                .Count(r => r.Estado == "Cancelada");

            vm.VehiculosDisponibles = _context.Vehiculos
                .Count(v => v.Estado == "Disponible");

            vm.ViajesActivos = _context.Viajes
                .Count(v => v.Estado == "Programado" || v.Estado == "En Curso");

            return View(vm);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }

}