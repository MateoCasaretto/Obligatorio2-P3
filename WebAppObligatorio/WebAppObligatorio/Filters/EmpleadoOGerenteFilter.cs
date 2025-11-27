using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ObligatorioWebApp.Filters
{
    public class EmpleadoOGerenteFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            string rol = context.HttpContext.Session.GetString("rol");
            Console.WriteLine($"ROL EN SESION: '{rol}'");

            if (rol != "Gerente" && rol != "Empleado")
            {
                context.Result = new RedirectToActionResult("Index", "Home", new { error = "No tiene permisos para acceder" });
            }

            base.OnActionExecuting(context);
        }
    }
}
