// Decompiled with JetBrains decompiler
// Type: iExpense.Controllers.LoginPINController
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using iExpense.APIServiceBAL;
using iExpense.Logging;
using iExpense.Models;
using System;
using System.Web.Http;

namespace iExpense.Controllers
{
  public class LoginPINController : ApiController
  {
    private ILogging _Logging;
    private LoginPINBAL _LoginPINBAL = (LoginPINBAL) null;

    public LoginPINController()
    {
      this._LoginPINBAL = new LoginPINBAL();
      this._Logging = (ILogging) new Logger();
    }

    [HttpPost]
    [ActionName("SetPIN")]
    [Route("api/[controller]/[action]")]
    public CommonBO SetPIN(mPinBO _mPinBO)
    {
      this._Logging.WriteLog("Called API  (api/LoginPIN/SetPIN) : with Data  User_ID : " + _mPinBO.User_ID + "  Login_PIN : " + (object) _mPinBO.Login_PIN + " Device_ID : " + _mPinBO.Device_ID + " API_KEY   : " + _mPinBO.API_KEY);
      return this._LoginPINBAL.SetPIN(_mPinBO);
    }

    [Route("api/[controller]/[action]")]
    [HttpPost]
    [ActionName("PINLogin")]
    public UserProfileBO PINLogin(mPinBO _mPinBO)
    {
      this._Logging.WriteLog("Called API  (api/LoginPIN/PINLogin) : with Data  User_ID : " + _mPinBO.User_ID + "  Login_PIN : " + (object) _mPinBO.Login_PIN + " DateTime : " + (object) DateTime.Now);
      return this._LoginPINBAL.PINLogin(_mPinBO.User_ID, _mPinBO.Login_PIN, _mPinBO.P_APP_VERSION);
    }

    [ActionName("ForgetPIN")]
    [Route("api/[controller]/[action]")]
    [HttpPost]
    public CommonBO ForgetPIN(mPinBO _mPinBO)
    {
      this._Logging.WriteLog("Called API  (api/LoginPIN/ForgetPIN) : with Data  User_ID : " + _mPinBO.User_ID + "  Login_PIN : " + (object) _mPinBO.Login_PIN + " Device_ID : " + _mPinBO.Device_ID + " API_KEY   : " + _mPinBO.API_KEY);
      return this._LoginPINBAL.ForgetPIN(_mPinBO.User_ID);
    }

    [ActionName("UpdateDeviceID")]
    [HttpPost]
    [Route("api/[controller]/[action]")]
    public CommonBO UpdateDeviceID(DeviceIDBO _DeviceIDBO)
    {
      this._Logging.WriteLog("Called API  (api/LoginPIN/UpdateDeviceID) : with Data  User_ID : " + _DeviceIDBO.User_ID + " Device_ID : " + _DeviceIDBO.Device_ID + "  Token_ID : " + _DeviceIDBO.Token_ID + " Service_Type   : " + _DeviceIDBO.Service_Type);
      return this._LoginPINBAL.UpdateDeviceID(_DeviceIDBO);
    }
  }
}
