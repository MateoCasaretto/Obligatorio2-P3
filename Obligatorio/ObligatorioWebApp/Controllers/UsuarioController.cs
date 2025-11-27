using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Obligatorio.Enums;
using Obligatorio.Exceptions;
using Obligatorio.LogicaAplicacion.DTOs;
using Obligatorio.LogicaAplicacion.InterfacesCU.UsuarioCU;
using Obligatorio.ValueObjects;
using ObligatorioWebApp.Filters;

namespace ObligatorioWebApp.Controllers
{
    public class UsuarioController : Controller
    {

        private ILoginUsuario _LoginUsuarioCu;
        private IAaltaUsuario _AaltaUsuarioCu;

        public UsuarioController(ILoginUsuario loginUsuarioCu, IAaltaUsuario altaUsuarioCu)
        {
            _LoginUsuarioCu = loginUsuarioCu;
            _AaltaUsuarioCu = altaUsuarioCu;
        }

        //public ActionResult Index()
        //{
        //    return View();
        //}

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
            try
            {
                UsuarioDTO logueado = this._LoginUsuarioCu.Login(email, contrasena);

                if(logueado == null)
                {
                    ViewBag.Error = "Usuario o constrasena incorrectos";
                    return View();
                }
                HttpContext.Session.SetString("nombre", logueado.Nombre);
                HttpContext.Session.SetString("rol", logueado.Rol.ToString());//Hacemos un ToString para tener el Rol en string
                HttpContext.Session.SetInt32("usuarioId", logueado.Id);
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


        //[GerenteFilter, AdministradorFilter]
        [GerenteOAdministradorFilter]
        public ActionResult CreateUsuario()
        {
            return View();
        }

        // POST: UsuarioController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateUsuario(UsuarioDTO usuarioDto)
        {
            try
            {
                _AaltaUsuarioCu.AltaUsuario(usuarioDto);
                return RedirectToAction("Index", "Home");
            }
            catch (UsuarioException ex)
            {
                ViewBag.Error = ex.Message;
                return View(usuarioDto);
            }
        }

        //// GET: UsuarioController/Edit/5
        //public ActionResult Edit(int id)
        //{
        //    return View();
        //}

        //// POST: UsuarioController/Edit/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Edit(int id, IFormCollection collection)
        //{
        //    try
        //    {
        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch
        //    {
        //        return View();
        //    }
        //}

        //// GET: UsuarioController/Delete/5
        //public ActionResult Delete(int id)
        //{
        //    return View();
        //}

        //// POST: UsuarioController/Delete/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Delete(int id, IFormCollection collection)
        //{
        //    try
        //    {
        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch
        //    {
        //        return View();
        //    }
        //}
    }
}
