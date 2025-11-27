using Microsoft.AspNetCore.Mvc;
using ObligatorioWebApp.Filters;
using System.Diagnostics;
using WebAppObligatorio.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebAppObligatorio.Controllers
{
    [LogueadoFilter]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index(string error)
        {
            ViewBag.Error = error;
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
