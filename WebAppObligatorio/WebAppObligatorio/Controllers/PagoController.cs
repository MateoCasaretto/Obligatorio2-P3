using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ObligatorioWebApp.Filters;
using WebAppClienteHttp.Auxiliares;
using WebAppObligatorio.DTOs;
using WebAppObligatorio.Exceptions;

namespace WebAppObligatorio.Controllers
{
    [LogueadoFilter]
    public class PagoController : Controller
    {
        public string URLObtenerPagosPorUsuario { get; set; }
        public string URLAltaPago {  get; set; }
        public string URLObtenerGastos {  get; set; }

        public PagoController(IConfiguration config)
        {
            URLObtenerPagosPorUsuario = config.GetValue<string>("URLObtenerPagosPorUsuario");
            URLAltaPago = config.GetValue<string>("URLDarDeAltaPago");
            URLObtenerGastos = config.GetValue<string>("URLObtenerGastos");
        }

        [EmpleadoOGerenteFilter]
        public IActionResult ObtenerPagoPorUsuario()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ObtenerPagoPorUsuarioPost()
        {
            List<PagoDTO> pagos = new List<PagoDTO>();
            int? idUsuario = HttpContext.Session.GetInt32("usuarioId");
            string token = HttpContext.Session.GetString("token");
            HttpResponseMessage resp = AuxiliarClienteHttp.EnviarSolicitud(URLObtenerPagosPorUsuario + "?id=" + idUsuario , "GET", null, token);
            

            if (!resp.IsSuccessStatusCode)
            {
                ViewBag.Error = "Error al obtener los pagos del usuario.";
                return View("ObtenerPagoPorUsuario");
            }

            string body = AuxiliarClienteHttp.ObtenerBody(resp);

            pagos = JsonConvert.DeserializeObject<List<PagoDTO>>(body);

            return View("ObtenerPagoPorUsuario",pagos);
        }

        public IActionResult CreateUnico()
        {
            string token = HttpContext.Session.GetString("token");
            HttpResponseMessage resp = AuxiliarClienteHttp.EnviarSolicitud(URLObtenerGastos, "GET", null, token);

            if (!resp.IsSuccessStatusCode)
            {
                ViewBag.Error = "No se pudieron obtener los gastos.";
                ViewBag.Gastos = new List<GastoDTO>(); 
                return View();
            }

            string body = AuxiliarClienteHttp.ObtenerBody(resp);
            List<GastoDTO> gastos = JsonConvert.DeserializeObject<List<GastoDTO>>(body);

            ViewBag.Gastos = gastos;
            return View();
        }

        [HttpPost]
        public IActionResult CreateUnico(PagoDTO pago)
        {
            string token = HttpContext.Session.GetString("token");
            if (pago == null)
            {
                ViewBag.Error = "Debe completar los datos del pago";
                return View();
            }

            try
            {
                int? idUsuario = HttpContext.Session.GetInt32("usuarioId");
                if (idUsuario == null)
                {
                    ViewBag.Error = "No se pudo obtener el usuario de la sesión.";
                    return View();
                }
                pago.usuarioId = idUsuario.Value;

                HttpResponseMessage respGastos = AuxiliarClienteHttp.EnviarSolicitud(URLObtenerGastos, "GET", null, token);
                List<GastoDTO> gastos = new List<GastoDTO>();
                if (respGastos.IsSuccessStatusCode)
                {
                    string bodyGastos = AuxiliarClienteHttp.ObtenerBody(respGastos);
                    gastos = JsonConvert.DeserializeObject<List<GastoDTO>>(bodyGastos);
                }
                ViewBag.Gastos = gastos; //Volvemos a pasar los gastos despues del POST

                HttpResponseMessage resp = AuxiliarClienteHttp.EnviarSolicitud(URLAltaPago, "POST", pago, token);

                if (!resp.IsSuccessStatusCode)
                {
                    ViewBag.Error = "Error al crear el pago: ";
                    return View();
                }

                string body = AuxiliarClienteHttp.ObtenerBody(resp);
                PagoDTO pagoCreado = JsonConvert.DeserializeObject<PagoDTO>(body);
                ViewBag.Mensaje = $"Pago creado correctamente.";
                return View();
            }
            catch (PagoException ex)
            {
                ViewBag.Error = ex.Message;
                ViewBag.Gastos = new List<GastoDTO>();//para que no explote nada
                return View();
            }
        }

        public IActionResult CreateRecurrente()
        {
            string token = HttpContext.Session.GetString("token");
            HttpResponseMessage resp = AuxiliarClienteHttp.EnviarSolicitud(URLObtenerGastos, "GET", null, token);

            if (!resp.IsSuccessStatusCode)
            {
                ViewBag.Error = "No se pudieron obtener los gastos.";
                ViewBag.Gastos = new List<GastoDTO>();
                return View();
            }

            string body = AuxiliarClienteHttp.ObtenerBody(resp);
            List<GastoDTO> gastos = JsonConvert.DeserializeObject<List<GastoDTO>>(body);

            ViewBag.Gastos = gastos;
            return View();
        }

        [HttpPost]
        public IActionResult CreateRecurrente(PagoDTO pago)
        {
            string token = HttpContext.Session.GetString("token");
            if (pago == null)
            {
                ViewBag.Error = "Debe completar los datos del pago";
                return View();
            }

            try
            {
                int? idUsuario = HttpContext.Session.GetInt32("usuarioId");
                if (idUsuario == null)
                {
                    ViewBag.Error = "No se pudo obtener el usuario de la sesión.";
                    return View();
                }
                pago.usuarioId = idUsuario.Value;

                HttpResponseMessage respGastos = AuxiliarClienteHttp.EnviarSolicitud(URLObtenerGastos, "GET", null, token);
                List<GastoDTO> gastos = new List<GastoDTO>();
                if (respGastos.IsSuccessStatusCode)
                {
                    string bodyGastos = AuxiliarClienteHttp.ObtenerBody(respGastos);
                    gastos = JsonConvert.DeserializeObject<List<GastoDTO>>(bodyGastos);
                }
                ViewBag.Gastos = gastos; //Volvemos a pasar los gastos despues del POST

                HttpResponseMessage resp = AuxiliarClienteHttp.EnviarSolicitud(URLAltaPago, "POST", pago, token);

                if (!resp.IsSuccessStatusCode)
                {
                    ViewBag.Error = "Error al crear el pago: ";
                    return View();
                }

                string body = AuxiliarClienteHttp.ObtenerBody(resp);
                PagoDTO pagoCreado = JsonConvert.DeserializeObject<PagoDTO>(body);
                ViewBag.Mensaje = $"Pago creado correctamente.";
                return View();
            }
            catch (PagoException ex)
            {
                ViewBag.Error = ex.Message;
                ViewBag.Gastos = new List<GastoDTO>();//para que no explote nada
                return View();
            }
        }
    }
}
