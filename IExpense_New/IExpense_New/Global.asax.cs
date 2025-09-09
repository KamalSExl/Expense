using System;
using System.IO;
using System.Text;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace IExpense_New
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }
        protected void Application_Error(object sender, EventArgs e)
        {
            StringBuilder err = new StringBuilder();
            err.Append("------------------------------------------------------------------");
            err.Append("----------------------------------------------------------\n");
            err.Append(DateTime.Now.ToString() + ": \n");
            try
            {
                // Code that runs when an unhandled error occurs
                Exception objErr = Server.GetLastError().GetBaseException();

                err.Append("Error in: " + Request.Url.ToString());
                err.Append(".\n Error Message: " + objErr.Message.ToString());
                err.Append(".\n Stack Trace: " + objErr.StackTrace);
            }
            catch (Exception ex)
            {
                err = err.Append(ex.Message);
            }
            StreamWriter sw = null;
            sw = new StreamWriter(AppDomain.CurrentDomain.BaseDirectory + "\\LogFile.txt", true);
            sw.WriteLine(err.ToString());
            sw.Flush();
            sw.Close();
        }
        protected void Application_PreSendRequestHeaders()
        {
            Response.Headers.Remove("Server");
            Response.Headers.Remove("X-AspNet-Version");
            Response.Headers.Remove("X-AspNetMvc-Version");
        }
    }
}
