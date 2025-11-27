using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json;
using Obligatorio.LogicaAplicacion.DTOs;
using ObligatorioWebApp.Filters;
using WebAppClienteHttp.Auxiliares;
//using ObligatorioWebApp.Filters;
using WebAppObligatorio.DTOs;
using WebAppObligatorio.Enums;
using WebAppObligatorio.Exceptions;
using WebAppObligatorio.ValueObjects;

namespace ObligatorioWebApp.Controllers
{
    public class UsuarioController : Controller
    {
        public string URLApiLogin { get; set; }
        public string URLUpdatePass { get; set; }
        public string URLObtenerTodosLosUsuarios { get; set; }
        public UsuarioController(IConfiguration config)
        { 
            URLApiLogin= config.GetValue<string>("URLApiLogin");
            URLUpdatePass = config.GetValue<string>("URLUpdatePass");
            URLObtenerTodosLosUsuarios = config.GetValue<string>("URLObtenerTodosLosUsuarios");
        }

        public IActionResult Login(string error)
        {
            if (!String.IsNullOrEmpty(HttpContext.Session.GetString("nombre")))
            {
                return RedirectToAction("Index", "Home");
            }
            ViewBag.Error = error;
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string contrasena)
        {
            UsuarioDTO usuario = null;
            try
            {
                LoginDTO logueado = new LoginDTO();
                logueado.Email = email;
                logueado.Contrasena = contrasena;

                HttpResponseMessage respuesta = AuxiliarClienteHttp.EnviarSolicitud(URLApiLogin, "POST", logueado);

                string body = AuxiliarClienteHttp.ObtenerBody(respuesta);

                if (!respuesta.IsSuccessStatusCode)
                {
                    ViewBag.Error = body; // Mensaje que mande la API
                    return View();
                }

                if (respuesta.IsSuccessStatusCode) 
                {
                    usuario = JsonConvert.DeserializeObject<UsuarioDTO>(body); // Consultar con el profe que hay que instalar 
                }
                else 
                {
                    ViewBag.Mensaje = body; 
                }

                HttpContext.Session.SetString("nombre", usuario.Nombre);
                HttpContext.Session.SetString("rol", usuario.Rol.ToString());
                HttpContext.Session.SetInt32("usuarioId", usuario.Id);
                HttpContext.Session.SetString("token", usuario.Token);
                return RedirectToAction("Index", "Home");
            }catch (UsuarioException ex) {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Usuario");
        }

        [AdministradorFilter]
        public IActionResult UpdatePass()
        {
            string token = HttpContext.Session.GetString("token");
            HttpResponseMessage resp = AuxiliarClienteHttp.EnviarSolicitud(URLObtenerTodosLosUsuarios, "GET", null, token);

            if (!resp.IsSuccessStatusCode)
            {
                ViewBag.Error = "No se pudieron obtener los usuarios.";
                ViewBag.Usuarios = new List<UsuarioDTO>();
                return View();
            }

            string body = AuxiliarClienteHttp.ObtenerBody(resp);
            List<UsuarioDTO> usuarios = JsonConvert.DeserializeObject<List<UsuarioDTO>>(body);

            ViewBag.Usuarios = usuarios;
            return View();
        }

        [HttpPost]
        public IActionResult UpdatePass(int id)
        {
            string token = HttpContext.Session.GetString("token");
            if (id <= 0)
            {
                ViewBag.Error = "Error al actualizar la contrasena";
                return View();
            }

            HttpResponseMessage resp1 = AuxiliarClienteHttp.EnviarSolicitud(URLObtenerTodosLosUsuarios, "GET", null, token);
            string body1 = AuxiliarClienteHttp.ObtenerBody(resp1);
            List<UsuarioDTO> usuarios = JsonConvert.DeserializeObject<List<UsuarioDTO>>(body1);

            ViewBag.Usuarios = usuarios;

            HttpResponseMessage resp = AuxiliarClienteHttp.EnviarSolicitud(URLUpdatePass + "?id=" + id, "PUT", null, token);
            string body = AuxiliarClienteHttp.ObtenerBody(resp);

            if (!resp.IsSuccessStatusCode)
            {
                //TempData["Error"] = body;
                return RedirectToAction("UpdatePass");
            }
            else
            {
                ViewBag.Mensaje = "Contraseña actualizada correctamente.";
            }

            return View();
        }
    }
}
