using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

using System.Web.Http.Controllers;
using iExpense.Controllers;
using iExpense.Logging;

namespace iExpense.Controllers
{
    public abstract class BaseApiController : ApiController
    {
        ILogging _Logging;
        public BaseApiController() : base() { _Logging = new Logger(); }

        protected void LogException(Exception ex)
        {
            _Logging.WriteLog(ex.Message.ToString());
            //bool rethrow = DataAccessExceptionHandler.HandleException(ref ex);
        }
        public class AuthorizeAPIAttribute : System.Web.Http.AuthorizeAttribute
        {
            protected override void HandleUnauthorizedRequest(HttpActionContext actionContext)
            {
                var response = actionContext.Request.CreateResponse<APIResponse>(new APIResponse("Authentication failed.", "401"));
                response.StatusCode = HttpStatusCode.Unauthorized;
                actionContext.Response = response;
            }

        }

        public string ModelStateError(dynamic ModelState)
        {
            string InvalidKeys = "";
            foreach (var key in ModelState.Keys)
            {
                string[] words = key.Split('.');
                if (words.Length > 1) { InvalidKeys += words[1] + ", "; }

            }
            return InvalidKeys + " is required.";
        }
    }
}