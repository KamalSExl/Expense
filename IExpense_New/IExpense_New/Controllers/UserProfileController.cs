// Decompiled with JetBrains decompiler
// Type: iExpense.Controllers.UserProfileController
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using iExpense.APIServiceBAL;
using iExpense.Logging;
using iExpense.Models;
using System.Web.Http;
using TravelDeskAPI;

namespace iExpense.Controllers
{
  [Throttle]
  public class UserProfileController : ApiController
  {
    private ILogging _Logging;
    private ValidateUserBAL _ValidateUser;

    public UserProfileController()
    {
      this._ValidateUser = new ValidateUserBAL();
      this._Logging = (ILogging) new Logger();
    }

    [Route("api/{controller}/{action}/")]
    [HttpPost]
    [ActionName("UserLogin")]
    public UserProfileBO UserLogin(UserDetailsBO _UserDetailsBO)
    {
      this._Logging.WriteLog("Called API  (api/UserProfile/UserLogin) : with Data User_ID : " + _UserDetailsBO.User_ID + " Device_ID : " + _UserDetailsBO.Device_ID + " API_KEY   : " + _UserDetailsBO.API_KEY + " R_PAGE    : " + (object) _UserDetailsBO.R_PAGE + " P_NUM     : " + (object) _UserDetailsBO.P_NUM);
      return this._ValidateUser.IsValidUser(_UserDetailsBO);
    }

    [HttpPost]
    public UserProfileBO UserDetials(string userName) => this._ValidateUser.UserDetials(userName);

    [HttpGet]
    [Route("api/{controller}/{action}/")]
    [ActionName("GetiExpense")]
    public UserProfileBO GetiExpense(string User_ID) => this._ValidateUser.GetiExpense(User_ID);
  }
}
