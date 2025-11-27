using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Obligatorio.LogicaAplicacion.CasoDeUso.GastoCU;
using Obligatorio.LogicaAplicacion.DTOs;
using Obligatorio.LogicaAplicacion.InterfacesCU.GastoCU;
using Obligatorio.LogicaAplicacion.InterfacesCU.PagoCu;
using Obligatorio.LogicaAplicacion.InterfacesCU.RegistroCU;
using ObligatorioWebApp.Filters;
using Obligatorio.Exceptions;
namespace ObligatorioWebApp.Controllers
{
    [LogueadoFilter]

    public class PagoController : Controller
    {
        private IVerTodosLosGastos _verTodosLosGastos;

        private IAddUnico _addUnico;
        private IVerTodosLosPagos _verTodosLosPagos;
        private IAddRecurrente _addRecurrente;
        private IObtenerPagosEntreFechas _obtenerPagosEntreFechas;
        private IObtenerUsuariosPorMontoDado _obtenerUsuariosPorMonto;
        private IObtenerPagoPorId _obtenerPagoPorId;

        public PagoController(
            IAddUnico addUnico,
            IVerTodosLosPagos verTodosLosPagos, 
            IVerTodosLosGastos verTodosLosGastos, 
            IAddRecurrente addRecurrente, 
            IObtenerPagosEntreFechas obtenerPagosEntreFechas, 
            IObtenerUsuariosPorMontoDado obtenerUsuariosPorMonto,
            IObtenerPagoPorId obtenerPagoPorId)
        {
            _addUnico = addUnico;
            _verTodosLosPagos = verTodosLosPagos;
            _verTodosLosGastos = verTodosLosGastos;
            _addRecurrente = addRecurrente;
            _obtenerPagosEntreFechas = obtenerPagosEntreFechas;
            _obtenerUsuariosPorMonto = obtenerUsuariosPorMonto;
            _obtenerPagoPorId = obtenerPagoPorId;
        }

        // GET: PagoController
        public ActionResult Index()
        {
            return View(_verTodosLosPagos.VerTodosLosPagos());
        }

        // GET: PagoController/Details/5
        public ActionResult Details(int id)
        {
            return View(_obtenerPagoPorId.ObtenerPagoPorId(id));
        }

        // GET: PagoController/Create
        public ActionResult CreateUnico()
        {
            ViewBag.Gastos = _verTodosLosGastos.VerTodosLosGastos();
            return View();
        }

        // POST: PagoController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]

        public ActionResult CreateUnico(PagoDTO nuevoPago)
        {
            try
            {
                ViewBag.Gastos = _verTodosLosGastos.VerTodosLosGastos();
                nuevoPago.usuarioId = HttpContext.Session.GetInt32("usuarioId") ?? 0;
                _addUnico.AlataPagoUnico(nuevoPago);

                return RedirectToAction(nameof(Index));
            }
            catch (PagoException ex)
            {
                ViewBag.Error = ex.Message;
                return View(nuevoPago);
            }
            catch (Exception)
            {
                ViewBag.Error = "Ocurrió un error inesperado al crear el pago.";
                return View(nuevoPago);
            }
        }

        // GET: PagoController/Create
        public ActionResult CreateRecurrente()
        {
            ViewBag.Gastos = _verTodosLosGastos.VerTodosLosGastos();
            return View();
        }

        // POST: PagoController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateRecurrente(PagoDTO nuevoPago)
        {
            try
            {
                ViewBag.Gastos = _verTodosLosGastos.VerTodosLosGastos();
                nuevoPago.usuarioId = HttpContext.Session.GetInt32("usuarioId") ?? 0;
                _addRecurrente.AltaPagoRecurrente(nuevoPago);
                return RedirectToAction(nameof(Index));
            }
            catch (PagoException ex)
            {
                ViewBag.Error = ex.Message;
                return View(nuevoPago);
            }
            catch (Exception)
            {
                ViewBag.Error = "Ocurrió un error inesperado al crear el pago.";
                return View(nuevoPago);
            }
        }


        // GET: PagoController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: PagoController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: PagoController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: PagoController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        [GerenteFilter]
        public ActionResult VerPagosEntreFechas()
        {
            return View(new List<PagoDTO>()); 
        }

        [HttpPost]
        public ActionResult VerPagosEntreFechas(int mes, int anio)
        {
            try
            {
                if (mes < 0 || anio < 0)
                {
                    throw new PagoException("Debes ingresar un mes y anio");
                }
                List<PagoDTO> pagos = _obtenerPagosEntreFechas.ObtenerPagosEntreFechas(mes, anio);
                return View(pagos);
            } catch (PagoException ex)
            {
                ViewBag.Error = ex.Message;
                return View(new List<PagoDTO>());
            }
            
        }

        [GerenteFilter]
        public ActionResult ObtenerUsuariosPorMontoDado()
        {
            return View(new List<UsuarioDTO>());
        }

        [HttpPost]
        public ActionResult ObtenerUsuariosPorMontoDado(int monto)
        {
            try
            {
                if(monto < 0)
                {
                    throw new PagoException("Monto debe ser 0 o mayor a 0");
                }
                List<UsuarioDTO> usuarios = _obtenerUsuariosPorMonto.ObtenerUsuariosPorMontoDado(monto);
                return View(usuarios);
            }catch(PagoException ex)
            {
                ViewBag.Error = ex.Message;
                return View(new List<UsuarioDTO>());
            }
            
        }
    }
}
