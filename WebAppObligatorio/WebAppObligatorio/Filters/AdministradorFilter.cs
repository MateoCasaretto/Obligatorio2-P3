using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ObligatorioWebApp.Filters
{
    public class AdministradorFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            string rol = context.HttpContext.Session.GetString("rol");
            if (rol != "Administrador")
            {
                context.Result = new RedirectToActionResult("Index", "Home", new { error = "No tiene permisos para acceder" });
            }
            base.OnActionExecuting(context);
        }
    }
}
