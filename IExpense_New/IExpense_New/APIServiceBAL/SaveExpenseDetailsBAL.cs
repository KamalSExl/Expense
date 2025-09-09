// Decompiled with JetBrains decompiler
// Type: iExpense.APIServiceBAL.SaveExpenseDetailsBAL
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using iExpense.APIServiceDAL;
using iExpense.Logging;
using iExpense.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Hosting;

namespace iExpense.APIServiceBAL
{
  public class SaveExpenseDetailsBAL
  {
    private ILogging _Logging;
    private ExpenseDetailsBO _ExpenseDetailsBO;
    private SaveExpenseDetailsDAL _SaveExpenseDetailsDAL;

    public SaveExpenseDetailsBAL()
    {
      this._SaveExpenseDetailsDAL = new SaveExpenseDetailsDAL();
      this._Logging = (ILogging) new Logger();
    }

    public ExpenseDetailsBO SaveSubmittedExpenseDetails(SaveExpenseBO _SaveExpenseBO)
    {
      this._ExpenseDetailsBO = new ExpenseDetailsBO();
      try
      {
        using (HostingEnvironment.Impersonate())
        {
          if (!string.IsNullOrEmpty(_SaveExpenseBO.User_ID))
          {
            if (!ConstantsBO._regexLoginID.IsMatch(_SaveExpenseBO.User_ID))
            {
              this._ExpenseDetailsBO.CustomMessage = ConstantsBO.UserIDIncorrectFormate;
              this._ExpenseDetailsBO.ReturnValue = -1000;
              return this._ExpenseDetailsBO;
            }
            if (!string.IsNullOrEmpty(_SaveExpenseBO.P_REPORT_NUMBER) && !ConstantsBO._regexiExpenseInput.IsMatch(_SaveExpenseBO.P_REPORT_NUMBER))
            {
              this._ExpenseDetailsBO.CustomMessage = ConstantsBO.ReportNumberIncorrectFormate;
              this._ExpenseDetailsBO.ReturnValue = -1000;
              return this._ExpenseDetailsBO;
            }
            List<SaveLineBO> saveLineBoList = new List<SaveLineBO>();
            List<SaveLineBO> saveLineBoColl = _SaveExpenseBO.SaveLineBOColl;
            DALReturnBO dalReturnBo1 = new DALReturnBO();
            DALReturnBO dalReturnBo2 = this._SaveExpenseDetailsDAL.SaveSubmittedExpenseDetails(_SaveExpenseBO, saveLineBoColl);
            if (dalReturnBo2.P_STATUS.ToLower() == "success")
            {
              this._ExpenseDetailsBO.ReturnValue = 2000;
              this._ExpenseDetailsBO.CustomMessage = ConstantsBO.ExpenseReportSave;
              this._ExpenseDetailsBO.CustomMessageLine = "";
            }
            else
            {
              this._ExpenseDetailsBO.ReturnValue = -1000;
              this._ExpenseDetailsBO.Error = ConstantsBO.CustomExceptionMessage;
              this._ExpenseDetailsBO.CustomMessage = dalReturnBo2.P_ERROR_MSG;
              this._ExpenseDetailsBO.CustomMessageLine = dalReturnBo2.CustomMessageLine;
              this._ExpenseDetailsBO.User_ID = _SaveExpenseBO.User_ID;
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
  }
}
