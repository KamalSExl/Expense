// Decompiled with JetBrains decompiler
// Type: iExpense.Controllers.DashboardController
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using iExpense.APIServiceBAL;
using iExpense.Logging;
using iExpense.Models;
using System.Collections.Generic;
using System.Web.Http;

namespace iExpense.Controllers
{
  public class DashboardController : ApiController
  {
    private DashboardBAL _DashboardBAL = (DashboardBAL) null;
    private ILogging _Logging;

    public DashboardController()
    {
      this._DashboardBAL = new DashboardBAL();
      this._Logging = (ILogging) new Logger();
    }

    [Route("api/[controller]/[action]")]
    [HttpPost]
    [ActionName("SubmittedExpense")]
    public List<DashboardBO> SubmittedExpense(UserDetailsBO _UserDetailsBO)
    {
        
      this._Logging.WriteLog("Called API  SubmittedExpense : with Data  API_KEY : " + _UserDetailsBO.API_KEY + "  Device_ID : " + _UserDetailsBO.Device_ID + "  User_ID : " + _UserDetailsBO.User_ID + "  Password : " + _UserDetailsBO.Password + "  P_NUM : " + (object) _UserDetailsBO.P_NUM);
      return this._DashboardBAL.SubmittedExpense(_UserDetailsBO);
    }

    [HttpPost]
    [Route("api/[controller]/[action]")]
    [ActionName("InProgressExpense")]
    public List<DashboardBO> InProgressExpense(UserDetailsBO _UserDetailsBO) => this._DashboardBAL.InProgressExpense(_UserDetailsBO);

    [Route("api/[controller]/[action]")]
    [ActionName("NotificationExpense")]
    [HttpPost]
    public List<DashboardBO> NotificationExpense(UserDetailsBO _UserDetailsBO) => this._DashboardBAL.NotificationExpense(_UserDetailsBO);

    [ActionName("NotificationCount")]
    [Route("api/[controller]/[action]")]
    [HttpPost]
    public DashboardBO NotificationCount(UserDetailsBO _UserDetailsBO) => this._DashboardBAL.NotificationCount(_UserDetailsBO);
  }
}
