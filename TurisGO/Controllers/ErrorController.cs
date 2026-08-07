using Microsoft.AspNetCore.Mvc;

namespace TurisGO.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult AccesoDenegado()
        {
            return View();
        }
    }
}
