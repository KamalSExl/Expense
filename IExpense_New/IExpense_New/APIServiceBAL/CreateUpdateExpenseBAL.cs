// Decompiled with JetBrains decompiler
// Type: iExpense.APIServiceBAL.CreateUpdateExpenseBAL
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using iExpense.APIServiceDAL;
using iExpense.Logging;
using iExpense.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web.Hosting;

namespace iExpense.APIServiceBAL
{
  public class CreateUpdateExpenseBAL
  {
    private ILogging _Logging;
    private ExpenseDetailsBO _ExpenseDetailsBO;
    private CreateUpdateExpenseBO _CreateUpdateExpenseBO;
    private HeaderLOVsBO _HeaderLOVsBO;
    private ExpenseLineLOVBO _ExpenseLineLOVBO;
    private CreateUpdateExpenseDetailsDAL _CreateUpdateExpenseDetailsDAL;
    private CreateUpdateExpenseBAL _InsertExpenseDetailsBAL;
    private CommonOutputBO _CommonOutputBO;

    public CreateUpdateExpenseBAL()
    {
      this._Logging = (ILogging) new Logger();
      this._CreateUpdateExpenseDetailsDAL = new CreateUpdateExpenseDetailsDAL();
    }

    public ExpenseDetailsBO InsertUpdateExpenseDetails(CreateUpdateExpenseBO _InsertUpdateExpenseBO)
    {
      this._ExpenseDetailsBO = new ExpenseDetailsBO();
      try
      {
        using (HostingEnvironment.Impersonate())
        {
          if (!string.IsNullOrEmpty(_InsertUpdateExpenseBO.User_ID))
          {
            if (!ConstantsBO._regexLoginID.IsMatch(_InsertUpdateExpenseBO.User_ID))
            {
              this._ExpenseDetailsBO.CustomMessage = ConstantsBO.UserIDIncorrectFormate;
              this._ExpenseDetailsBO.ReturnValue = -1000;
              return this._ExpenseDetailsBO;
            }
            if (!string.IsNullOrEmpty(_InsertUpdateExpenseBO.P_REPORT_NUMBER) && !ConstantsBO._regexiExpenseInput.IsMatch(_InsertUpdateExpenseBO.P_REPORT_NUMBER))
            {
              this._ExpenseDetailsBO.CustomMessage = ConstantsBO.ReportNumberIncorrectFormate;
              this._ExpenseDetailsBO.ReturnValue = -1000;
              return this._ExpenseDetailsBO;
            }
            List<SaveLineBO> _LineBOColl = new List<SaveLineBO>();
            DALReturnBO dalReturnBo1 = new DALReturnBO();
            DALReturnBO dalReturnBo2 = this._CreateUpdateExpenseDetailsDAL.InsertUpdateExpenseDetails(_InsertUpdateExpenseBO, _LineBOColl);
            if (dalReturnBo2.P_STATUS.ToLower() == "success")
            {
              this._ExpenseDetailsBO.ReturnValue = 2000;
              this._ExpenseDetailsBO.CustomMessage = dalReturnBo2.P_ERROR_MSG;
              this._ExpenseDetailsBO.CustomMessageLine = "";
              this._ExpenseDetailsBO.P_REPORT_NUMBER = dalReturnBo2.P_REPORT_NUMBER;
              this._ExpenseDetailsBO.P_REPORT_HEADER_ID = dalReturnBo2.P_REPORT_HEADER_ID;
              this._ExpenseDetailsBO.P_TRF_CHK = dalReturnBo2.P_TRF_CHK;
            }
            else
            {
              this._ExpenseDetailsBO.ReturnValue = -1000;
              this._ExpenseDetailsBO.Error = ConstantsBO.CustomExceptionMessage;
              this._ExpenseDetailsBO.CustomMessage = dalReturnBo2.P_ERROR_MSG;
              this._ExpenseDetailsBO.CustomMessageLine = dalReturnBo2.CustomMessageLine;
              this._ExpenseDetailsBO.User_ID = _InsertUpdateExpenseBO.User_ID;
              this._ExpenseDetailsBO.ExceptionMessage = dalReturnBo2.P_STATUS;
              this._ExpenseDetailsBO.StackTrace = dalReturnBo2.P_ERROR_MSG;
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
        this._ExpenseDetailsBO.CustomMessageLine = "";
        this._ExpenseDetailsBO.Error = ex.Message;
        this._ExpenseDetailsBO.ExceptionMessage = ex.Source;
        this._ExpenseDetailsBO.StackTrace = ex.StackTrace;
      }
      catch (FormatException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._ExpenseDetailsBO.ReturnValue = -1000;
        this._ExpenseDetailsBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._ExpenseDetailsBO.CustomMessageLine = "";
        this._ExpenseDetailsBO.Error = ex.Message;
        this._ExpenseDetailsBO.ExceptionMessage = ex.Source;
        this._ExpenseDetailsBO.StackTrace = ex.StackTrace;
      }
      catch (TimeoutException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._ExpenseDetailsBO.ReturnValue = -1000;
        this._ExpenseDetailsBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._ExpenseDetailsBO.CustomMessageLine = "";
        this._ExpenseDetailsBO.Error = ex.Message;
        this._ExpenseDetailsBO.ExceptionMessage = ex.Source;
        this._ExpenseDetailsBO.StackTrace = ex.StackTrace;
      }
      catch (SystemException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._ExpenseDetailsBO.ReturnValue = -1000;
        this._ExpenseDetailsBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._ExpenseDetailsBO.CustomMessageLine = "";
        this._ExpenseDetailsBO.Error = ex.Message;
        this._ExpenseDetailsBO.ExceptionMessage = ex.Source;
        this._ExpenseDetailsBO.StackTrace = ex.StackTrace;
      }
      return this._ExpenseDetailsBO;
    }

    public HeaderLOVsBO HeaderLOVs(IputExpenseBO _IputExpenseBO)
    {
      this._HeaderLOVsBO = new HeaderLOVsBO();
      try
      {
        using (HostingEnvironment.Impersonate())
        {
          if (!string.IsNullOrEmpty(_IputExpenseBO.User_ID))
          {
            if (!ConstantsBO._regexLoginID.IsMatch(_IputExpenseBO.User_ID))
            {
              this._HeaderLOVsBO.CustomMessage = ConstantsBO.UserIDIncorrectFormate;
              this._HeaderLOVsBO.ReturnValue = -1000;
              return this._HeaderLOVsBO;
            }
            DataTable dtEXPENSE_TEMPLATE = new DataTable();
            DataTable dtCURRENCY = new DataTable();
            DataTable dtCURRENCY_INTL = new DataTable();
            this._HeaderLOVsBO = this._CreateUpdateExpenseDetailsDAL.HeaderLOVs(_IputExpenseBO, out dtEXPENSE_TEMPLATE, out dtCURRENCY, out dtCURRENCY_INTL);
            if (dtEXPENSE_TEMPLATE.Rows.Count > 0)
            {
              if (dtEXPENSE_TEMPLATE.Rows.Count > 0)
              {
                List<REPORT> reportList = new List<REPORT>();
                foreach (DataRow row in (InternalDataCollectionBase) dtEXPENSE_TEMPLATE.Rows)
                  reportList.Add(new REPORT()
                  {
                    EXPENSE_REPORT_ID = CommonBAL.GetColumValue(row["EXPENSE_REPORT_ID"]),
                    REPORT_TYPE = CommonBAL.GetColumValue(row["REPORT_TYPE"])
                  });
                this._HeaderLOVsBO.REPORTColl = reportList;
              }
              if (dtCURRENCY.Rows.Count > 0)
              {
                List<CURRENCY> currencyList = new List<CURRENCY>();
                foreach (DataRow row in (InternalDataCollectionBase) dtCURRENCY.Rows)
                  currencyList.Add(new CURRENCY()
                  {
                    CURRENCY_CODE = CommonBAL.GetColumValue(row["CURRENCY_CODE"]),
                    CURRENCY_CODE_NAME = CommonBAL.GetColumValue(row["CURRENCY_CODE_NAME"])
                  });
                this._HeaderLOVsBO.CURRENCYColl = currencyList;
              }
              if (dtCURRENCY_INTL.Rows.Count > 0)
              {
                List<CURRENCY> currencyList = new List<CURRENCY>();
                foreach (DataRow row in (InternalDataCollectionBase) dtCURRENCY_INTL.Rows)
                  currencyList.Add(new CURRENCY()
                  {
                    CURRENCY_CODE = CommonBAL.GetColumValue(row["CURRENCY_CODE"]),
                    CURRENCY_CODE_NAME = CommonBAL.GetColumValue(row["CURRENCY_CODE_NAME"])
                  });
                this._HeaderLOVsBO.CURRENCYColl_INTL = currencyList;
              }
              this._HeaderLOVsBO.ReturnValue = 2000;
              this._HeaderLOVsBO.CustomMessage = ConstantsBO.SuccessMessage;
            }
            else
            {
              this._HeaderLOVsBO.ReturnValue = -1011;
              this._HeaderLOVsBO.Error = ConstantsBO.NoItemsFound;
              this._HeaderLOVsBO.CustomMessage = ConstantsBO.NoItemsFound;
              this._HeaderLOVsBO.User_ID = _IputExpenseBO.User_ID;
              this._HeaderLOVsBO.ExceptionMessage = ConstantsBO.NoItemsFound;
              this._HeaderLOVsBO.StackTrace = ConstantsBO.NoItemsFound;
            }
          }
          else
          {
            this._HeaderLOVsBO.ReturnValue = -1000;
            this._HeaderLOVsBO.CustomMessage = ConstantsBO.BlankUserID;
            return this._HeaderLOVsBO;
          }
        }
      }
      catch (IOException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._HeaderLOVsBO.ReturnValue = -1000;
        this._HeaderLOVsBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._HeaderLOVsBO.Error = ex.Message;
        this._HeaderLOVsBO.ExceptionMessage = ex.Source;
        this._HeaderLOVsBO.StackTrace = ex.StackTrace;
      }
      catch (FormatException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._HeaderLOVsBO.ReturnValue = -1000;
        this._HeaderLOVsBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._HeaderLOVsBO.Error = ex.Message;
        this._HeaderLOVsBO.ExceptionMessage = ex.Source;
        this._HeaderLOVsBO.StackTrace = ex.StackTrace;
      }
      catch (TimeoutException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._HeaderLOVsBO.ReturnValue = -1000;
        this._HeaderLOVsBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._HeaderLOVsBO.Error = ex.Message;
        this._HeaderLOVsBO.ExceptionMessage = ex.Source;
        this._HeaderLOVsBO.StackTrace = ex.StackTrace;
      }
      catch (SystemException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._HeaderLOVsBO.ReturnValue = -1000;
        this._HeaderLOVsBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._HeaderLOVsBO.Error = ex.Message;
        this._HeaderLOVsBO.ExceptionMessage = ex.Source;
        this._HeaderLOVsBO.StackTrace = ex.StackTrace;
      }
      return this._HeaderLOVsBO;
    }

    public ExpenseLineLOVBO ExpenseLineLOV(IputExpenseBO _IputExpenseBO)
    {
      this._ExpenseLineLOVBO = new ExpenseLineLOVBO();
      try
      {
        using (HostingEnvironment.Impersonate())
        {
          if (!string.IsNullOrEmpty(_IputExpenseBO.User_ID))
          {
            if (!ConstantsBO._regexLoginID.IsMatch(_IputExpenseBO.User_ID))
            {
              this._ExpenseLineLOVBO.CustomMessage = ConstantsBO.UserIDIncorrectFormate;
              this._ExpenseLineLOVBO.ReturnValue = -1000;
              return this._ExpenseLineLOVBO;
            }
            DataTable dtEXPENSE_TEMPLATE = new DataTable();
            DALReturnBO dalReturnBo = new DALReturnBO();
            dalReturnBo = this._CreateUpdateExpenseDetailsDAL.ExpenseLineLOV(_IputExpenseBO, out dtEXPENSE_TEMPLATE);
            if (dtEXPENSE_TEMPLATE.Rows.Count > 0)
            {
              if (dtEXPENSE_TEMPLATE.Rows.Count > 0)
              {
                List<LineLOV> lineLovList = new List<LineLOV>();
                foreach (DataRow row in (InternalDataCollectionBase) dtEXPENSE_TEMPLATE.Rows)
                  lineLovList.Add(new LineLOV()
                  {
                    PARAMETER_ID = CommonBAL.GetColumValue(row["PARAMETER_ID"]),
                    WEB_PROMPT = CommonBAL.GetColumValue(row["WEB_PROMPT"]),
                    ITEM_DESCRIPTION = CommonBAL.GetColumValue(row["ITEM_DESCRIPTION"]),
                    LINE_TYPE_LOOKUP_CODE = CommonBAL.GetColumValue(row["LINE_TYPE_LOOKUP_CODE"]),
                    PA_EXPENDITURE_TYPE = CommonBAL.GetColumValue(row["PA_EXPENDITURE_TYPE"]),
                    COMPANY_POLICY_ID = CommonBAL.GetColumValue(row["COMPANY_POLICY_ID"]),
                    CATEGORY_CODE = CommonBAL.GetColumValue(row["CATEGORY_CODE"])
                  });
                this._ExpenseLineLOVBO.LineLOVColl = lineLovList;
              }
              this._ExpenseLineLOVBO.ReturnValue = 2000;
              this._ExpenseLineLOVBO.CustomMessage = ConstantsBO.SuccessMessage;
            }
            else
            {
              this._ExpenseLineLOVBO.ReturnValue = -1011;
              this._ExpenseLineLOVBO.Error = ConstantsBO.NoItemsFound;
              this._ExpenseLineLOVBO.CustomMessage = ConstantsBO.NoItemsFound;
              this._ExpenseLineLOVBO.User_ID = _IputExpenseBO.User_ID;
              this._ExpenseLineLOVBO.ExceptionMessage = ConstantsBO.NoItemsFound;
              this._ExpenseLineLOVBO.StackTrace = ConstantsBO.NoItemsFound;
            }
          }
          else
          {
            this._ExpenseLineLOVBO.ReturnValue = -1000;
            this._ExpenseLineLOVBO.CustomMessage = ConstantsBO.BlankUserID;
            return this._ExpenseLineLOVBO;
          }
        }
      }
      catch (IOException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._ExpenseLineLOVBO.ReturnValue = -1000;
        this._ExpenseLineLOVBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._ExpenseLineLOVBO.Error = ex.Message;
        this._ExpenseLineLOVBO.ExceptionMessage = ex.Source;
        this._ExpenseLineLOVBO.StackTrace = ex.StackTrace;
      }
      catch (FormatException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._ExpenseLineLOVBO.ReturnValue = -1000;
        this._ExpenseLineLOVBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._ExpenseLineLOVBO.Error = ex.Message;
        this._ExpenseLineLOVBO.ExceptionMessage = ex.Source;
        this._ExpenseLineLOVBO.StackTrace = ex.StackTrace;
      }
      catch (TimeoutException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._ExpenseLineLOVBO.ReturnValue = -1000;
        this._ExpenseLineLOVBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._ExpenseLineLOVBO.Error = ex.Message;
        this._ExpenseLineLOVBO.ExceptionMessage = ex.Source;
        this._ExpenseLineLOVBO.StackTrace = ex.StackTrace;
      }
      catch (SystemException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._ExpenseLineLOVBO.ReturnValue = -1000;
        this._ExpenseLineLOVBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._ExpenseLineLOVBO.Error = ex.Message;
        this._ExpenseLineLOVBO.ExceptionMessage = ex.Source;
        this._ExpenseLineLOVBO.StackTrace = ex.StackTrace;
      }
      return this._ExpenseLineLOVBO;
    }

    public CommonOutputBO CreateUpdateLines(List<CreateLineBO> _CreateLineBOColl)
    {
      this._CommonOutputBO = new CommonOutputBO();
      try
      {
        using (HostingEnvironment.Impersonate())
        {
          foreach (CreateLineBO createLineBo in _CreateLineBOColl)
          {
            if (!string.IsNullOrEmpty(createLineBo.User_ID))
            {
              if (!ConstantsBO._regexLoginID.IsMatch(createLineBo.User_ID))
              {
                this._CommonOutputBO.CustomMessage = ConstantsBO.UserIDIncorrectFormate;
                this._CommonOutputBO.ReturnValue = -1000;
                return this._CommonOutputBO;
              }
            }
            else
            {
              this._CommonOutputBO.ReturnValue = -1000;
              this._CommonOutputBO.CustomMessage = ConstantsBO.BlankUserID;
              return this._CommonOutputBO;
            }
          }
          DALReturnBO dalReturnBo = new DALReturnBO();
          DALReturnBO updateLines = this._CreateUpdateExpenseDetailsDAL.CreateUpdateLines(_CreateLineBOColl);
          if (updateLines.P_STATUS.ToLower() == "success")
          {
            this._CommonOutputBO.ReturnValue = 2000;
            this._CommonOutputBO.CustomMessage = updateLines.P_ERROR_MSG;
            this._CommonOutputBO.P_REPORT_LINE_ID = updateLines.P_REPORT_LINE_ID;
            this._CommonOutputBO.P_REPORT_DISTRIBUTION_ID = updateLines.P_REPORT_DISTRIBUTION_ID;
            this._CommonOutputBO.P_RECEIPT_AMOUNT = updateLines.P_RECEIPT_AMOUNT;
          }
          else
          {
            this._CommonOutputBO.ReturnValue = -1000;
            this._CommonOutputBO.Error = ConstantsBO.CustomExceptionMessage;
            this._CommonOutputBO.CustomMessage = updateLines.P_ERROR_MSG;
            this._CommonOutputBO.CustomMessageLine = updateLines.CustomMessageLine;
            this._CommonOutputBO.User_ID = _CreateLineBOColl[0].User_ID;
            this._CommonOutputBO.ExceptionMessage = updateLines.P_STATUS;
            this._CommonOutputBO.StackTrace = updateLines.P_ERROR_MSG;
          }
        }
      }
      catch (IOException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._CommonOutputBO.ReturnValue = -1000;
        this._CommonOutputBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._CommonOutputBO.Error = ex.Message;
        this._CommonOutputBO.ExceptionMessage = ex.Source;
        this._CommonOutputBO.StackTrace = ex.StackTrace;
      }
      catch (FormatException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._CommonOutputBO.ReturnValue = -1000;
        this._CommonOutputBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._CommonOutputBO.Error = ex.Message;
        this._CommonOutputBO.ExceptionMessage = ex.Source;
        this._CommonOutputBO.StackTrace = ex.StackTrace;
      }
      catch (TimeoutException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._CommonOutputBO.ReturnValue = -1000;
        this._CommonOutputBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._CommonOutputBO.Error = ex.Message;
        this._CommonOutputBO.ExceptionMessage = ex.Source;
        this._CommonOutputBO.StackTrace = ex.StackTrace;
      }
      catch (SystemException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._CommonOutputBO.ReturnValue = -1000;
        this._CommonOutputBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._CommonOutputBO.Error = ex.Message;
        this._CommonOutputBO.ExceptionMessage = ex.Source;
        this._CommonOutputBO.StackTrace = ex.StackTrace;
      }
      return this._CommonOutputBO;
    }
  }
}
