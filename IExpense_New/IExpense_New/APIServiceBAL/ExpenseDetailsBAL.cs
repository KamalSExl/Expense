// Decompiled with JetBrains decompiler
// Type: iExpense.APIServiceBAL.ExpenseDetailsBAL
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using iExpense.APIServiceDAL;
using iExpense.Logging;
using iExpense.Models;
using Microsoft.Security.Application;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Web;
using System.Web.Hosting;

namespace iExpense.APIServiceBAL
{
  public class ExpenseDetailsBAL
  {
    private ILogging _Logging;
    private ExpenseDetailsBO _ExpenseDetailsBO;
    private ExpenseDetailsDAL _ExpenseDetailsDAL;
    private ExpenseAttachmentDetailsBO _ExpenseAttachmentDetailsBO;
    private DashboardBO _DashboardBO;

    public ExpenseDetailsBAL() => this._Logging = (ILogging) new Logger();

    public ExpenseDetailsBO SubmittedExpenseDetails(IputExpenseBO _IputExpenseBO)
    {
      this._ExpenseDetailsBO = new ExpenseDetailsBO();
      try
      {
        using (HostingEnvironment.Impersonate())
        {
          if (!string.IsNullOrEmpty(_IputExpenseBO.User_ID))
          {
            if (!ConstantsBO._regexLoginID.IsMatch(_IputExpenseBO.User_ID))
            {
              this._ExpenseDetailsBO.CustomMessage = ConstantsBO.UserIDIncorrectFormate;
              this._ExpenseDetailsBO.ReturnValue = -1000;
              return this._ExpenseDetailsBO;
            }
            if (!string.IsNullOrEmpty(_IputExpenseBO.REPORT_NUMBER) && !ConstantsBO._regexiExpenseInput.IsMatch(_IputExpenseBO.REPORT_NUMBER))
            {
              this._ExpenseDetailsBO.CustomMessage = ConstantsBO.ReportNumberIncorrectFormate;
              this._ExpenseDetailsBO.ReturnValue = -1000;
              return this._ExpenseDetailsBO;
            }
            DataTable dtLINEDetials = new DataTable();
            DataTable dataTable1 = new DataTable();
            DataTable dtDATE_RANGE = new DataTable();
            DataTable dtATTACHMENTS = new DataTable();
            DataTable dtLineATTACHMENTS = new DataTable();
            DataTable dtLineDIST = new DataTable();
            this._ExpenseDetailsDAL = new ExpenseDetailsDAL();
            DataTable dt_CC_PERSONAL = new DataTable();
            DataTable dataTable2 = this._ExpenseDetailsDAL.SubmittedExpenseDetails(_IputExpenseBO, out dtLINEDetials, out dtDATE_RANGE, out dtATTACHMENTS, out dtLineATTACHMENTS, out dtLineDIST, out dt_CC_PERSONAL);
            if (dataTable2.Rows.Count > 0)
            {
              foreach (DataRow row1 in (InternalDataCollectionBase) dataTable2.Rows)
              {
                this._ExpenseDetailsBO = new ExpenseDetailsBO();
                this._ExpenseDetailsBO.User_ID = _IputExpenseBO.User_ID;
                this._ExpenseDetailsBO.EXPENSE_NUMBER = CommonBAL.GetColumValue(row1["INVOICE_NUM"]);
                if (dtDATE_RANGE.Rows.Count > 0)
                {
                  this._ExpenseDetailsBO.EXPENSE_DATES_RANGE1 = CommonBAL.GetColumValue(dtDATE_RANGE.Rows[0]["ExPENSE_DATE1"]);
                  this._ExpenseDetailsBO.EXPENSE_DATES_RANGE2 = CommonBAL.GetColumValue(dtDATE_RANGE.Rows[0]["ExPENSE_DATE2"]);
                }
                this._ExpenseDetailsBO.PURPOSE = CommonBAL.GetColumValue(row1["DESCRIPTION"]);
                this._ExpenseDetailsBO.SUBMITTED_DATE = CommonBAL.GetColumValue(row1["REPORT_SUBMITTED_DATE"]);
                this._ExpenseDetailsBO.TRF_NUMBER = CommonBAL.GetColumValue(row1["ATTRIBUTE6"]);
                this._ExpenseDetailsBO.PROJECT_CODE = CommonBAL.GetColumValue(row1["ATTRIBUTE10"]);
                this._ExpenseDetailsBO.PROJECT_DESCRIPTION = CommonBAL.GetColumValue(row1["PROJECT_DESC"]);
                this._ExpenseDetailsBO.DELIVERY_LOCATION_CODE = CommonBAL.GetColumValue(row1["ATTRIBUTE1"]);
                this._ExpenseDetailsBO.DELIVERY_LOCATION = CommonBAL.GetColumValue(row1["LOCATION_DESC"]);
                this._ExpenseDetailsBO.REPORT_AMOUNT = CommonBAL.GetColumValue(row1["TOTAL"]);
                this._ExpenseDetailsBO.REPORT_AMOUNT_CURRENCY = CommonBAL.GetColumValue(row1["DEFAULT_CURRENCY_CODE"]);
                this._ExpenseDetailsBO.REIMBURSEMENT_AMOUNT = CommonBAL.GetColumValue(row1["AMT_DUE_EMPLOYEE"]);
                this._ExpenseDetailsBO.REIMBURSEMENT_AMOUNT_CURRENCY = CommonBAL.GetColumValue(row1["PAYMENT_CURRENCY_CODE"]);
                this._ExpenseDetailsBO.CURRENCY_CODE_NAME = CommonBAL.GetColumValue(row1["CURRENCY_CODE_NAME"]);
                this._ExpenseDetailsBO.REPORT_TYPE = CommonBAL.GetColumValue(row1["REPORT_TYPE"]);
                this._ExpenseDetailsBO.EXPENSE_REPORT_ID = CommonBAL.GetColumValue(row1["EXPENSE_REPORT_ID"]);
                this._ExpenseDetailsBO.ATTRIBUTE2 = CommonBAL.GetColumValue(row1["ATTRIBUTE2"]);
                this._ExpenseDetailsBO.TASK_CODE = CommonBAL.GetColumValue(row1["TASK_CODE"]);
                this._ExpenseDetailsBO.TASK_DESC = CommonBAL.GetColumValue(row1["TASK_DESC"]);
                if (dtATTACHMENTS.Rows.Count > 0)
                {
                  List<AttachmentBO> attachmentBoList = new List<AttachmentBO>();
                  foreach (DataRow row2 in (InternalDataCollectionBase) dtATTACHMENTS.Rows)
                    attachmentBoList.Add(new AttachmentBO()
                    {
                      DOCUMENT_ID = CommonBAL.GetColumValue(row2["DOCUMENT_ID"]),
                      ATTACHED_DOCUMENT_ID = CommonBAL.GetColumValue(row2["ATTACHED_DOCUMENT_ID"]),
                      FILE_NAME = CommonBAL.GetColumValue(row2["FILE_NAME"]),
                      DATATYPE_NAME = CommonBAL.GetColumValue(row2["DATATYPE_NAME"]),
                      FILE_ID = CommonBAL.GetColumValue(row2["FILE_ID"])
                    });
                  this._ExpenseDetailsBO.ExpenseAttachmentBO = attachmentBoList;
                }
                if (dtLineATTACHMENTS.Rows.Count > 0)
                {
                  List<AttachmentBO> attachmentBoList = new List<AttachmentBO>();
                  foreach (DataRow row3 in (InternalDataCollectionBase) dtLineATTACHMENTS.Rows)
                    attachmentBoList.Add(new AttachmentBO()
                    {
                      DOCUMENT_ID = CommonBAL.GetColumValue(row3["DOCUMENT_ID"]),
                      ATTACHED_DOCUMENT_ID = CommonBAL.GetColumValue(row3["ATTACHED_DOCUMENT_ID"]),
                      FILE_NAME = CommonBAL.GetColumValue(row3["FILE_NAME"]),
                      DATATYPE_NAME = CommonBAL.GetColumValue(row3["DATATYPE_NAME"]),
                      FILE_ID = CommonBAL.GetColumValue(row3["FILE_ID"]),
                      REPORT_LINE_ID = CommonBAL.GetColumValue(row3["REPORT_LINE_ID"]),
                      LAST_UPDATE_DATE = CommonBAL.GetColumValue(row3["LAST_UPDATE_DATE"])
                    });
                  this._ExpenseDetailsBO.ExpenseLineAttachmentBO = attachmentBoList;
                }
                if (dtLINEDetials.Rows.Count > 0)
                {
                  List<ExpenseLineBO> expenseLineBoList = new List<ExpenseLineBO>();
                  foreach (DataRow row4 in (InternalDataCollectionBase) dtLINEDetials.Rows)
                    expenseLineBoList.Add(new ExpenseLineBO()
                    {
                      RECEIPT_DATE = CommonBAL.GetColumValue(row4["START_EXPENSE_DATE"]),
                      ITEM_DESCRIPTION = CommonBAL.GetColumValue(row4["ITEM_DESCRIPTION"]),
                      RECEIPT_AMOUNT = CommonBAL.GetColumValue(row4["RECEIPT_CURRENCY_AMOUNT"]),
                      RECEIPT_AMOUNT_CURRENCY = CommonBAL.GetColumValue(row4["RECEIPT_CURRENCY_CODE"]),
                      REIMBURSABLE_AMOUNT = CommonBAL.GetColumValue(row4["AMOUNT"]),
                      REIMBURSABLE_AMOUNT_CURRENCY = CommonBAL.GetColumValue(row4["CURRENCY_CODE"]),
                      REPORT_LINE_ID = CommonBAL.GetColumValue(row4["REPORT_LINE_ID"]),
                      EXPENSE_TYPE = CommonBAL.GetColumValue(row4["EXPENSE_TYPE"]),
                      JUSTIFICATION = CommonBAL.GetColumValue(row4["JUSTIFICATION"]),
                      TASK_ID = CommonBAL.GetColumValue(row4["TASK_ID"]),
                      TASK_CODE = CommonBAL.GetColumValue(row4["TASK_CODE"]),
                      TASK_DESC = CommonBAL.GetColumValue(row4["TASK_DESC"]),
                      PAYMENT_METHOD = CommonBAL.GetColumValue(row4["PAYMENT_METHOD"]),
                      REPORT_DISTRIBUTION_ID = CommonBAL.GetColumValue(row4["REPORT_DISTRIBUTION_ID"]),
                      WEB_PARAMETER_ID = CommonBAL.GetColumValue(row4["WEB_PARAMETER_ID"]),
                      CURRENCY_CODE = CommonBAL.GetColumValue(row4["CURRENCY_CODE"]),
                      MERCHANT_NAME = CommonBAL.GetColumValue(row4["MERCHANT_NAME"]),
                      CREDIT_CARD_TRX_ID = CommonBAL.GetColumValue(row4["CREDIT_CARD_TRX_ID"]),
                      NUMBER_ATTENDEES = CommonBAL.GetColumValue(row4["NUMBER_ATTENDEES"]),
                      ATTENDEES = CommonBAL.GetColumValue(row4["ATTENDEES"]),
                      TRAVEL_TYPE = CommonBAL.GetColumValue(row4["TRAVEL_TYPE"]),
                      TICKET_CLASS_CODE = CommonBAL.GetColumValue(row4["TICKET_CLASS_CODE"]),
                      RECEIPT_CURRENCY_CODE = CommonBAL.GetColumValue(row4["RECEIPT_CURRENCY_CODE"]),
                      RECEIPT_CONVERSION_RATE = CommonBAL.GetColumValue(row4["RECEIPT_CONVERSION_RATE"]),
                      POLICY_VIOLATION_FLAG = CommonBAL.GetColumValue(row4["POLICY_VIOLATION_FLAG"]),
                      LOCATION = CommonBAL.GetColumValue(row4["LOCATION"]),
                      LOCATION_ID = CommonBAL.GetColumValue(row4["LOCATION_ID"]),
                      CATEGORY_CODE = CommonBAL.GetColumValue(row4["CATEGORY_CODE"]),
                      NUM_DAYS = CommonBAL.GetColumValue(row4["NUM_DAYS"])
                    });
                  this._ExpenseDetailsBO.ExpenseLineBO = expenseLineBoList;
                }
                this._ExpenseDetailsBO.ReturnValue = 2000;
                this._ExpenseDetailsBO.CustomMessage = ConstantsBO.SuccessMessage;
                if (dtLineDIST.Rows.Count > 0)
                {
                  List<DISTBO> distboList = new List<DISTBO>();
                  foreach (DataRow row5 in (InternalDataCollectionBase) dtLineDIST.Rows)
                    distboList.Add(new DISTBO()
                    {
                      REPORT_DISTRIBUTION_ID = CommonBAL.GetColumValue(row5["REPORT_DISTRIBUTION_ID"]),
                      REPORT_LINE_ID = CommonBAL.GetColumValue(row5["REPORT_LINE_ID"]),
                      REPORT_HEADER_ID = CommonBAL.GetColumValue(row5["REPORT_HEADER_ID"]),
                      SEQUENCE_NUM = CommonBAL.GetColumValue(row5["SEQUENCE_NUM"]),
                      ORG_ID = CommonBAL.GetColumValue(row5["ORG_ID"]),
                      CODE_COMBINATION_ID = CommonBAL.GetColumValue(row5["CODE_COMBINATION_ID"]),
                      ReimbursementAmount = CommonBAL.GetColumValue(row5["ReimbursementAmount"]),
                      PROJECT_ID = CommonBAL.GetColumValue(row5["PROJECT_ID"]),
                      TASK_ID = CommonBAL.GetColumValue(row5["TASK_ID"]),
                      AWARD_ID = CommonBAL.GetColumValue(row5["AWARD_ID"]),
                      EXPENDITURE_ORGANIZATION_ID = CommonBAL.GetColumValue(row5["EXPENDITURE_ORGANIZATION_ID"]),
                      PREPARER_MODIFIED_FLAG = CommonBAL.GetColumValue(row5["PREPARER_MODIFIED_FLAG"]),
                      COST_CENTER = CommonBAL.GetColumValue(row5["COST_CENTER"]),
                      SEGMENT1 = CommonBAL.GetColumValue(row5["SEGMENT1"]),
                      SEGMENT2 = CommonBAL.GetColumValue(row5["SEGMENT2"]),
                      SEGMENT3 = CommonBAL.GetColumValue(row5["SEGMENT3"]),
                      SEGMENT4 = CommonBAL.GetColumValue(row5["SEGMENT4"]),
                      SEGMENT5 = CommonBAL.GetColumValue(row5["SEGMENT5"]),
                      SEGMENT6 = CommonBAL.GetColumValue(row5["SEGMENT6"]),
                      SEGMENT7 = CommonBAL.GetColumValue(row5["SEGMENT7"]),
                      SEGMENT8 = CommonBAL.GetColumValue(row5["SEGMENT8"]),
                      SEGMENT9 = CommonBAL.GetColumValue(row5["SEGMENT9"]),
                      SEGMENT10 = CommonBAL.GetColumValue(row5["SEGMENT10"]),
                      SEGMENT11 = CommonBAL.GetColumValue(row5["SEGMENT11"]),
                      SEGMENT12 = CommonBAL.GetColumValue(row5["SEGMENT13"]),
                      SEGMENT13 = CommonBAL.GetColumValue(row5["SEGMENT13"]),
                      SEGMENT14 = CommonBAL.GetColumValue(row5["SEGMENT14"]),
                      SEGMENT15 = CommonBAL.GetColumValue(row5["SEGMENT15"]),
                      SEGMENT16 = CommonBAL.GetColumValue(row5["SEGMENT16"]),
                      SEGMENT17 = CommonBAL.GetColumValue(row5["SEGMENT17"]),
                      SEGMENT18 = CommonBAL.GetColumValue(row5["SEGMENT18"]),
                      SEGMENT19 = CommonBAL.GetColumValue(row5["SEGMENT19"]),
                      SEGMENT20 = CommonBAL.GetColumValue(row5["SEGMENT20"]),
                      SEGMENT21 = CommonBAL.GetColumValue(row5["SEGMENT21"]),
                      SEGMENT22 = CommonBAL.GetColumValue(row5["SEGMENT22"]),
                      SEGMENT23 = CommonBAL.GetColumValue(row5["SEGMENT23"]),
                      SEGMENT24 = CommonBAL.GetColumValue(row5["SEGMENT24"]),
                      SEGMENT25 = CommonBAL.GetColumValue(row5["SEGMENT25"]),
                      SEGMENT26 = CommonBAL.GetColumValue(row5["SEGMENT26"]),
                      SEGMENT27 = CommonBAL.GetColumValue(row5["SEGMENT27"]),
                      SEGMENT28 = CommonBAL.GetColumValue(row5["SEGMENT28"]),
                      SEGMENT29 = CommonBAL.GetColumValue(row5["SEGMENT29"]),
                      SEGMENT30 = CommonBAL.GetColumValue(row5["SEGMENT30"]),
                      WEB_PARAMETER_ID = CommonBAL.GetColumValue(row5["WEB_PARAMETER_ID"]),
                      TASK_CODE = CommonBAL.GetColumValue(row5["TASK_CODE"]),
                      TASK_DESC = CommonBAL.GetColumValue(row5["TASK_DESC"])
                    });
                  this._ExpenseDetailsBO.DISTBO = distboList;
                }
                if (dt_CC_PERSONAL.Rows.Count > 0)
                {
                  List<CCPersonalBO> ccPersonalBoList = new List<CCPersonalBO>();
                  foreach (DataRow row6 in (InternalDataCollectionBase) dt_CC_PERSONAL.Rows)
                    ccPersonalBoList.Add(new CCPersonalBO()
                    {
                      TRX_ID = CommonBAL.GetColumValue(row6["TRX_ID"]),
                      CARD_PROGRAM_ID = CommonBAL.GetColumValue(row6["CARD_PROGRAM_ID"]),
                      TRANSACTION_AMOUNT = CommonBAL.GetColumValue(row6["TRANSACTION_AMOUNT"]),
                      BILLED_AMOUNT = CommonBAL.GetColumValue(row6["BILLED_AMOUNT"]),
                      BILLED_CURRENCY_CODE = CommonBAL.GetColumValue(row6["BILLED_CURRENCY_CODE"]),
                      POSTED_AMOUNT = CommonBAL.GetColumValue(row6["POSTED_AMOUNT"]),
                      POSTED_CURRENCY_CODE = CommonBAL.GetColumValue(row6["POSTED_CURRENCY_CODE"]),
                      MERCHANT_NAME1 = CommonBAL.GetColumValue(row6["MERCHANT_NAME1"]),
                      FOLIO_TYPE = CommonBAL.GetColumValue(row6["FOLIO_TYPE"]),
                      CATEGORY = CommonBAL.GetColumValue(row6["CATEGORY"]),
                      REPORT_HEADER_ID = CommonBAL.GetColumValue(row6["REPORT_HEADER_ID"]),
                      CURRENCY_CONVERSION_RATE = CommonBAL.GetColumValue(row6["CURRENCY_CONVERSION_RATE"]),
                      TRANSACTION_DATE = CommonBAL.GetColumValue(row6["TRANSACTION_DATE"])
                    });
                  this._ExpenseDetailsBO.CCPersonalBO = ccPersonalBoList;
                }
                this._ExpenseDetailsBO.ReturnValue = 2000;
                this._ExpenseDetailsBO.CustomMessage = ConstantsBO.SuccessMessage;
              }
            }
            else
            {
              this._ExpenseDetailsBO.ReturnValue = -1011;
              this._ExpenseDetailsBO.Error = ConstantsBO.NoItemsFound;
              this._ExpenseDetailsBO.CustomMessage = ConstantsBO.NoItemsFound;
              this._ExpenseDetailsBO.User_ID = _IputExpenseBO.User_ID;
              this._ExpenseDetailsBO.ExceptionMessage = ConstantsBO.NoItemsFound;
              this._ExpenseDetailsBO.StackTrace = ConstantsBO.NoItemsFound;
            }
          }
          else
          {
            this._ExpenseDetailsBO.ReturnValue = -1000;
            this._ExpenseDetailsBO.CustomMessage = ConstantsBO.BlankUserID;
            return this._ExpenseDetailsBO;
          }
        }
      }
      catch (IOException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._ExpenseDetailsBO.ReturnValue = -1000;
        this._ExpenseDetailsBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._ExpenseDetailsBO.Error = ex.Message;
        this._ExpenseDetailsBO.ExceptionMessage = ex.Source;
        this._ExpenseDetailsBO.StackTrace = ex.StackTrace;
      }
      catch (FormatException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._ExpenseDetailsBO.ReturnValue = -1000;
        this._ExpenseDetailsBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._ExpenseDetailsBO.Error = ex.Message;
        this._ExpenseDetailsBO.ExceptionMessage = ex.Source;
        this._ExpenseDetailsBO.StackTrace = ex.StackTrace;
      }
      catch (TimeoutException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._ExpenseDetailsBO.ReturnValue = -1000;
        this._ExpenseDetailsBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._ExpenseDetailsBO.Error = ex.Message;
        this._ExpenseDetailsBO.ExceptionMessage = ex.Source;
        this._ExpenseDetailsBO.StackTrace = ex.StackTrace;
      }
      catch (SystemException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._ExpenseDetailsBO.ReturnValue = -1000;
        this._ExpenseDetailsBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._ExpenseDetailsBO.Error = ex.Message;
        this._ExpenseDetailsBO.ExceptionMessage = ex.Source;
        this._ExpenseDetailsBO.StackTrace = ex.StackTrace;
      }
      return this._ExpenseDetailsBO;
    }

    public ExpenseDetailsBO InProgressExpenseDetails(IputExpenseBO _IputExpenseBO)
    {
      this._ExpenseDetailsBO = new ExpenseDetailsBO();
      try
      {
        using (HostingEnvironment.Impersonate())
        {
          if (!string.IsNullOrEmpty(_IputExpenseBO.User_ID))
          {
            if (!ConstantsBO._regexLoginID.IsMatch(_IputExpenseBO.User_ID))
            {
              this._ExpenseDetailsBO.CustomMessage = ConstantsBO.UserIDIncorrectFormate;
              this._ExpenseDetailsBO.ReturnValue = -1000;
              return this._ExpenseDetailsBO;
            }
            if (!string.IsNullOrEmpty(_IputExpenseBO.REPORT_NUMBER) && !ConstantsBO._regexiExpenseInput.IsMatch(_IputExpenseBO.REPORT_NUMBER))
            {
              this._ExpenseDetailsBO.CustomMessage = ConstantsBO.ReportNumberIncorrectFormate;
              this._ExpenseDetailsBO.ReturnValue = -1000;
              return this._ExpenseDetailsBO;
            }
            DataTable dtLINEDetials = new DataTable();
            DataTable dataTable1 = new DataTable();
            DataTable dtDATE_RANGE = new DataTable();
            DataTable dtATTACHMENTS = new DataTable();
            DataTable dtLineATTACHMENTS = new DataTable();
            DataTable dtDIST = new DataTable();
            DataTable dt_CC_PERSONAL = new DataTable();
            string TRF_LOV = string.Empty;
            string TRF_OTHERS = string.Empty;
            this._ExpenseDetailsDAL = new ExpenseDetailsDAL();
            DataTable dataTable2 = this._ExpenseDetailsDAL.InProgressExpenseDetails(_IputExpenseBO, out dtLINEDetials, out dtDATE_RANGE, out dtATTACHMENTS, out dtLineATTACHMENTS, out dtDIST, out dt_CC_PERSONAL, out TRF_LOV, out TRF_OTHERS);
            if (dataTable2.Rows.Count > 0)
            {
              foreach (DataRow row1 in (InternalDataCollectionBase) dataTable2.Rows)
              {
                this._ExpenseDetailsBO = new ExpenseDetailsBO();
                this._ExpenseDetailsBO.User_ID = _IputExpenseBO.User_ID;
                this._ExpenseDetailsBO.EXPENSE_NUMBER = CommonBAL.GetColumValue(row1["INVOICE_NUM"]);
                this._ExpenseDetailsBO.PURPOSE = CommonBAL.GetColumValue(row1["DESCRIPTION"]);
                this._ExpenseDetailsBO.SUBMITTED_DATE = CommonBAL.GetColumValue(row1["REPORT_SUBMITTED_DATE"]);
                this._ExpenseDetailsBO.TRF_NUMBER = CommonBAL.GetColumValue(row1["ATTRIBUTE6"]);
                this._ExpenseDetailsBO.PROJECT_CODE = CommonBAL.GetColumValue(row1["ATTRIBUTE10"]);
                this._ExpenseDetailsBO.PROJECT_DESCRIPTION = CommonBAL.GetColumValue(row1["PROJECT_DESC"]);
                this._ExpenseDetailsBO.DELIVERY_LOCATION_CODE = CommonBAL.GetColumValue(row1["ATTRIBUTE1"]);
                this._ExpenseDetailsBO.DELIVERY_LOCATION = CommonBAL.GetColumValue(row1["LOCATION_DESC"]);
                this._ExpenseDetailsBO.REPORT_AMOUNT = CommonBAL.GetColumValue(row1["TOTAL"]);
                this._ExpenseDetailsBO.REPORT_AMOUNT_CURRENCY = CommonBAL.GetColumValue(row1["DEFAULT_CURRENCY_CODE"]);
                this._ExpenseDetailsBO.REIMBURSEMENT_AMOUNT = CommonBAL.GetColumValue(row1["AMT_DUE_EMPLOYEE"]);
                this._ExpenseDetailsBO.REIMBURSEMENT_AMOUNT_CURRENCY = CommonBAL.GetColumValue(row1["PAYMENT_CURRENCY_CODE"]);
                this._ExpenseDetailsBO.CURRENCY_CODE_NAME = CommonBAL.GetColumValue(row1["CURRENCY_CODE_NAME"]);
                this._ExpenseDetailsBO.REPORT_TYPE = CommonBAL.GetColumValue(row1["REPORT_TYPE"]);
                this._ExpenseDetailsBO.EXPENSE_REPORT_ID = CommonBAL.GetColumValue(row1["EXPENSE_REPORT_ID"]);
                this._ExpenseDetailsBO.ATTRIBUTE2 = CommonBAL.GetColumValue(row1["ATTRIBUTE2"]);
                this._ExpenseDetailsBO.TASK_CODE = CommonBAL.GetColumValue(row1["TASK_CODE"]);
                this._ExpenseDetailsBO.TASK_DESC = CommonBAL.GetColumValue(row1["TASK_DESC"]);
                this._ExpenseDetailsBO.ATTRIBUTE5 = CommonBAL.GetColumValue(row1["ATTRIBUTE5"]);
                this._ExpenseDetailsBO.P_SUBMITTED_BY = CommonBAL.GetColumValue(row1["ATTRIBUTE5"]);
                this._ExpenseDetailsBO.WEEK_END_DATE = CommonBAL.GetColumValue(row1["WEEK_END_DATE"]);
                this._ExpenseDetailsBO.P_TRF_LOV = TRF_LOV;
                this._ExpenseDetailsBO.P_TRF_OTHERS = TRF_OTHERS;
                if (dtATTACHMENTS.Rows.Count > 0)
                {
                  List<AttachmentBO> attachmentBoList = new List<AttachmentBO>();
                  foreach (DataRow row2 in (InternalDataCollectionBase) dtATTACHMENTS.Rows)
                    attachmentBoList.Add(new AttachmentBO()
                    {
                      DOCUMENT_ID = CommonBAL.GetColumValue(row2["DOCUMENT_ID"]),
                      ATTACHED_DOCUMENT_ID = CommonBAL.GetColumValue(row2["ATTACHED_DOCUMENT_ID"]),
                      FILE_NAME = CommonBAL.GetColumValue(row2["FILE_NAME"]),
                      DATATYPE_NAME = CommonBAL.GetColumValue(row2["DATATYPE_NAME"]),
                      FILE_ID = CommonBAL.GetColumValue(row2["FILE_ID"]),
                      LAST_UPDATE_DATE = CommonBAL.GetColumValue(row2["LAST_UPDATE_DATE"])
                    });
                  this._ExpenseDetailsBO.ExpenseAttachmentBO = attachmentBoList;
                }
                if (dtLineATTACHMENTS.Rows.Count > 0)
                {
                  List<AttachmentBO> attachmentBoList = new List<AttachmentBO>();
                  foreach (DataRow row3 in (InternalDataCollectionBase) dtLineATTACHMENTS.Rows)
                    attachmentBoList.Add(new AttachmentBO()
                    {
                      DOCUMENT_ID = CommonBAL.GetColumValue(row3["DOCUMENT_ID"]),
                      ATTACHED_DOCUMENT_ID = CommonBAL.GetColumValue(row3["ATTACHED_DOCUMENT_ID"]),
                      FILE_NAME = CommonBAL.GetColumValue(row3["FILE_NAME"]),
                      DATATYPE_NAME = CommonBAL.GetColumValue(row3["DATATYPE_NAME"]),
                      FILE_ID = CommonBAL.GetColumValue(row3["FILE_ID"]),
                      REPORT_LINE_ID = CommonBAL.GetColumValue(row3["REPORT_LINE_ID"]),
                      LAST_UPDATE_DATE = CommonBAL.GetColumValue(row3["LAST_UPDATE_DATE"])
                    });
                  this._ExpenseDetailsBO.ExpenseLineAttachmentBO = attachmentBoList;
                }
                if (dtLINEDetials.Rows.Count > 0)
                {
                  List<ExpenseLineBO> expenseLineBoList = new List<ExpenseLineBO>();
                  foreach (DataRow row4 in (InternalDataCollectionBase) dtLINEDetials.Rows)
                    expenseLineBoList.Add(new ExpenseLineBO()
                    {
                      RECEIPT_DATE = CommonBAL.GetColumValue(row4["START_EXPENSE_DATE"]),
                      EXPENSE_TYPE = CommonBAL.GetColumValue(row4["EXPENSE_TYPE"]),
                      RECEIPT_AMOUNT = CommonBAL.GetColumValue(row4["RECEIPT_CURRENCY_AMOUNT"]),
                      RECEIPT_AMOUNT_CURRENCY = CommonBAL.GetColumValue(row4["RECEIPT_CURRENCY_CODE"]),
                      REIMBURSABLE_AMOUNT = CommonBAL.GetColumValue(row4["AMOUNT"]),
                      REIMBURSABLE_AMOUNT_CURRENCY = CommonBAL.GetColumValue(row4["CURRENCY_CODE"]),
                      REPORT_LINE_ID = CommonBAL.GetColumValue(row4["REPORT_LINE_ID"]),
                      JUSTIFICATION = CommonBAL.GetColumValue(row4["JUSTIFICATION"]),
                      TASK_ID = CommonBAL.GetColumValue(row4["TASK_ID"]),
                      TASK_CODE = CommonBAL.GetColumValue(row4["TASK_CODE"]),
                      TASK_DESC = CommonBAL.GetColumValue(row4["TASK_DESC"]),
                      REPORT_DISTRIBUTION_ID = CommonBAL.GetColumValue(row4["REPORT_DISTRIBUTION_ID"]),
                      WEB_PARAMETER_ID = CommonBAL.GetColumValue(row4["WEB_PARAMETER_ID"]),
                      CURRENCY_CODE = CommonBAL.GetColumValue(row4["CURRENCY_CODE"]),
                      PAYMENT_METHOD = CommonBAL.GetColumValue(row4["PAYMENT_METHOD"]),
                      MERCHANT_NAME = CommonBAL.GetColumValue(row4["MERCHANT_NAME"]),
                      CREDIT_CARD_TRX_ID = CommonBAL.GetColumValue(row4["CREDIT_CARD_TRX_ID"]),
                      NUMBER_ATTENDEES = CommonBAL.GetColumValue(row4["NUMBER_ATTENDEES"]),
                      ATTENDEES = CommonBAL.GetColumValue(row4["ATTENDEES"]),
                      TRAVEL_TYPE = CommonBAL.GetColumValue(row4["TRAVEL_TYPE"]),
                      TICKET_CLASS_CODE = CommonBAL.GetColumValue(row4["TICKET_CLASS_CODE"]),
                      RECEIPT_CURRENCY_CODE = CommonBAL.GetColumValue(row4["RECEIPT_CURRENCY_CODE"]),
                      RECEIPT_CONVERSION_RATE = CommonBAL.GetColumValue(row4["RECEIPT_CONVERSION_RATE"]),
                      POLICY_VIOLATION_FLAG = CommonBAL.GetColumValue(row4["POLICY_VIOLATION_FLAG"]),
                      LOCATION = CommonBAL.GetColumValue(row4["LOCATION"]),
                      LOCATION_ID = CommonBAL.GetColumValue(row4["LOCATION_ID"]),
                      CATEGORY_CODE = CommonBAL.GetColumValue(row4["CATEGORY_CODE"]),
                      NUM_DAYS = CommonBAL.GetColumValue(row4["NUM_DAYS"])
                    });
                  this._ExpenseDetailsBO.ExpenseLineBO = expenseLineBoList;
                }
                if (dtDIST.Rows.Count > 0)
                {
                  List<DISTBO> distboList = new List<DISTBO>();
                  foreach (DataRow row5 in (InternalDataCollectionBase) dtDIST.Rows)
                    distboList.Add(new DISTBO()
                    {
                      REPORT_DISTRIBUTION_ID = CommonBAL.GetColumValue(row5["REPORT_DISTRIBUTION_ID"]),
                      REPORT_LINE_ID = CommonBAL.GetColumValue(row5["REPORT_LINE_ID"]),
                      REPORT_HEADER_ID = CommonBAL.GetColumValue(row5["REPORT_HEADER_ID"]),
                      SEQUENCE_NUM = CommonBAL.GetColumValue(row5["SEQUENCE_NUM"]),
                      ORG_ID = CommonBAL.GetColumValue(row5["ORG_ID"]),
                      CODE_COMBINATION_ID = CommonBAL.GetColumValue(row5["CODE_COMBINATION_ID"]),
                      ReimbursementAmount = CommonBAL.GetColumValue(row5["ReimbursementAmount"]),
                      PROJECT_ID = CommonBAL.GetColumValue(row5["PROJECT_ID"]),
                      TASK_ID = CommonBAL.GetColumValue(row5["TASK_ID"]),
                      AWARD_ID = CommonBAL.GetColumValue(row5["AWARD_ID"]),
                      EXPENDITURE_ORGANIZATION_ID = CommonBAL.GetColumValue(row5["EXPENDITURE_ORGANIZATION_ID"]),
                      PREPARER_MODIFIED_FLAG = CommonBAL.GetColumValue(row5["PREPARER_MODIFIED_FLAG"]),
                      COST_CENTER = CommonBAL.GetColumValue(row5["COST_CENTER"]),
                      SEGMENT1 = CommonBAL.GetColumValue(row5["SEGMENT1"]),
                      SEGMENT2 = CommonBAL.GetColumValue(row5["SEGMENT2"]),
                      SEGMENT3 = CommonBAL.GetColumValue(row5["SEGMENT3"]),
                      SEGMENT4 = CommonBAL.GetColumValue(row5["SEGMENT4"]),
                      SEGMENT5 = CommonBAL.GetColumValue(row5["SEGMENT5"]),
                      SEGMENT6 = CommonBAL.GetColumValue(row5["SEGMENT6"]),
                      SEGMENT7 = CommonBAL.GetColumValue(row5["SEGMENT7"]),
                      SEGMENT8 = CommonBAL.GetColumValue(row5["SEGMENT8"]),
                      SEGMENT9 = CommonBAL.GetColumValue(row5["SEGMENT9"]),
                      SEGMENT10 = CommonBAL.GetColumValue(row5["SEGMENT10"]),
                      SEGMENT11 = CommonBAL.GetColumValue(row5["SEGMENT11"]),
                      SEGMENT12 = CommonBAL.GetColumValue(row5["SEGMENT13"]),
                      SEGMENT13 = CommonBAL.GetColumValue(row5["SEGMENT13"]),
                      SEGMENT14 = CommonBAL.GetColumValue(row5["SEGMENT14"]),
                      SEGMENT15 = CommonBAL.GetColumValue(row5["SEGMENT15"]),
                      SEGMENT16 = CommonBAL.GetColumValue(row5["SEGMENT16"]),
                      SEGMENT17 = CommonBAL.GetColumValue(row5["SEGMENT17"]),
                      SEGMENT18 = CommonBAL.GetColumValue(row5["SEGMENT18"]),
                      SEGMENT19 = CommonBAL.GetColumValue(row5["SEGMENT19"]),
                      SEGMENT20 = CommonBAL.GetColumValue(row5["SEGMENT20"]),
                      SEGMENT21 = CommonBAL.GetColumValue(row5["SEGMENT21"]),
                      SEGMENT22 = CommonBAL.GetColumValue(row5["SEGMENT22"]),
                      SEGMENT23 = CommonBAL.GetColumValue(row5["SEGMENT23"]),
                      SEGMENT24 = CommonBAL.GetColumValue(row5["SEGMENT24"]),
                      SEGMENT25 = CommonBAL.GetColumValue(row5["SEGMENT25"]),
                      SEGMENT26 = CommonBAL.GetColumValue(row5["SEGMENT26"]),
                      SEGMENT27 = CommonBAL.GetColumValue(row5["SEGMENT27"]),
                      SEGMENT28 = CommonBAL.GetColumValue(row5["SEGMENT28"]),
                      SEGMENT29 = CommonBAL.GetColumValue(row5["SEGMENT29"]),
                      SEGMENT30 = CommonBAL.GetColumValue(row5["SEGMENT30"]),
                      WEB_PARAMETER_ID = CommonBAL.GetColumValue(row5["WEB_PARAMETER_ID"]),
                      TASK_CODE = CommonBAL.GetColumValue(row5["TASK_CODE"]),
                      TASK_DESC = CommonBAL.GetColumValue(row5["TASK_DESC"])
                    });
                  this._ExpenseDetailsBO.DISTBO = distboList;
                }
                if (dt_CC_PERSONAL.Rows.Count > 0)
                {
                  List<CCPersonalBO> ccPersonalBoList = new List<CCPersonalBO>();
                  foreach (DataRow row6 in (InternalDataCollectionBase) dt_CC_PERSONAL.Rows)
                    ccPersonalBoList.Add(new CCPersonalBO()
                    {
                      TRX_ID = CommonBAL.GetColumValue(row6["TRX_ID"]),
                      CARD_PROGRAM_ID = CommonBAL.GetColumValue(row6["CARD_PROGRAM_ID"]),
                      TRANSACTION_AMOUNT = CommonBAL.GetColumValue(row6["TRANSACTION_AMOUNT"]),
                      BILLED_AMOUNT = CommonBAL.GetColumValue(row6["BILLED_AMOUNT"]),
                      BILLED_CURRENCY_CODE = CommonBAL.GetColumValue(row6["BILLED_CURRENCY_CODE"]),
                      POSTED_AMOUNT = CommonBAL.GetColumValue(row6["POSTED_AMOUNT"]),
                      POSTED_CURRENCY_CODE = CommonBAL.GetColumValue(row6["POSTED_CURRENCY_CODE"]),
                      MERCHANT_NAME1 = CommonBAL.GetColumValue(row6["MERCHANT_NAME1"]),
                      FOLIO_TYPE = CommonBAL.GetColumValue(row6["FOLIO_TYPE"]),
                      CATEGORY = CommonBAL.GetColumValue(row6["CATEGORY"]),
                      REPORT_HEADER_ID = CommonBAL.GetColumValue(row6["REPORT_HEADER_ID"]),
                      CURRENCY_CONVERSION_RATE = CommonBAL.GetColumValue(row6["CURRENCY_CONVERSION_RATE"]),
                      TRANSACTION_DATE = CommonBAL.GetColumValue(row6["TRANSACTION_DATE"])
                    });
                  this._ExpenseDetailsBO.CCPersonalBO = ccPersonalBoList;
                }
                this._ExpenseDetailsBO.ReturnValue = 2000;
                this._ExpenseDetailsBO.CustomMessage = ConstantsBO.SuccessMessage;
              }
            }
            else
            {
              this._ExpenseDetailsBO.ReturnValue = -1011;
              this._ExpenseDetailsBO.Error = ConstantsBO.NoItemsFound;
              this._ExpenseDetailsBO.CustomMessage = ConstantsBO.NoItemsFound;
              this._ExpenseDetailsBO.User_ID = _IputExpenseBO.User_ID;
              this._ExpenseDetailsBO.ExceptionMessage = ConstantsBO.NoItemsFound;
              this._ExpenseDetailsBO.StackTrace = ConstantsBO.NoItemsFound;
            }
          }
          else
          {
            this._ExpenseDetailsBO.ReturnValue = -1000;
            this._ExpenseDetailsBO.CustomMessage = ConstantsBO.BlankUserID;
            return this._ExpenseDetailsBO;
          }
        }
      }
      catch (IOException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._ExpenseDetailsBO.ReturnValue = -1000;
        this._ExpenseDetailsBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._ExpenseDetailsBO.Error = ex.Message;
        this._ExpenseDetailsBO.ExceptionMessage = ex.Source;
        this._ExpenseDetailsBO.StackTrace = ex.StackTrace;
      }
      catch (FormatException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._ExpenseDetailsBO.ReturnValue = -1000;
        this._ExpenseDetailsBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._ExpenseDetailsBO.Error = ex.Message;
        this._ExpenseDetailsBO.ExceptionMessage = ex.Source;
        this._ExpenseDetailsBO.StackTrace = ex.StackTrace;
      }
      catch (TimeoutException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._ExpenseDetailsBO.ReturnValue = -1000;
        this._ExpenseDetailsBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._ExpenseDetailsBO.Error = ex.Message;
        this._ExpenseDetailsBO.ExceptionMessage = ex.Source;
        this._ExpenseDetailsBO.StackTrace = ex.StackTrace;
      }
      catch (SystemException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._ExpenseDetailsBO.ReturnValue = -1000;
        this._ExpenseDetailsBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._ExpenseDetailsBO.Error = ex.Message;
        this._ExpenseDetailsBO.ExceptionMessage = ex.Source;
        this._ExpenseDetailsBO.StackTrace = ex.StackTrace;
      }
      return this._ExpenseDetailsBO;
    }

    public ExpenseAttachmentDetailsBO GetiExpenseAttachments(
      IputAttachmentExpenseBO _IputAttachmentExpenseBO)
    {
            this._ExpenseAttachmentDetailsBO = new ExpenseAttachmentDetailsBO();
            string FileSavePath = ConfigurationManager.AppSettings["FileSavePath"].ToString();
            try
            {
                using (HostingEnvironment.Impersonate())
                {
                    if (!string.IsNullOrEmpty(_IputAttachmentExpenseBO.User_ID))
                    {
                        if (!ConstantsBO._regexLoginID.IsMatch(_IputAttachmentExpenseBO.User_ID))
                        {
                            _ExpenseAttachmentDetailsBO.CustomMessage = ConstantsBO.UserIDIncorrectFormate;//"Invalid Username(LAN ID)";
                            _ExpenseAttachmentDetailsBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.Exception;
                            return _ExpenseAttachmentDetailsBO;
                        }
                    }
                    else
                    {
                        _ExpenseAttachmentDetailsBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.Exception;
                        _ExpenseAttachmentDetailsBO.CustomMessage = ConstantsBO.BlankUserID;
                        return _ExpenseAttachmentDetailsBO;
                    }

                    if (!string.IsNullOrEmpty(_IputAttachmentExpenseBO.P_REPORT_NUMBER))
                    {
                        if (!ConstantsBO._regexiExpenseInput.IsMatch(_IputAttachmentExpenseBO.P_REPORT_NUMBER))
                        {
                            _ExpenseAttachmentDetailsBO.CustomMessage = ConstantsBO.ReportNumberIncorrectFormate;
                            _ExpenseAttachmentDetailsBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.Exception;
                            return _ExpenseAttachmentDetailsBO;
                        }
                    }

                    DataTable dtHeaderAttachments = new DataTable();
                    _ExpenseDetailsDAL = new ExpenseDetailsDAL();
                    DataTable dtLINEattachments = new DataTable();
                    _Logging.ManageDateLog("Start _ExpenseDetailsDAL.GetiExpenseAttachments");
                    dtHeaderAttachments = _ExpenseDetailsDAL.GetiExpenseAttachments(_IputAttachmentExpenseBO, out dtLINEattachments);
                    _Logging.ManageDateLog("End _ExpenseDetailsDAL.GetiExpenseAttachments");
                    /// EXPIRATION_DATE             DATE
                    /// FILE_CONTENT_TYPE           VARCHAR2(256 BYTE)
                    /// FILE_DATA                   BLOB
                    /// FILE_FORMAT                 VARCHAR2(10 BYTE)
                    /// FILE_ID                     NUMBER
                    /// FILE_NAME                   VARCHAR2(256 BYTE)
                    /// LANGUAGE                    VARCHAR2(4 BYTE)
                    /// ORACLE_CHARSET              VARCHAR2(30 BYTE)
                    /// PROGRAM_NAME                VARCHAR2(32 BYTE)
                    /// PROGRAM_TAG                 VARCHAR2(32 BYTE)
                    /// UPLOAD_DATE DATE            DATE
                    /// 
                    _Logging.ManageDateLog("dtHeaderAttachments Row Count"+dtHeaderAttachments.Rows.Count);

                    if (dtHeaderAttachments.Rows.Count > 0)
                    {
                        ///_ExpenseDetailsBO.ATTACHMENTS_FILE_NAME = "Under maintenance";
                        List<HeaderAttachmentBO> _HeaderAttachmentBOColl = new List<HeaderAttachmentBO>();
                        _Logging.ManageDateLog("Start Foreach Loop");

                        foreach (DataRow drATTACHMENT in dtHeaderAttachments.Rows)
                        {
                            HeaderAttachmentBO _HeaderAttachmentBO = new HeaderAttachmentBO();
                            //_HeaderAttachmentBO.EXPIRATION_DATE = CommonBAL.GetColumValue(drATTACHMENT["EXPIRATION_DATE"]);
                            _HeaderAttachmentBO.FILE_CONTENT_TYPE = CommonBAL.GetColumValue(drATTACHMENT["FILE_CONTENT_TYPE"]);
                            _HeaderAttachmentBO.FILE_NAME = CommonBAL.GetColumValue(drATTACHMENT["FILE_NAME"]);
                            _Logging.ManageDateLog("Start Encode File");

                            _HeaderAttachmentBO.FILE_NAME = HttpUtility.UrlEncode(_HeaderAttachmentBO.FILE_NAME);  // Added by Anil_20_Nov_2019 to handle the special character in Image URL
                            _Logging.ManageDateLog("End Encode File");
                            _Logging.ManageDateLog(drATTACHMENT["FILE_DATA"]?.ToString());
                            _Logging.ManageDateLog("Start Conversion");
                            byte[] bytes = (byte[])drATTACHMENT["FILE_DATA"];
                            _Logging.ManageDateLog("End Conversion");
                            _Logging.ManageDateLog(FileSavePath + _HeaderAttachmentBO.FILE_NAME);
                            if (File.Exists(FileSavePath + _HeaderAttachmentBO.FILE_NAME))
                            {
                                File.Delete(FileSavePath + _HeaderAttachmentBO.FILE_NAME);
                            }
                            _Logging.ManageDateLog("Start File Write");

                            File.WriteAllBytes(FileSavePath + _HeaderAttachmentBO.FILE_NAME, bytes);
                            _Logging.ManageDateLog("End File Write");
                            _Logging.ManageDateLog("Start Base64 Convert");

                            _HeaderAttachmentBO.FILE_DATA = Convert.ToBase64String(bytes);
                            _Logging.ManageDateLog("End Base64 Convert");

                            _HeaderAttachmentBO.FILE_FORMAT = CommonBAL.GetColumValue(drATTACHMENT["FILE_FORMAT"]);
                            _HeaderAttachmentBO.FILE_ID = CommonBAL.GetColumValue(drATTACHMENT["FILE_ID"]);
                            _HeaderAttachmentBO.LANGUAGE = CommonBAL.GetColumValue(drATTACHMENT["LANGUAGE"]);
                            _HeaderAttachmentBO.ORACLE_CHARSET = CommonBAL.GetColumValue(drATTACHMENT["ORACLE_CHARSET"]);
                            _HeaderAttachmentBO.PROGRAM_NAME = CommonBAL.GetColumValue(drATTACHMENT["PROGRAM_NAME"]);

                            // _HeaderAttachmentBO.PROGRAM_TAG = CommonBAL.GetColumValue(drATTACHMENT["PROGRAM_TAG"]);
                            _HeaderAttachmentBO.UPLOAD_DATE = CommonBAL.GetColumValue(drATTACHMENT["UPLOAD_DATE"]);

                            _HeaderAttachmentBOColl.Add(_HeaderAttachmentBO);
                        }
                        _ExpenseAttachmentDetailsBO.HeaderAttachmentColl = _HeaderAttachmentBOColl;
                        _Logging.ManageDateLog("End Foreach Loop");
                    }
                    else
                    {
                        _ExpenseAttachmentDetailsBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.NoItemsFound;
                        _ExpenseAttachmentDetailsBO.Error = ConstantsBO.NoItemsFound;
                        _ExpenseAttachmentDetailsBO.CustomMessage = ConstantsBO.NoItemsFound;
                        _ExpenseAttachmentDetailsBO.User_ID = _IputAttachmentExpenseBO.User_ID;
                        _ExpenseAttachmentDetailsBO.ExceptionMessage = ConstantsBO.NoItemsFound;
                        _ExpenseAttachmentDetailsBO.StackTrace = ConstantsBO.NoItemsFound;
                        //  _ExpenseDetailsBO = new List<DashboardBO>();
                        //_ExpenseDetailsBO.Add(_DashboardBO);
                    }
                }
            }
            //catch (Exception ex)
            //{
            //    _Logging.WriteLog(ex.Message.ToString());
            //    _ExpenseAttachmentDetailsBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.Exception;
            //    _ExpenseAttachmentDetailsBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
            //    _ExpenseAttachmentDetailsBO.Error = ex.Message;
            //    _ExpenseAttachmentDetailsBO.ExceptionMessage = ex.Source;
            //    _ExpenseAttachmentDetailsBO.StackTrace = ex.StackTrace;
            //    //_DashboardColl = new List<DashboardBO>();
            //    //_DashboardColl.Add(_DashboardBO);
            //}
            catch (IOException ex)
            {
                _Logging.WriteLog(ex.Message.ToString());
                _ExpenseAttachmentDetailsBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.Exception;
                _ExpenseAttachmentDetailsBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
                _ExpenseAttachmentDetailsBO.Error = ex.Message;
                _ExpenseAttachmentDetailsBO.ExceptionMessage = ex.Source;
                _ExpenseAttachmentDetailsBO.StackTrace = ex.StackTrace;
            }
            catch (FormatException ex)
            {
                _Logging.WriteLog(ex.Message.ToString());
                _ExpenseAttachmentDetailsBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.Exception;
                _ExpenseAttachmentDetailsBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
                _ExpenseAttachmentDetailsBO.Error = ex.Message;
                _ExpenseAttachmentDetailsBO.ExceptionMessage = ex.Source;
                _ExpenseAttachmentDetailsBO.StackTrace = ex.StackTrace;
            }
            catch (TimeoutException ex)
            {
                _Logging.WriteLog(ex.Message.ToString());
                _ExpenseAttachmentDetailsBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.Exception;
                _ExpenseAttachmentDetailsBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
                _ExpenseAttachmentDetailsBO.Error = ex.Message;
                _ExpenseAttachmentDetailsBO.ExceptionMessage = ex.Source;
                _ExpenseAttachmentDetailsBO.StackTrace = ex.StackTrace;
            }
            catch (SystemException ex)
            {
                _Logging.WriteLog(ex.Message.ToString());
                _ExpenseDetailsBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.Exception;
                _ExpenseDetailsBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
                _ExpenseDetailsBO.Error = ex.Message;
                _ExpenseDetailsBO.ExceptionMessage = ex.Source;
                _ExpenseDetailsBO.StackTrace = ex.StackTrace;
            }
            return _ExpenseAttachmentDetailsBO;
        }

        public List<DashboardBO> NotificationExpense(UserDetailsBO _UserDetailsBO)
    {
      this._DashboardBO = new DashboardBO();
      List<DashboardBO> dashboardBoList = new List<DashboardBO>();
      int i_Total_Records = 0;
      try
      {
        using (HostingEnvironment.Impersonate())
        {
          if (!string.IsNullOrEmpty(_UserDetailsBO.User_ID))
          {
            if (!ConstantsBO._regexLoginID.IsMatch(_UserDetailsBO.User_ID))
            {
              this._DashboardBO.CustomMessage = ConstantsBO.UserIDIncorrectFormate;
              this._DashboardBO.ReturnValue = -1000;
              dashboardBoList.Add(this._DashboardBO);
              return dashboardBoList;
            }
            DataTable dataTable1 = new DataTable();
            this._ExpenseDetailsDAL = new ExpenseDetailsDAL();
            _UserDetailsBO.User_ID = AntiXss.HtmlEncode(_UserDetailsBO.User_ID);
            DataTable dataTable2 = this._ExpenseDetailsDAL.NotificationExpense(_UserDetailsBO, out i_Total_Records);
            if (dataTable2 != null)
            {
              if (dataTable2.Rows.Count > 0)
              {
                foreach (DataRow row in (InternalDataCollectionBase) dataTable2.Rows)
                {
                  this._DashboardBO = new DashboardBO();
                  this._DashboardBO.User_ID = _UserDetailsBO.User_ID;
                  this._DashboardBO.FROM_USER = CommonBAL.GetColumValue(row["FROM_USER"]);
                  this._DashboardBO.SUBJECT = CommonBAL.GetColumValue(row["SUBJECT"]);
                  this._DashboardBO.DUE_DATE = CommonBAL.GetColumValue(row["DUE_DATE"]);
                  this._DashboardBO.SEND_DATE = CommonBAL.GetColumValue(row["BEGIN_DATE"]);
                  this._DashboardBO.MESSAGE_TYPE = CommonBAL.GetColumValue(row["MESSAGE_TYPE"]);
                  this._DashboardBO.Report_Number = CommonBAL.GetColumValue(row["REPORT_NUMBER"]);
                  this._DashboardBO.Total_Records = i_Total_Records;
                  this._DashboardBO.ReturnValue = 2000;
                  dashboardBoList.Add(this._DashboardBO);
                }
                if (dashboardBoList.Count <= 0)
                {
                  this._DashboardBO.ReturnValue = -1011;
                  this._DashboardBO.Error = ConstantsBO.NoItemsFound;
                  this._DashboardBO.CustomMessage = ConstantsBO.NoItemsFound;
                  this._DashboardBO.User_ID = _UserDetailsBO.User_ID;
                  this._DashboardBO.ExceptionMessage = ConstantsBO.NoItemsFound;
                  this._DashboardBO.StackTrace = ConstantsBO.NoItemsFound;
                  dashboardBoList = new List<DashboardBO>();
                  dashboardBoList.Add(this._DashboardBO);
                }
              }
              else
              {
                this._DashboardBO.ReturnValue = -1011;
                this._DashboardBO.Error = ConstantsBO.NoItemsFound;
                this._DashboardBO.CustomMessage = ConstantsBO.NoItemsFound;
                this._DashboardBO.User_ID = _UserDetailsBO.User_ID;
                this._DashboardBO.ExceptionMessage = ConstantsBO.NoItemsFound;
                this._DashboardBO.StackTrace = ConstantsBO.NoItemsFound;
                dashboardBoList = new List<DashboardBO>();
                dashboardBoList.Add(this._DashboardBO);
              }
            }
          }
        }
      }
      catch (IOException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._DashboardBO.ReturnValue = -1000;
        this._DashboardBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._DashboardBO.Error = ex.Message;
        this._DashboardBO.ExceptionMessage = ex.Source;
        this._DashboardBO.StackTrace = ex.StackTrace;
        dashboardBoList = new List<DashboardBO>();
        dashboardBoList.Add(this._DashboardBO);
      }
      catch (FormatException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._DashboardBO.ReturnValue = -1000;
        this._DashboardBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._DashboardBO.Error = ex.Message;
        this._DashboardBO.ExceptionMessage = ex.Source;
        this._DashboardBO.StackTrace = ex.StackTrace;
        dashboardBoList = new List<DashboardBO>();
        dashboardBoList.Add(this._DashboardBO);
      }
      catch (TimeoutException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._DashboardBO.ReturnValue = -1000;
        this._DashboardBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._DashboardBO.Error = ex.Message;
        this._DashboardBO.ExceptionMessage = ex.Source;
        this._DashboardBO.StackTrace = ex.StackTrace;
        dashboardBoList = new List<DashboardBO>();
        dashboardBoList.Add(this._DashboardBO);
      }
      catch (SystemException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._DashboardBO.ReturnValue = -1000;
        this._DashboardBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._DashboardBO.Error = ex.Message;
        this._DashboardBO.ExceptionMessage = ex.Source;
        this._DashboardBO.StackTrace = ex.StackTrace;
        dashboardBoList = new List<DashboardBO>();
        dashboardBoList.Add(this._DashboardBO);
      }
      return dashboardBoList;
    }

    public List<ProjectLOVBO> ProjectLOV(LOVBO _LOVBO)
    {
      List<ProjectLOVBO> projectLovboList = new List<ProjectLOVBO>();
      ProjectLOVBO projectLovbo = new ProjectLOVBO();
      int i_Total_Records = 0;
      try
      {
        using (HostingEnvironment.Impersonate())
        {
          if (!string.IsNullOrEmpty(_LOVBO.User_ID))
          {
            if (!ConstantsBO._regexLoginID.IsMatch(_LOVBO.User_ID))
            {
              projectLovbo.CustomMessage = ConstantsBO.UserIDIncorrectFormate;
              projectLovbo.ReturnValue = -1000;
              projectLovboList.Add(projectLovbo);
              return projectLovboList;
            }
            _LOVBO.User_ID = AntiXss.HtmlEncode(_LOVBO.User_ID);
          }
          _LOVBO.P_SEARCH = !string.IsNullOrEmpty(_LOVBO.P_SEARCH) ? AntiXss.HtmlEncode(_LOVBO.P_SEARCH) : string.Empty;
          DataTable dataTable1 = new DataTable();
          this._ExpenseDetailsDAL = new ExpenseDetailsDAL();
          DataTable dataTable2 = this._ExpenseDetailsDAL.ProjectLOV(_LOVBO, out i_Total_Records);
          if (dataTable2.Rows.Count > 0)
          {
            foreach (DataRow row in (InternalDataCollectionBase) dataTable2.Rows)
            {
              projectLovbo = new ProjectLOVBO();
              projectLovbo.User_ID = _LOVBO.User_ID;
              projectLovbo.PROJECT_CODE = CommonBAL.GetColumValue(row["PROJECT_CODE"]);
              projectLovbo.PROJECT_DESCRIPTION = CommonBAL.GetColumValue(row["PROJECT_DESC"]);
              projectLovbo.TASK_CODE = CommonBAL.GetColumValue(row["TASK_CODE"]);
              projectLovbo.TASK_NAME = CommonBAL.GetColumValue(row["TASK_NAME"]);
              projectLovbo.TASK_ID = CommonBAL.GetColumValue(row["TASK_ID"]);
              projectLovbo.P_REPORT_NUMBER = _LOVBO.P_REPORT_NUMBER;
              projectLovbo.Total_Records = i_Total_Records;
              projectLovbo.ReturnValue = 2000;
              projectLovboList.Add(projectLovbo);
            }
          }
          if (projectLovboList.Count == 0)
          {
            projectLovbo.ReturnValue = -1011;
            projectLovbo.Error = ConstantsBO.NoItemsFound;
            projectLovbo.CustomMessage = ConstantsBO.NoItemsFound;
            projectLovbo.User_ID = _LOVBO.User_ID;
            projectLovbo.ExceptionMessage = ConstantsBO.NoItemsFound;
            projectLovbo.StackTrace = ConstantsBO.NoItemsFound;
            projectLovboList = new List<ProjectLOVBO>();
            projectLovboList.Add(projectLovbo);
          }
        }
      }
      catch (IOException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        projectLovbo.ReturnValue = -1000;
        projectLovbo.CustomMessage = ConstantsBO.CustomExceptionMessage;
        projectLovbo.Error = ex.Message;
        projectLovbo.ExceptionMessage = ex.Source;
        projectLovbo.StackTrace = ex.StackTrace;
        projectLovboList = new List<ProjectLOVBO>();
        projectLovboList.Add(projectLovbo);
      }
      catch (FormatException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        projectLovbo.ReturnValue = -1000;
        projectLovbo.CustomMessage = ConstantsBO.CustomExceptionMessage;
        projectLovbo.Error = ex.Message;
        projectLovbo.ExceptionMessage = ex.Source;
        projectLovbo.StackTrace = ex.StackTrace;
        projectLovboList = new List<ProjectLOVBO>();
        projectLovboList.Add(projectLovbo);
      }
      catch (TimeoutException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        projectLovbo.ReturnValue = -1000;
        projectLovbo.CustomMessage = ConstantsBO.CustomExceptionMessage;
        projectLovbo.Error = ex.Message;
        projectLovbo.ExceptionMessage = ex.Source;
        projectLovbo.StackTrace = ex.StackTrace;
        projectLovboList = new List<ProjectLOVBO>();
        projectLovboList.Add(projectLovbo);
      }
      catch (SystemException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        projectLovbo.ReturnValue = -1000;
        projectLovbo.CustomMessage = ConstantsBO.CustomExceptionMessage;
        projectLovbo.Error = ex.Message;
        projectLovbo.ExceptionMessage = ex.Source;
        projectLovbo.StackTrace = ex.StackTrace;
        projectLovboList = new List<ProjectLOVBO>();
        projectLovboList.Add(projectLovbo);
      }
      return projectLovboList;
    }

    public List<iExpense.Models.TaskLOV> TaskLOV(LOVBO _LOVBO)
    {
      List<iExpense.Models.TaskLOV> taskLovList = new List<iExpense.Models.TaskLOV>();
      iExpense.Models.TaskLOV taskLov = new iExpense.Models.TaskLOV();
      int i_Total_Records = 0;
      try
      {
        using (HostingEnvironment.Impersonate())
        {
          if (!string.IsNullOrEmpty(_LOVBO.User_ID))
          {
            if (!ConstantsBO._regexLoginID.IsMatch(_LOVBO.User_ID))
            {
              taskLov.CustomMessage = ConstantsBO.UserIDIncorrectFormate;
              taskLov.ReturnValue = -1000;
              taskLovList.Add(taskLov);
              return taskLovList;
            }
            _LOVBO.User_ID = AntiXss.HtmlEncode(_LOVBO.User_ID);
            if (!string.IsNullOrEmpty(_LOVBO.P_REPORT_NUMBER))
            {
              if (!ConstantsBO._regexiExpenseInput.IsMatch(_LOVBO.P_REPORT_NUMBER))
              {
                taskLov.CustomMessage = ConstantsBO.Incorrect_P_REPORT_NUMBER;
                taskLov.ReturnValue = -1000;
                taskLovList.Add(taskLov);
                return taskLovList;
              }
              _LOVBO.P_REPORT_NUMBER = AntiXss.HtmlEncode(_LOVBO.P_REPORT_NUMBER);
              if (!string.IsNullOrEmpty(_LOVBO.P_PROJECT_NUMBER))
              {
                if (!ConstantsBO._regexiExpenseInput.IsMatch(_LOVBO.P_PROJECT_NUMBER))
                {
                  taskLov.CustomMessage = ConstantsBO.Incorrect_P_PROJECT_NUMBER;
                  taskLov.ReturnValue = -1000;
                  taskLovList.Add(taskLov);
                  return taskLovList;
                }
                _LOVBO.P_PROJECT_NUMBER = AntiXss.HtmlEncode(_LOVBO.P_PROJECT_NUMBER);
                _LOVBO.P_SEARCH = !string.IsNullOrEmpty(_LOVBO.P_SEARCH) ? AntiXss.HtmlEncode(_LOVBO.P_SEARCH) : string.Empty;
                DataTable dataTable1 = new DataTable();
                this._ExpenseDetailsDAL = new ExpenseDetailsDAL();
                DataTable dataTable2 = this._ExpenseDetailsDAL.TaskLOV(_LOVBO, out i_Total_Records);
                if (dataTable2.Rows.Count > 0)
                {
                  foreach (DataRow row in (InternalDataCollectionBase) dataTable2.Rows)
                  {
                    taskLov = new iExpense.Models.TaskLOV();
                    taskLov.User_ID = _LOVBO.User_ID;
                    taskLov.TASK_ID = CommonBAL.GetColumValue(row["TASK_ID"]);
                    taskLov.TASK_CODE = CommonBAL.GetColumValue(row["TASK_NUMBER"]);
                    taskLov.TASK_DESCRIPTION = CommonBAL.GetColumValue(row["TASK_NAME"]);
                    taskLov.P_REPORT_NUMBER = _LOVBO.P_REPORT_NUMBER;
                    taskLov.P_PROJECT_NUMBER = _LOVBO.P_PROJECT_NUMBER;
                    taskLov.Total_Records = i_Total_Records;
                    taskLov.ReturnValue = 2000;
                    taskLovList.Add(taskLov);
                  }
                }
                if (taskLovList.Count == 0)
                {
                  taskLov.ReturnValue = -1011;
                  taskLov.Error = ConstantsBO.NoItemsFound;
                  taskLov.CustomMessage = ConstantsBO.NoItemsFound;
                  taskLov.User_ID = _LOVBO.User_ID;
                  taskLov.ExceptionMessage = ConstantsBO.NoItemsFound;
                  taskLov.StackTrace = ConstantsBO.NoItemsFound;
                  taskLovList = new List<iExpense.Models.TaskLOV>();
                  taskLovList.Add(taskLov);
                }
              }
              else
              {
                taskLov.ReturnValue = -1000;
                taskLov.CustomMessage = ConstantsBO.Blank_P_PROJECT_NUMBER;
                taskLovList.Add(taskLov);
                return taskLovList;
              }
            }
            else
            {
              taskLov.ReturnValue = -1000;
              taskLov.CustomMessage = ConstantsBO.Blank_P_REPORT_NUMBER;
              taskLovList.Add(taskLov);
              return taskLovList;
            }
          }
          else
          {
            taskLov.ReturnValue = -1000;
            taskLov.CustomMessage = ConstantsBO.BlankUserID;
            taskLovList.Add(taskLov);
            return taskLovList;
          }
        }
      }
      catch (IOException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        taskLov.ReturnValue = -1000;
        taskLov.CustomMessage = ConstantsBO.CustomExceptionMessage;
        taskLov.Error = ex.Message;
        taskLov.ExceptionMessage = ex.Source;
        taskLov.StackTrace = ex.StackTrace;
        taskLovList = new List<iExpense.Models.TaskLOV>();
        taskLovList.Add(taskLov);
      }
      catch (FormatException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        taskLov.ReturnValue = -1000;
        taskLov.CustomMessage = ConstantsBO.CustomExceptionMessage;
        taskLov.Error = ex.Message;
        taskLov.ExceptionMessage = ex.Source;
        taskLov.StackTrace = ex.StackTrace;
        taskLovList = new List<iExpense.Models.TaskLOV>();
        taskLovList.Add(taskLov);
      }
      catch (TimeoutException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        taskLov.ReturnValue = -1000;
        taskLov.CustomMessage = ConstantsBO.CustomExceptionMessage;
        taskLov.Error = ex.Message;
        taskLov.ExceptionMessage = ex.Source;
        taskLov.StackTrace = ex.StackTrace;
        taskLovList = new List<iExpense.Models.TaskLOV>();
        taskLovList.Add(taskLov);
      }
      catch (SystemException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        taskLov.ReturnValue = -1000;
        taskLov.CustomMessage = ConstantsBO.CustomExceptionMessage;
        taskLov.Error = ex.Message;
        taskLov.ExceptionMessage = ex.Source;
        taskLov.StackTrace = ex.StackTrace;
        taskLovList = new List<iExpense.Models.TaskLOV>();
        taskLovList.Add(taskLov);
      }
      return taskLovList;
    }

    public List<iExpense.Models.LocationLOV> LocationLOV(LOVBO _LOVBO)
    {
      List<iExpense.Models.LocationLOV> locationLovList = new List<iExpense.Models.LocationLOV>();
      iExpense.Models.LocationLOV locationLov = new iExpense.Models.LocationLOV();
      int i_Total_Records = 0;
      try
      {
        using (HostingEnvironment.Impersonate())
        {
          DataTable dataTable1 = new DataTable();
          this._ExpenseDetailsDAL = new ExpenseDetailsDAL();
          DataTable dataTable2 = this._ExpenseDetailsDAL.LocationLOV(_LOVBO, out i_Total_Records);
          if (dataTable2.Rows.Count > 0)
          {
            foreach (DataRow row in (InternalDataCollectionBase) dataTable2.Rows)
            {
              locationLov = new iExpense.Models.LocationLOV();
              locationLov.User_ID = _LOVBO.User_ID;
              locationLov.LOCATION_CODE = CommonBAL.GetColumValue(row["Location_code"]);
              locationLov.LOCATION_NAME = CommonBAL.GetColumValue(row["Location_DESC"]);
              locationLov.P_REPORT_NUMBER = _LOVBO.P_REPORT_NUMBER;
              locationLov.Total_Records = i_Total_Records;
              locationLov.ReturnValue = 2000;
              locationLovList.Add(locationLov);
            }
          }
          if (locationLovList.Count == 0)
          {
            locationLov.ReturnValue = -1011;
            locationLov.Error = ConstantsBO.NoItemsFound;
            locationLov.CustomMessage = ConstantsBO.NoItemsFound;
            locationLov.User_ID = _LOVBO.User_ID;
            locationLov.ExceptionMessage = ConstantsBO.NoItemsFound;
            locationLov.StackTrace = ConstantsBO.NoItemsFound;
            locationLovList = new List<iExpense.Models.LocationLOV>();
            locationLovList.Add(locationLov);
          }
        }
      }
      catch (IOException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        locationLov.ReturnValue = -1000;
        locationLov.CustomMessage = ConstantsBO.CustomExceptionMessage;
        locationLov.Error = ex.Message;
        locationLov.ExceptionMessage = ex.Source;
        locationLov.StackTrace = ex.StackTrace;
        locationLovList = new List<iExpense.Models.LocationLOV>();
        locationLovList.Add(locationLov);
      }
      catch (FormatException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        locationLov.ReturnValue = -1000;
        locationLov.CustomMessage = ConstantsBO.CustomExceptionMessage;
        locationLov.Error = ex.Message;
        locationLov.ExceptionMessage = ex.Source;
        locationLov.StackTrace = ex.StackTrace;
        locationLovList = new List<iExpense.Models.LocationLOV>();
        locationLovList.Add(locationLov);
      }
      catch (TimeoutException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        locationLov.ReturnValue = -1000;
        locationLov.CustomMessage = ConstantsBO.CustomExceptionMessage;
        locationLov.Error = ex.Message;
        locationLov.ExceptionMessage = ex.Source;
        locationLov.StackTrace = ex.StackTrace;
        locationLovList = new List<iExpense.Models.LocationLOV>();
        locationLovList.Add(locationLov);
      }
      catch (SystemException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        locationLov.ReturnValue = -1000;
        locationLov.CustomMessage = ConstantsBO.CustomExceptionMessage;
        locationLov.Error = ex.Message;
        locationLov.ExceptionMessage = ex.Source;
        locationLov.StackTrace = ex.StackTrace;
        locationLovList = new List<iExpense.Models.LocationLOV>();
        locationLovList.Add(locationLov);
      }
      return locationLovList;
    }
  }
}
