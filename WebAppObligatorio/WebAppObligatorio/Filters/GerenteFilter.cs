using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ObligatorioWebApp.Filters
{
    public class GerenteFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            string rol = context.HttpContext.Session.GetString("rol");
            if (rol != "Gerente")
            {
                context.Result = new RedirectToActionResult("Index", "Home", new { error = "No tiene permisos para acceder" });
            }
            base.OnActionExecuting(context);
        }
    }
}
