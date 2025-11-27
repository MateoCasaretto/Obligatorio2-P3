using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Obligatorio.Exceptions;
using Obligatorio.LogicaAplicacion.CasoDeUso.GastoCU;
using Obligatorio.LogicaAplicacion.DTOs;
using Obligatorio.LogicaAplicacion.InterfacesCU.GastoCU;
using Obligatorio.LogicaAplicacion.InterfacesCU.RegistroCU;
using Obligatorio.RepositoryInterfaces;
using ObligatorioWebApp.Filters;

namespace ObligatorioWebApp.Controllers
{
    [LogueadoFilter]
    [AdministradorFilter]
    public class GastoController : Controller
    {

            private IVerTodosLosGastos _VerTodosLosGastosCU;
            private IAltaGasto _AltaGastoCU;
            private IObtenerGastoPorId _ObtenerGastoPorIdCU;
            private IEliminarGasto _ElminarCastoCU;
            private IEditarGasto _editarGastoCU;


        private IAltaRegistroCU _altaRegistro;//DISTINTO

        public GastoController(IVerTodosLosGastos VerTodosLosGastosCU, 
                               IAltaGasto altaGastoCU,
                               IObtenerGastoPorId obtenerGastoPorIdCU,
                               IEliminarGasto elminarCastoCU,
                               IEditarGasto editarGastoCU,
                               IAltaRegistroCU altaRegistro)//DISTINTO
        {
            _VerTodosLosGastosCU = VerTodosLosGastosCU;
            _AltaGastoCU = altaGastoCU;
            _ObtenerGastoPorIdCU = obtenerGastoPorIdCU;
            _ElminarCastoCU = elminarCastoCU;
            _editarGastoCU = editarGastoCU;
            _altaRegistro = altaRegistro;//DISTINTO
        }


        //********************************GET ALL**********************************//
        public ActionResult Index()
        {
            return View(_VerTodosLosGastosCU.VerTodosLosGastos());
        }
        //********************************GET ALL**********************************//


        //********************************DETAILS (GETBYID)**********************************//
        public ActionResult Details(int id)
        {
            return View(_ObtenerGastoPorIdCU.ObtenerGastoPorId(id));
        }
        //********************************DETAILS (GETBYID)**********************************//

        //********************************CREATE**********************************//
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(GastoDTO nuevoGasto)
        {
            try
            {
                _AltaGastoCU.AltaGasto(nuevoGasto);
                RegistroDTO registro = new RegistroDTO
                {
                    Accion = "Alta de gasto",
                    Fecha = DateTime.Now,
                    UsuarioId = HttpContext.Session.GetInt32("usuarioId") ?? 0,
                    GastoId = nuevoGasto.Id
                };
                _altaRegistro.AltaRegistro(registro);
                return RedirectToAction(nameof(Index));
            }
            catch (GastoException ex)
            {
                ViewBag.Error = ex.Message;
                return View(nuevoGasto);
            }
        }

        //********************************CREATE**********************************//

        // GET: GastoController/Edit/5
        public ActionResult Edit(int id)
        {
            try
            {
                return View(_ObtenerGastoPorIdCU.ObtenerGastoPorId(id));
            }
            catch (Exception ex)
            {
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: GastoController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(GastoDTO gastoDTO)
        {
            try
            {
                _editarGastoCU.EditarGasto(gastoDTO);

                RegistroDTO registro = new RegistroDTO
                {
                    Accion = "Edicion de gasto",
                    Fecha = DateTime.Now,
                    UsuarioId = HttpContext.Session.GetInt32("usuarioId") ?? 0
                };

                _altaRegistro.AltaRegistro(registro);

                return RedirectToAction(nameof(Index));
            }
            catch(GastoException ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        //********************************REMOVE**********************************//
        public ActionResult Delete(int id)
        {
            try
            {
                return View(_ObtenerGastoPorIdCU.ObtenerGastoPorId(id));
            }
            catch (Exception e)
            {
                return RedirectToAction(nameof(Index));
            }
        }
        

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                _ElminarCastoCU.EliminarGasto(id);

                RegistroDTO registro = new RegistroDTO
                {
                    Accion = "Eliminacion de gasto",
                    Fecha = DateTime.Now,
                    UsuarioId = HttpContext.Session.GetInt32("usuarioId") ?? 0
                };

                _altaRegistro.AltaRegistro(registro);

                return RedirectToAction(nameof(Index));
            }
            catch(GastoException ex)
            {
                ViewBag.Error = ex.Message;
                GastoDTO gasto = _ObtenerGastoPorIdCU.ObtenerGastoPorId(id);
                return View(gasto);
            }
        }
        //********************************REMOVE**********************************//
    }
}
