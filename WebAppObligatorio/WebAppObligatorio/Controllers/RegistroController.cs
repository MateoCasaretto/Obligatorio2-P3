using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using ObligatorioWebApp.Filters;
using WebAppClienteHttp.Auxiliares;
using WebAppObligatorio.DTOs;

namespace WebAppObligatorio.Controllers
{
    [LogueadoFilter]
    [AdministradorFilter]
    public class RegistroController : Controller
    {
        public string URLObtenerAuditoriaPorGasto {  get; set; }
        public string URLObtenerGastos { get; set; }
        public RegistroController(IConfiguration config)
        {
            URLObtenerAuditoriaPorGasto = config.GetValue<string>("URLObtenerAuditoriaPorGasto");
            URLObtenerGastos = config.GetValue<string>("URLObtenerGastos");
        }
        public IActionResult ObtenerAuditoriaDeGasto()
        {
            string token = HttpContext.Session.GetString("token");
            HttpResponseMessage resp = AuxiliarClienteHttp.EnviarSolicitud(URLObtenerGastos, "GET", null, token);

            if (!resp.IsSuccessStatusCode)
            {
                ViewBag.Error = "Error al obtener la lista de gastos.";
                return View( new List<GastoDTO>());
            }

            string body = AuxiliarClienteHttp.ObtenerBody(resp);
            List<GastoDTO> gastos = JsonConvert.DeserializeObject<List<GastoDTO>>(body);

            return View(gastos);
        }

        [HttpPost]
        public IActionResult ObtenerAuditoriaDeGasto(int id)
        {
            string token = HttpContext.Session.GetString("token");
            HttpResponseMessage respGastos = AuxiliarClienteHttp.EnviarSolicitud(URLObtenerGastos, "GET", null, token);//ME TRAIGO DE NUEVO LOS GASTOS PORQUE SINO EXPLOTA
            string bodyG = AuxiliarClienteHttp.ObtenerBody(respGastos);
            List<GastoDTO> gastos = JsonConvert.DeserializeObject<List<GastoDTO>>(bodyG);

            HttpResponseMessage resp = AuxiliarClienteHttp.EnviarSolicitud(URLObtenerAuditoriaPorGasto + "?id=" + id, "GET", null, token);

            if (!resp.IsSuccessStatusCode)
            {
                ViewBag.Error = "Error al obtener los registros de auditoria.";
                return View(gastos);
            }

            string body = AuxiliarClienteHttp.ObtenerBody(resp);
            List<RegistroDTO> registros = JsonConvert.DeserializeObject<List<RegistroDTO>>(body);

            ViewBag.Auditoria = registros;

            registros = JsonConvert.DeserializeObject<List<RegistroDTO>>(body);
            return View(gastos);
        }
    }
}
