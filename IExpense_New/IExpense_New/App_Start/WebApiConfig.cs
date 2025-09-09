using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace IExpense_New
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            config.Routes.MapHttpRoute("ControllerAndAction", "api/{controller}/{action}/{id}", (object)new
            {
                id = RouteParameter.Optional
            });
            config.Routes.MapHttpRoute("DefaultApi", "api/{controller}/{id}", (object)new
            {
                id = RouteParameter.Optional
            });
        }
    }
}
