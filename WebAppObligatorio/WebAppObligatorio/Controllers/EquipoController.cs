using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ObligatorioWebApp.Filters;
using System;
using WebAppClienteHttp.Auxiliares;
using WebAppObligatorio.DTOs;

namespace WebAppObligatorio.Controllers
{
    [LogueadoFilter]
    [GerenteFilter]
    public class EquipoController : Controller
    {
        public string URLObtenerEquipoPorMonto { get; set; }
        public EquipoController(IConfiguration config)
        {
            URLObtenerEquipoPorMonto = config.GetValue<string>("URLObtenerEquiposPorMonto");
        }
        public IActionResult ObtenerEquiposPorMonto()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ObtenerEquiposPorMonto(int monto)
        {
            string token = HttpContext.Session.GetString("token");
            List<EquipoDTO> equipos = new List<EquipoDTO>();
            HttpResponseMessage resp = AuxiliarClienteHttp.EnviarSolicitud(URLObtenerEquipoPorMonto + "?monto=" + monto, "GET", null, token);

            if (!resp.IsSuccessStatusCode)
            {
                ViewBag.Error = "Error al obtener los equipos.";
                return View();
            }

            string body = AuxiliarClienteHttp.ObtenerBody(resp);

            equipos = JsonConvert.DeserializeObject< List<EquipoDTO>>(body);

            return View(equipos);
        }
    }
}
