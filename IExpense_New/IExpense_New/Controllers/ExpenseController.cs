// Decompiled with JetBrains decompiler
// Type: iExpense.Controllers.ExpenseController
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
  [RoutePrefix("api/Expense")]
  public class ExpenseController : BaseApiController
    {
    private ILogging _Logging;

    private ExpenseController() => this._Logging = (ILogging) new Logger();

    [HttpPost]
    [Route("PutExpenseReport")]
    public APIResponse PutExpenseReport(ExpenseReportDetailModel expenseReportDetailModel)
    {
      this._Logging.WriteLog("Called API  (api/Expense/PutExpenseReport) : with Data  ACTION_KEY : " + expenseReportDetailModel.ACTION_KEY + "  P_REPORT_NUMBER : " + expenseReportDetailModel.P_REPORT_NUMBER + "  USER_IDS : " + expenseReportDetailModel.USER_IDS);
      try
      {
        APIResponse apiResponse = new APIResponse();
        if (!this.ModelState.IsValid)
          return apiResponse = new APIResponse(this.ModelStateError((object) this.ModelState));
        ManageExpenseDetail manageExpenseDetail = new ManageExpenseDetail();
        OrcaleExecutionStatusDetailsModel statusDetailsModel = new OrcaleExecutionStatusDetailsModel();
        return new APIResponse((object) manageExpenseDetail.PutExpenseReportDetail(expenseReportDetailModel));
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

    [Route("PutExpenseApproveReject")]
    [HttpPost]
    public APIResponse PutExpenseApproveReject(ApproveRejectDetailModel approveRejectDetailModel)
    {
      this._Logging.WriteLog("Called API  (api/Expense/PutExpenseReport) : with Data  I_ACTION : " + approveRejectDetailModel.I_ACTION + "  I_ACTION_COMMENT : " + approveRejectDetailModel.I_ACTION_COMMENT + "  I_NOTIFICATION_ID : " + (object) approveRejectDetailModel.I_NOTIFICATION_ID + "  USER_IDS : " + approveRejectDetailModel.USER_IDS);
      try
      {
        APIResponse apiResponse = new APIResponse();
        if (!this.ModelState.IsValid)
          return apiResponse = new APIResponse(this.ModelStateError((object) this.ModelState));
        ManageExpenseDetail manageExpenseDetail = new ManageExpenseDetail();
        OrcaleExecutionStatusDetailsModel statusDetailsModel = new OrcaleExecutionStatusDetailsModel();
        return new APIResponse((object) manageExpenseDetail.PutExpenseApproveReject(approveRejectDetailModel));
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
    [Route("GetExpenseNotificationDetail")]
    public APIResponse GetExpenseNotificationDetail(NotificationDetailModel notificationDetailModel)
    {
      this._Logging.WriteLog("Called API  (api/Expense/GetExpenseNotificationDetail) : with Data  I_NOTIFICATION_ID : " + (object) notificationDetailModel.I_NOTIFICATION_ID + "  USER_IDS : " + notificationDetailModel.USER_IDS);
      try
      {
        APIResponse apiResponse = new APIResponse();
        if (!this.ModelState.IsValid)
          return apiResponse = new APIResponse(this.ModelStateError((object) this.ModelState));
        notificationDetailModel = new ManageExpenseDetail().GetExpenseNotificationDetail(notificationDetailModel);
        return new APIResponse((object) notificationDetailModel);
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

    [Route("GetFAQList")]
    [HttpPost]
    public APIResponse GetFAQList(FAQDetailInModel fAQDetailInModel)
    {
      this._Logging.WriteLog("Called API  (api/Expense/GetExpenseNotificationDetail) : with Data  P_CATEGORY : " + fAQDetailInModel.P_CATEGORY + "  P_SEARCH : " + fAQDetailInModel.P_SEARCH + "  USER_IDS : " + fAQDetailInModel.USER_IDS);
      try
      {
        APIResponse apiResponse = new APIResponse();
        if (!this.ModelState.IsValid)
          return apiResponse = new APIResponse(this.ModelStateError((object) this.ModelState));
        ManageFAQDetail manageFaqDetail = new ManageFAQDetail();
        List<FAQDetailOutModel> faqDetailOutModelList = new List<FAQDetailOutModel>();
        return new APIResponse((object) manageFaqDetail.getFAQList(fAQDetailInModel));
      }
      catch (IOException ex)
      {
        APIResponse faqList = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return faqList;
      }
      catch (FormatException ex)
      {
        APIResponse faqList = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return faqList;
      }
      catch (SystemException ex)
      {
        APIResponse faqList = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return faqList;
      }
    }

    [Route("GetDisclaimerDetail")]
    [HttpPost]
    public APIResponse GetDisclaimerDetail(DisclaimerInputModel disclaimerInputModel)
    {
      this._Logging.WriteLog("Called API  (api/Expense/GetDisclaimerDetail) : with Data  Action : " + disclaimerInputModel.P_ACTION + "  P_DISCLAIMER_FLAG : " + disclaimerInputModel.P_DISCLAIMER_FLAG + "  P_DISCLAIMER_TEXT : " + disclaimerInputModel.P_DISCLAIMER_TEXT + "  USER_IDS : " + disclaimerInputModel.USER_IDS);
      try
      {
        APIResponse apiResponse = new APIResponse();
        if (!this.ModelState.IsValid)
          return apiResponse = new APIResponse(this.ModelStateError((object) this.ModelState));
        ManageDisclaimer manageDisclaimer = new ManageDisclaimer();
        DisclaimerDetailModel disclaimerDetailModel = new DisclaimerDetailModel();
        return new APIResponse((object) manageDisclaimer.GetDisclaimerDetail(disclaimerInputModel));
      }
      catch (IOException ex)
      {
        APIResponse disclaimerDetail = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return disclaimerDetail;
      }
      catch (FormatException ex)
      {
        APIResponse disclaimerDetail = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return disclaimerDetail;
      }
      catch (TimeoutException ex)
      {
        APIResponse disclaimerDetail = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return disclaimerDetail;
      }
      catch (SystemException ex)
      {
        APIResponse disclaimerDetail = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return disclaimerDetail;
      }
    }

    [HttpPost]
    [Route("GetPolicyVoilationList")]
    public APIResponse GetPolicyVoilationList(
      PolicyVoilationDetailModel policyVoilationDetailModel)
    {
      this._Logging.WriteLog("Called API  (api/Expense/GetDisclaimerDetail) : with Data  USER_IDS : " + policyVoilationDetailModel.USER_IDS + "  P_REPORT_NUMBER : " + policyVoilationDetailModel.P_REPORT_NUMBER);
      try
      {
        APIResponse apiResponse = new APIResponse();
        if (!this.ModelState.IsValid)
          return apiResponse = new APIResponse(this.ModelStateError((object) this.ModelState));
        ManagePolicyVoilations policyVoilations = new ManagePolicyVoilations();
        List<PolicyVoilationListModel> voilationListModelList = new List<PolicyVoilationListModel>();
        return new APIResponse((object) policyVoilations.getPolicyVoilationsList(policyVoilationDetailModel));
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

    [Route("GetPolicyVoilationDetail")]
    [HttpPost]
    public APIResponse GetPolicyVoilationDetail(
      PolicyVoilationDetailModel policyVoilationDetailModel)
    {
      this._Logging.WriteLog("Called API  (api/Expense/GetDisclaimerDetail) : with Data  USER_IDS : " + policyVoilationDetailModel.USER_IDS + "  P_REPORT_NUMBER : " + policyVoilationDetailModel.P_REPORT_NUMBER);
      try
      {
        APIResponse apiResponse = new APIResponse();
        if (!this.ModelState.IsValid)
          return apiResponse = new APIResponse(this.ModelStateError((object) this.ModelState));
        return new APIResponse((object) new ManagePolicyVoilations().getPolicyVoilationsDetail(policyVoilationDetailModel));
      }
      catch (IOException ex)
      {
        APIResponse policyVoilationDetail = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return policyVoilationDetail;
      }
      catch (FormatException ex)
      {
        APIResponse policyVoilationDetail = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return policyVoilationDetail;
      }
      catch (SystemException ex)
      {
        APIResponse policyVoilationDetail = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return policyVoilationDetail;
      }
    }

    [HttpPost]
    [Route("GetUserResponsibilityLOVList")]
    public APIResponse GetUserResponsibilityLOVList(UserResponsibilityINModel tRFLovModel)
    {
      this._Logging.WriteLog("Called API  (api/Expense/GetUserResponsibilityLOVList) : with Data  USER_IDS : " + tRFLovModel.USER_IDS);
      try
      {
        APIResponse apiResponse = new APIResponse();
        if (!this.ModelState.IsValid)
          return apiResponse = new APIResponse(this.ModelStateError((object) this.ModelState));
        UserResponsibility userResponsibility = new UserResponsibility();
        UserResponsibilityLOVModel responsibilityLovModel = new UserResponsibilityLOVModel();
        return new APIResponse((object) userResponsibility.getUserResponsibilityList(tRFLovModel));
      }
      catch (IOException ex)
      {
        APIResponse responsibilityLovList = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return responsibilityLovList;
      }
      catch (FormatException ex)
      {
        APIResponse responsibilityLovList = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return responsibilityLovList;
      }
      catch (SystemException ex)
      {
        APIResponse responsibilityLovList = new APIResponse(ex.Message);
        this._Logging.WriteLog(ex.Message.ToString());
        return responsibilityLovList;
      }
    }
  }
}
