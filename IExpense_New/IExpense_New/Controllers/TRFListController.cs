// Decompiled with JetBrains decompiler
// Type: iExpense.Controllers.TRFListController
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using iExpense.Logging;
using iExpense.Models;
using System;
using System.IO;
using System.Web.Http;

namespace iExpense.Controllers
{
  [RoutePrefix("api/TRFList")]
  public class TRFListController : BaseApiController
    {
    private ILogging _Logging;

    private TRFListController() => this._Logging = (ILogging) new Logger();

    [HttpPost]
    [Route("GetTRFLovList")]
    public APIResponse GetTRFLovList(TRFLovINModel tRFLovModel)
    {
      this._Logging.WriteLog("Called API  (api/TRFList/GetTRFLovList) : with Data  P_SEARCH : " + tRFLovModel.P_SEARCH + "  P_REPORT_NUMBER : " + tRFLovModel.P_REPORT_NUMBER + "  USER_IDS : " + tRFLovModel.USER_IDS + "  P_NUM : " + (object) tRFLovModel.P_NUM + "  R_PAGE : " + (object) tRFLovModel.R_PAGE);
      try
      {
        APIResponse apiResponse = new APIResponse();
        if (!this.ModelState.IsValid)
          return apiResponse = new APIResponse(this.ModelStateError((object) this.ModelState));
        TRFList trfList = new TRFList();
        TRFLOVModel trflovModel = new TRFLOVModel();
        return new APIResponse((object) trfList.getTRFLovList(tRFLovModel));
      }
      catch (IOException ex)
      {
        APIResponse trfLovList = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return trfLovList;
      }
      catch (FormatException ex)
      {
        APIResponse trfLovList = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return trfLovList;
      }
      catch (SystemException ex)
      {
        APIResponse trfLovList = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return trfLovList;
      }
    }

    [Route("GetMobileAppVersion")]
    [HttpPost]
    public APIResponse GetMobileAppVersion(MobileAppVersionInModel mobileAppVersionInModel)
    {
      this._Logging.WriteLog("Called API  (api/TRFList/GetMobileAppVersion) : with Data  USER_IDS : " + mobileAppVersionInModel.USER_IDS);
      APIResponse apiResponse = (APIResponse) null;
      try
      {
        return this.ModelState.IsValid ? (apiResponse = new APIResponse((object) new ManageMobileAppVersion().GetMobileAppVersion(mobileAppVersionInModel))) : (apiResponse = new APIResponse(this.ModelStateError((object) this.ModelState)));
      }
      catch (IOException ex)
      {
        APIResponse mobileAppVersion = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return mobileAppVersion;
      }
      catch (FormatException ex)
      {
        APIResponse mobileAppVersion = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return mobileAppVersion;
      }
      catch (SystemException ex)
      {
        APIResponse mobileAppVersion = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return mobileAppVersion;
      }
    }

    [HttpPost]
    [Route("PutMobileAppVersion")]
    public APIResponse PutMobileAppVersion(MobileAppVersionOutModel mobileAppVersionOutModel)
    {
      this._Logging.WriteLog("Called API  (api/TRFList/GetMobileAppVersion) : with Data  USER_IDS : " + mobileAppVersionOutModel.USER_IDS + "  P_ANDROID_VERSION : " + mobileAppVersionOutModel.ANDROID_VERSION + "  P_IOS_VERSION : " + mobileAppVersionOutModel.IOS_VERSION + "  P_IGNORE_FLAG : " + mobileAppVersionOutModel.IGNORE_FLAG);
      APIResponse apiResponse1 = (APIResponse) null;
      try
      {
        return this.ModelState.IsValid ? (apiResponse1 = new APIResponse((object) new ManageMobileAppVersion().PutMobileAppVersion(mobileAppVersionOutModel))) : (apiResponse1 = new APIResponse(this.ModelStateError((object) this.ModelState)));
      }
      catch (IOException ex)
      {
        APIResponse apiResponse2 = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return apiResponse2;
      }
      catch (FormatException ex)
      {
        APIResponse apiResponse3 = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return apiResponse3;
      }
      catch (SystemException ex)
      {
        APIResponse apiResponse4 = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return apiResponse4;
      }
    }
  }
}
