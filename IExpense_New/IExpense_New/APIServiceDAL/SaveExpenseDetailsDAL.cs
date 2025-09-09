// Decompiled with JetBrains decompiler
// Type: iExpense.APIServiceDAL.SaveExpenseDetailsDAL
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using iExpense.APIServiceBAL;
using iExpense.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OracleClient;
using System.IO;

namespace iExpense.APIServiceDAL
{
  public class SaveExpenseDetailsDAL
  {
    public DALReturnBO SaveSubmittedExpenseDetails(
      SaveExpenseBO _SaveExpenseBO,
      List<SaveLineBO> _SaveLineBOColl)
    {
      string empty1 = string.Empty;
      string empty2 = string.Empty;
      DALReturnBO dalReturnBo = new DALReturnBO();
      int num1 = 0;
      OracleTransaction tx = (OracleTransaction) null;
      using (OracleConnection connection = new OracleConnection(DALShared.ConnectioniExpnse))
      {
        try
        {
          tx = connection.BeginTransaction();
          using (OracleCommand oracleCommand = new OracleCommand(DALShared.IExpnsePackage + ".EXL_IEXPENSE_MOB_SAVE_PRC", connection, tx))
          {
            connection.Open();
            oracleCommand.CommandType = CommandType.StoredProcedure;
            oracleCommand.Parameters.Add(new OracleParameter("User_IDS", (object) _SaveExpenseBO.User_ID));
            oracleCommand.Parameters.Add(new OracleParameter("P_REPORT_NUMBER", (object) _SaveExpenseBO.P_REPORT_NUMBER));
            oracleCommand.Parameters.Add(new OracleParameter("P_DESCRIPTION", (object) _SaveExpenseBO.P_DESCRIPTION));
            oracleCommand.Parameters.Add(new OracleParameter("P_TASK_ID", (object) _SaveExpenseBO.P_TASK_ID));
            oracleCommand.Parameters.Add(new OracleParameter("P_FLEX_CONCATENATED", (object) _SaveExpenseBO.P_FLEX_CONCATENATED));
            oracleCommand.Parameters.Add(new OracleParameter("P_TASK_DESC", (object) _SaveExpenseBO.P_TASK_DESC));
            oracleCommand.Parameters.Add(new OracleParameter("P_ATTRIBUTE1", (object) _SaveExpenseBO.P_ATTRIBUTE1));
            oracleCommand.Parameters.Add(new OracleParameter("P_LOCATION_DESC", (object) _SaveExpenseBO.P_LOCATION_DESC));
            oracleCommand.Parameters.Add(new OracleParameter("P_ATTRIBUTE10", (object) _SaveExpenseBO.P_ATTRIBUTE10));
            oracleCommand.Parameters.Add(new OracleParameter("P_PROJECT_DESC", (object) _SaveExpenseBO.P_PROJECT_DESC));
            OracleParameter oracleParameter1 = new OracleParameter("P_STATUS", OracleType.VarChar, 100);
            oracleParameter1.Direction = ParameterDirection.Output;
            oracleCommand.Parameters.Add(oracleParameter1);
            OracleParameter oracleParameter2 = new OracleParameter("P_ERROR_MSG", OracleType.VarChar, 3000);
            oracleParameter2.Direction = ParameterDirection.Output;
            oracleCommand.Parameters.Add(oracleParameter2);
            oracleCommand.ExecuteNonQuery();
            empty1 = Convert.ToString(oracleCommand.Parameters["P_STATUS"].Value);
            empty2 = Convert.ToString(oracleCommand.Parameters["P_ERROR_MSG"].Value);
            dalReturnBo.P_STATUS = empty1;
            dalReturnBo.P_ERROR_MSG = empty2;
          }
          if (empty1.ToLower() == "success")
          {
            int num2 = 0;
            foreach (SaveLineBO saveLineBo in _SaveLineBOColl)
            {
              ++num2;
              using (OracleCommand oracleCommand = new OracleCommand(DALShared.IExpnsePackage + ".EXL_IEXPENSE_MOB_SAVE_LINE_PRC", connection, tx))
              {
                oracleCommand.CommandType = CommandType.StoredProcedure;
                oracleCommand.Parameters.Add(new OracleParameter("User_IDS", (object) saveLineBo.User_ID));
                oracleCommand.Parameters.Add(new OracleParameter("P_REPORT_NUMBER", (object) saveLineBo.P_REPORT_NUMBER));
                oracleCommand.Parameters.Add(new OracleParameter("P_REPORT_LINE_ID", (object) saveLineBo.P_REPORT_LINE_ID));
                oracleCommand.Parameters.Add(new OracleParameter("P_TASK_ID", (object) saveLineBo.P_TASK_ID));
                oracleCommand.Parameters.Add(new OracleParameter("P_TASK_CODE", (object) saveLineBo.P_TASK_CODE));
                oracleCommand.Parameters.Add(new OracleParameter("P_TASK_DESC", (object) saveLineBo.P_TASK_DESC));
                oracleCommand.Parameters.Add(new OracleParameter("P_PROJECT_CODE", (object) saveLineBo.P_PROJECT_CODE));
                OracleParameter oracleParameter3 = new OracleParameter("P_STATUS", OracleType.VarChar, 100);
                oracleParameter3.Direction = ParameterDirection.Output;
                oracleCommand.Parameters.Add(oracleParameter3);
                OracleParameter oracleParameter4 = new OracleParameter("P_ERROR_MSG", OracleType.VarChar, 3000);
                oracleParameter4.Direction = ParameterDirection.Output;
                oracleCommand.Parameters.Add(oracleParameter4);
                oracleCommand.ExecuteNonQuery();
                string str1 = Convert.ToString(oracleCommand.Parameters["P_STATUS"].Value);
                string str2 = Convert.ToString(oracleCommand.Parameters["P_ERROR_MSG"].Value);
                dalReturnBo.P_STATUS = str1;
                dalReturnBo.P_ERROR_MSG = str2;
                if (str1.ToLower() != "success")
                {
                  ++num1;
                  dalReturnBo.CustomMessageLine = num2.ToString();
                  CommonBAL.WriteErrorLog(new ErrorLogger()
                  {
                    ErrorReturnValue = -1000,
                    ErrorMessage = str2,
                    ErrorSource = "Oracle SB" + str1,
                    ErrorStackTrace = str1,
                    ErrorFileName = "Oracle SB" + str1,
                    ErrorLine = 0,
                    User_ID = _SaveExpenseBO.User_ID
                  });
                  break;
                }
              }
            }
            if (num1 > 0)
              tx.Rollback();
            else
              tx.Commit();
          }
          else
          {
            tx.Rollback();
            CommonBAL.WriteErrorLog(new ErrorLogger()
            {
              ErrorReturnValue = -1000,
              ErrorMessage = empty2,
              ErrorSource = "Oracle SB" + empty1,
              ErrorStackTrace = empty1,
              ErrorFileName = "Oracle SB" + empty1,
              ErrorLine = 0,
              User_ID = _SaveExpenseBO.User_ID
            });
          }
        }
        catch (IOException ex)
        {
          tx.Rollback();
          throw ex;
        }
        catch (FormatException ex)
        {
          tx.Rollback();
          throw ex;
        }
        catch (SystemException ex)
        {
          tx.Rollback();
          throw ex;
        }
        finally
        {
          tx?.Dispose();
          connection?.Close();
        }
      }
      return dalReturnBo;
    }
  }
}
