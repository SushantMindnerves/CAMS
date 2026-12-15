using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CAMS.ActionFilters
{
    public class LoginActionFilter: ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;

            if (HttpContext.Current.Session["__userDetails"] != null) // un-comment if use session
            {
                base.OnActionExecuting(filterContext);
            }
            else
            {
                if (request.IsAjaxRequest())
                    response.StatusCode = 509;

                else
                    filterContext.Result = new RedirectResult("~/Login");
            }
        }
    }
}