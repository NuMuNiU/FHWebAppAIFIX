using System;
using System.Web.Mvc;
using System.Web.Routing;

namespace HRMApp
{
    public class ForcePasswordChangeAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var session = filterContext.HttpContext.Session;
            if (session != null && (session["MustChange"] as string) == "Y")
            {
                string c = (filterContext.RouteData.Values["controller"] ?? "").ToString();
                string a = (filterContext.RouteData.Values["action"] ?? "").ToString();

                bool allowed = c.Equals("LogInUser", StringComparison.OrdinalIgnoreCase) &&
                               (a.Equals("ChangePassword", StringComparison.OrdinalIgnoreCase) ||
                                a.Equals("LogOut", StringComparison.OrdinalIgnoreCase) ||
                                a.Equals("LogIn", StringComparison.OrdinalIgnoreCase));

                if (!allowed)
                {
                    filterContext.Result = new RedirectToRouteResult(
                        new RouteValueDictionary(new { controller = "LogInUser", action = "ChangePassword" }));
                }
            }
        }
    }
}