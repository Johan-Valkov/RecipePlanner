using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace RecipePlanner.Helpers;

public class AdminOnlyAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var session = context.HttpContext.Session;
        if (!session.IsAdmin())
        {
            var returnUrl = context.HttpContext.Request.Path
                          + context.HttpContext.Request.QueryString;
            context.Result = new RedirectToActionResult(
                "Login", "Admin",
                new { returnUrl });
        }
        base.OnActionExecuting(context);
    }
}