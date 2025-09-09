// Decompiled with JetBrains decompiler
// Type: iExpense.Controllers.CreditCardController
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using iExpense.Logging;
using iExpense.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Http;

namespace iExpense.Controllers
{
  [RoutePrefix("api/CreditCard")]
  public class CreditCardController : BaseApiController //ApiController
    {
    private ILogging _Logging;

    private CreditCardController() => this._Logging = (ILogging) new Logger();

    [HttpPost]
    [Route("GetCreditCardList")]
    public APIResponse GetCreditCardList(CreditCardDetailModel creditCardDetailModel)
    {
      this._Logging.WriteLog("Called API  (api/CreditCard/GetCreditCardList) : with Data  P_REPORT_HEADER_ID : " + (object) creditCardDetailModel.P_REPORT_HEADER_ID + "  P_REPORT_NUMBER : " + creditCardDetailModel.P_REPORT_NUMBER + "  USER_IDS : " + creditCardDetailModel.USER_IDS);
      try
      {
        APIResponse apiResponse = new APIResponse();
        if (!this.ModelState.IsValid)
          return apiResponse = new APIResponse(this.ModelStateError((object) this.ModelState));
        ManageCreditCardDetails creditCardDetails = new ManageCreditCardDetails();
        List<CreditCardDetailModel> creditCardDetailModelList = new List<CreditCardDetailModel>();
        CreditCardModel creditCardModel = new CreditCardModel();
        return new APIResponse((object) creditCardDetails.getCreditCardDetailList(creditCardDetailModel));
      }
      catch (IOException ex)
      {
        APIResponse creditCardList = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return creditCardList;
      }
      catch (FormatException ex)
      {
        APIResponse creditCardList = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return creditCardList;
      }
      catch (SystemException ex)
      {
        APIResponse creditCardList = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return creditCardList;
      }
    }

    [HttpPost]
    [Route("PutCreditCardLineDetail")]
    public APIResponse PutCreditCardLineDetail(
      CreditCardLineDetailModel creditCardLineDetailModel)
    {
      this._Logging.WriteLog("Called API  (api/CreditCard/PutCreditCardLineDetail) : with Data  P_CREDIT_CARD_TRX_ID: " + (object) creditCardLineDetailModel.P_CREDIT_CARD_TRX_ID + "  P_CURRENCY_CODE : " + creditCardLineDetailModel.P_CURRENCY_CODE + "  P_EXPENSE_REPORT_ID : " + (object) creditCardLineDetailModel.P_EXPENSE_REPORT_ID + "  P_EXPENSE_TEMPLATE : " + creditCardLineDetailModel.P_EXPENSE_TEMPLATE + "  P_EXPENSE_TYPE : " + creditCardLineDetailModel.P_EXPENSE_TYPE + "  P_FLEX_CONCATENATED : " + creditCardLineDetailModel.P_FLEX_CONCATENATED + "  P_JUSTIFICATION : " + creditCardLineDetailModel.P_JUSTIFICATION + "  P_LINE_SEQ : " + (object) creditCardLineDetailModel.P_LINE_SEQ + "  P_MERCHANT_NAME : " + creditCardLineDetailModel.P_MERCHANT_NAME + "  P_PARAMETER_ID : " + (object) creditCardLineDetailModel.P_PARAMETER_ID + "  P_PROJECT_CODE: " + creditCardLineDetailModel.P_PROJECT_CODE + "  P_PROJECT_DESC : " + creditCardLineDetailModel.P_PROJECT_DESC + "  P_RECEIPT_AMOUNT : " + (object) creditCardLineDetailModel.P_RECEIPT_AMOUNT + "  P_RECEIPT_DATE : " + creditCardLineDetailModel.P_RECEIPT_DATE + "  P_REPORT_DISTRIBUTION_ID : " + (object) creditCardLineDetailModel.P_REPORT_DISTRIBUTION_ID + "  P_REPORT_LINE_ID : " + (object) creditCardLineDetailModel.P_REPORT_LINE_ID + "  P_REPORT_NUMBER : " + creditCardLineDetailModel.P_REPORT_NUMBER + "  P_SUBMITTED_BY : " + creditCardLineDetailModel.P_SUBMITTED_BY + "  P_TASK_DESC : " + creditCardLineDetailModel.P_TASK_DESC + "  P_TASK_ID : " + (object) creditCardLineDetailModel.P_TASK_ID + "  USER_IDS : " + creditCardLineDetailModel.USER_IDS);
      try
      {
        APIResponse apiResponse = new APIResponse();
        if (!this.ModelState.IsValid)
          return apiResponse = new APIResponse(this.ModelStateError((object) this.ModelState));
        ManageCreditCardDetails creditCardDetails = new ManageCreditCardDetails();
        CreditLineExecutionDetailModel executionDetailModel = new CreditLineExecutionDetailModel();
        return new APIResponse((object) creditCardDetails.PutCreditCardLineDetail(creditCardLineDetailModel));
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
      catch (Exception ex)
      {
        APIResponse apiResponse = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return apiResponse;
      }
    }

    [Route("GetCreditCardCount")]
    [HttpPost]
    public APIResponse GetCreditCardCount(CreditCardDetailModel creditCardDetailModel)
    {
      this._Logging.WriteLog("Called API  (api/CreditCard/GetCreditCardCount) : with Data  USER_IDS : " + creditCardDetailModel.USER_IDS);
      try
      {
        APIResponse apiResponse = new APIResponse();
        if (!this.ModelState.IsValid)
          return apiResponse = new APIResponse(this.ModelStateError((object) this.ModelState));
        ManageCreditCardDetails creditCardDetails = new ManageCreditCardDetails();
        List<CreditCardDetailModel> creditCardDetailModelList = new List<CreditCardDetailModel>();
        CreditCardCountModel creditCardCountModel = new CreditCardCountModel();
        return new APIResponse((object) creditCardDetails.getCreditCardDetailCount(creditCardDetailModel));
      }
      catch (IOException ex)
      {
        APIResponse creditCardCount = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return creditCardCount;
      }
      catch (FormatException ex)
      {
        APIResponse creditCardCount = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return creditCardCount;
      }
      catch (SystemException ex)
      {
        APIResponse creditCardCount = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return creditCardCount;
      }
    }

    [Route("GetExpenseNotificationDetail")]
    [HttpPost]
    public APIResponse GetExpenseNotificationDetail(CreditCardDetailModel creditCardDetailModel)
    {
      this._Logging.WriteLog("Called API  (api/CreditCard/GetCreditCardList) : with Data  USER_IDS : " + creditCardDetailModel.USER_IDS);
      try
      {
        APIResponse apiResponse = new APIResponse();
        if (!this.ModelState.IsValid)
          return apiResponse = new APIResponse(this.ModelStateError((object) this.ModelState));
        ManageCreditCardDetails creditCardDetails = new ManageCreditCardDetails();
        List<CreditCardDetailModel> creditCardDetailModelList = new List<CreditCardDetailModel>();
        CreditCardCountModel creditCardCountModel = new CreditCardCountModel();
        return new APIResponse((object) creditCardDetails.getCreditCardDetailCount(creditCardDetailModel));
      }
      catch (IOException ex)
      {
        APIResponse notificationDetail = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return notificationDetail;
      }
      catch (FormatException ex)
      {
        APIResponse notificationDetail = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return notificationDetail;
      }
      catch (SystemException ex)
      {
        APIResponse notificationDetail = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return notificationDetail;
      }
    }
  }
}
