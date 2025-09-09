// Decompiled with JetBrains decompiler
// Type: iExpense.Controllers.LinesController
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
  [RoutePrefix("api/Lines")]
  public class LinesController : BaseApiController
    {
    private ILogging _Logging;

    private LinesController() => this._Logging = (ILogging) new Logger();

    [Route("DeleteLineDetail")]
    [HttpPost]
    public APIResponse DeleteLineDetail(DeleteLineDetailModel deleteLineDetailModel)
    {
      this._Logging.WriteLog("Called API  (api/Lines/DeleteAttachmentDetail) : with Data  P_REPORT_LINE_ID : " + (object) deleteLineDetailModel.P_REPORT_LINE_ID + "  P_REPORT_NUMBER : " + deleteLineDetailModel.P_REPORT_NUMBER + "  USER_IDS : " + deleteLineDetailModel.USER_IDS);
      try
      {
        APIResponse apiResponse = new APIResponse();
        if (!this.ModelState.IsValid)
          return apiResponse = new APIResponse(this.ModelStateError((object) this.ModelState));
        ManageLineDetails manageLineDetails = new ManageLineDetails();
        OrcaleExecutionStatusDetailsModel statusDetailsModel = new OrcaleExecutionStatusDetailsModel();
        return new APIResponse((object) manageLineDetails.DeleteAttachmentDetail(deleteLineDetailModel));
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

    [HttpPost]
    [Route("GETTRAVELLOV")]
    public APIResponse GETTRAVELLOV(DeleteLineDetailModel deleteLineDetailModel)
    {
      this._Logging.WriteLog("Awanish/Anil testing Called API  (api/Lines/GETTRAVELLOV) : with Data  USER_IDS : " + deleteLineDetailModel.USER_IDS);
      try
      {
        APIResponse apiResponse = new APIResponse();
        if (!this.ModelState.IsValid)
          return apiResponse = new APIResponse(this.ModelStateError((object) this.ModelState));
        ManageLineTravelLOVDetails travelLovDetails = new ManageLineTravelLOVDetails();
        TravelLovsDetailModel travelLovsDetailModel = new TravelLovsDetailModel();
        return new APIResponse((object) travelLovDetails.getTravelLOVs(deleteLineDetailModel));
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

    [HttpPost]
    [Route("GETCURRENCYLOV")]
    public APIResponse GETCURRENCYLOV(DeleteLineDetailModel deleteLineDetailModel)
    {
      this._Logging.WriteLog("Called API  (api/Lines/GETCURRENCYLOV) : with Data  USER_IDS : " + deleteLineDetailModel.USER_IDS);
      try
      {
        APIResponse apiResponse = new APIResponse();
        if (!this.ModelState.IsValid)
          return apiResponse = new APIResponse(this.ModelStateError((object) this.ModelState));
        ManageLineTravelLOVDetails travelLovDetails = new ManageLineTravelLOVDetails();
        List<CurrencyLovsDetailModel> currencyLovsDetailModelList = new List<CurrencyLovsDetailModel>();
        return new APIResponse((object) travelLovDetails.getCurrencyLOVs(deleteLineDetailModel));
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

    [HttpPost]
    [Route("GetCurrencyRate")]
    public APIResponse GetCurrencyRate(CurrencyRateInModel currencyRateInModel)
    {
      this._Logging.WriteLog("Called API  (api/Lines/GETCURRENCYLOV) : with Data  USER_IDS : " + currencyRateInModel.USER_IDS + "  P_REPORT_NUMBER : " + currencyRateInModel.P_REPORT_NUMBER + "  P_REIMBURSE_CURRENCY : " + currencyRateInModel.P_REIMBURSE_CURRENCY + "  P_RECEIPT_DATE : " + (object) currencyRateInModel.P_RECEIPT_DATE + "  P_RECEIPT_CURRENCY : " + currencyRateInModel.P_RECEIPT_CURRENCY);
      try
      {
        APIResponse apiResponse = new APIResponse();
        if (!this.ModelState.IsValid)
          return apiResponse = new APIResponse(this.ModelStateError((object) this.ModelState));
        ManageCurrencyRate manageCurrencyRate = new ManageCurrencyRate();
        CurrencyRateOutModel currencyRateOutModel = new CurrencyRateOutModel();
        return new APIResponse((object) manageCurrencyRate.GetCurrencyRateDetail(currencyRateInModel));
      }
      catch (IOException ex)
      {
        APIResponse currencyRate = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return currencyRate;
      }
      catch (FormatException ex)
      {
        APIResponse currencyRate = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return currencyRate;
      }
      catch (SystemException ex)
      {
        APIResponse currencyRate = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return currencyRate;
      }
    }

    [HttpPost]
    [Route("GetLocationLov")]
    public APIResponse GetLocationLov(LocationDetailInModel locationDetailInModel)
    {
      this._Logging.WriteLog("Awanish/Anil testing Called API  (api/Lines/GETTRAVELLOV) : with Data  USER_IDS : " + locationDetailInModel.USER_IDS + "  P_NUM : " + (object) locationDetailInModel.P_NUM + "  P_PARAMETER_ID : " + (object) locationDetailInModel.P_PARAMETER_ID + "  P_REPORT_NUMBER : " + locationDetailInModel.P_REPORT_NUMBER + "  P_SEARCH : " + locationDetailInModel.P_SEARCH + "  R_PAGE : " + (object) locationDetailInModel.R_PAGE);
      try
      {
        APIResponse apiResponse = new APIResponse();
        if (!this.ModelState.IsValid)
          return apiResponse = new APIResponse(this.ModelStateError((object) this.ModelState));
        ManageLocationDetails manageLocationDetails = new ManageLocationDetails();
        LocationDetailModel locationDetailModel = new LocationDetailModel();
        return new APIResponse((object) manageLocationDetails.getLocationLOV(locationDetailInModel));
      }
      catch (IOException ex)
      {
        APIResponse locationLov = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return locationLov;
      }
      catch (FormatException ex)
      {
        APIResponse locationLov = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return locationLov;
      }
      catch (SystemException ex)
      {
        APIResponse locationLov = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return locationLov;
      }
    }

    [HttpPost]
    [Route("GetLinePolicyVoilationList")]
    public APIResponse GetLinePolicyVoilationList(
      LinePolicyVoilationDetailModel linePolicyVoilationDetailModel)
    {
      this._Logging.WriteLog("Called API  (api/Expense/GetDisclaimerDetail) : with Data  USER_IDS : " + linePolicyVoilationDetailModel.USER_IDS + "  P_REPORT_NUMBER : " + linePolicyVoilationDetailModel.P_REPORT_NUMBER);
      try
      {
        APIResponse apiResponse = new APIResponse();
        if (!this.ModelState.IsValid)
          return apiResponse = new APIResponse(this.ModelStateError((object) this.ModelState));
        ManagePolicyVoilations policyVoilations = new ManagePolicyVoilations();
        List<PolicyVoilationListModel> voilationListModelList = new List<PolicyVoilationListModel>();
        return new APIResponse((object) policyVoilations.getLinePolicyVoilationsList(linePolicyVoilationDetailModel));
      }
      catch (IOException ex)
      {
        APIResponse policyVoilationList = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return policyVoilationList;
      }
      catch (FormatException ex)
      {
        APIResponse policyVoilationList = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return policyVoilationList;
      }
      catch (SystemException ex)
      {
        APIResponse policyVoilationList = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return policyVoilationList;
      }
    }
  }
}
