using Microsoft.AspNetCore.Mvc;
using Obligatorio.Enums;
using ObligatorioWebApp.Filters;

namespace ObligatorioWebApp.Controllers
{
   [LogueadoFilter]
    public class HomeController : Controller
    {
            public IActionResult Index(string error)
            {
                ViewBag.Error = error;
                return View();
            }
    }
}
