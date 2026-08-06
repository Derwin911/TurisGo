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
            DashboardViewModel dashboard = new DashboardViewModel
            {
                TotalUsuarios = _context.Usuarios.Count(),
                TotalVehiculos = _context.Vehiculos.Count(),
                TotalDestinos = _context.Destinos.Count(),
                TotalReservaciones = _context.Reservaciones.Count(),
                TotalViajes = _context.Viajes.Count()
            };

            return View(dashboard);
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