// Decompiled with JetBrains decompiler
// Type: iExpense.Controllers.PerDiemController
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using iExpense.APIServiceBAL;
using iExpense.Logging;
using iExpense.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Http;

namespace iExpense.Controllers
{
  [RoutePrefix("api/PerDiem")]
  public class PerDiemController : BaseApiController
    {
    private ILogging _Logging;

    private PerDiemController() => this._Logging = (ILogging) new Logger();

    [HttpPost]
    [Route("GETPERDIEMLOV ")]
    public APIResponse GETPERDIEMLOV(PerDiemDetailModel perDiemDetailModel)
    {
      this._Logging.WriteLog("Awanish/Anil testing Called API  (api/Lines/GETTRAVELLOV) : with Data  USER_IDS : " + perDiemDetailModel.USER_IDS);
      try
      {
        APIResponse apiResponse = new APIResponse();
        if (!this.ModelState.IsValid)
          return apiResponse = new APIResponse(this.ModelStateError((object) this.ModelState));
        ManagePerDiemDetails managePerDiemDetails = new ManagePerDiemDetails();
        List<PerDiemOutDetailModel> diemOutDetailModelList = new List<PerDiemOutDetailModel>();
        return new APIResponse((object) managePerDiemDetails.getPerDiemList(perDiemDetailModel));
      }
      catch (IOException ex)
      {
        APIResponse apiResponse = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return apiResponse;
      }
      catch (FormatException ex)
      {
        APIResponse apiResponse = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return apiResponse;
      }
      catch (SystemException ex)
      {
        APIResponse apiResponse = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return apiResponse;
      }
    }
  }
}
