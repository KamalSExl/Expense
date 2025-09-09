using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Mvc;

namespace FIM.APIServiceBAL
{
    //class RequireAPIKey : ActionFilterAttribute
    //{
    //    public override void OnActionExecuting(HttpActionContext context)
    //    {
    //        var header = context.Request.Headers.SingleOrDefault(x => x.Key == "ApiKey");

    //       // dynamic result = new JsonObject();

    //       // var valid = header.Value != null || ApiKeyManager.ResetTimer(header.Value.First());

    //        //if (!valid)
    //        {
    //            //result.Message = "Invalid Authorization Key";
    //            //result.Location = "/api/Authentication";
    //            //context.Response = new HttpResponseMessage<JsonValue>(result, HttpStatusCode.Forbidden);
    //        }

    //    }
    //}
}