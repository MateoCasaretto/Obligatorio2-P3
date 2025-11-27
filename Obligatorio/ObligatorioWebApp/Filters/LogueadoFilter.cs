using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Obligatorio.Exceptions;

namespace ObligatorioWebApp.Filters
{
    public class LogueadoFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            string logueado = context.HttpContext.Session.GetString("nombre");
            if (string.IsNullOrWhiteSpace(logueado))
            {
                context.Result = new RedirectToActionResult("Login", "Usuario", new { error = "Debe iniciar sesion"});
            }
            base.OnActionExecuting(context);
        }
    }
}
