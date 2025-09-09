//Decompiled with JetBrains decompiler
// Type: iExpense.WebApiApplication
// Assembly: iExpense, Version = 1.0.0.0, Culture = neutral, PublicKeyToken = null
// MVID: 2EC0B84A - 0C2C - 4F00 - 8015 - 931E9EAD67BF
//         Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

//using iExpense.MessageHandlers;
//using IExpense_New;
//using MultipartDataMediaFormatter;
//using MultipartDataMediaFormatter.Infrastructure;
//using System.Net.Http;
//using System.Net.Http.Formatting;
//using System.Web;
//using System.Web.Http;
//using System.Web.Mvc;
//using System.Web.Optimization;
//using System.Web.Routing;

//namespace iExpense
//{
//    public class WebApiApplication : HttpApplication
//    {
//        protected void Application_Start()
//        {
//            AreaRegistration.RegisterAllAreas();
//            WebApiConfig.Register(GlobalConfiguration.Configuration);
//            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
//            RouteConfig.RegisterRoutes(RouteTable.Routes);
//            BundleConfig.RegisterBundles(BundleTable.Bundles);
//            GlobalConfiguration.Configuration.MessageHandlers.Add((DelegatingHandler)new APIKeyHandler());
//            GlobalConfiguration.Configuration.Formatters.Add((MediaTypeFormatter)new FormMultipartEncodedMediaTypeFormatter(new MultipartFormatterSettings()));
//        }

//        protected void Application_PreSendRequestHeaders()
//        {
//            this.Response.Headers.Remove("Server");
//            this.Response.Headers.Remove("X-AspNet-Version");
//            this.Response.Headers.Remove("X-AspNetMvc-Version");
//        }
//    }
//}
