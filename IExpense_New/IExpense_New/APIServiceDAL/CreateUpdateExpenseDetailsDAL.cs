// Decompiled with JetBrains decompiler
// Type: iExpense.APIServiceDAL.CreateUpdateExpenseDetailsDAL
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
  public class CreateUpdateExpenseDetailsDAL
  {
    public DALReturnBO InsertUpdateExpenseDetails(
      CreateUpdateExpenseBO _InsertUpdateExpenseBO,
      List<SaveLineBO> _LineBOColl)
    {
      string empty1 = string.Empty;
      string empty2 = string.Empty;
      string empty3 = string.Empty;
      DALReturnBO dalReturnBo = new DALReturnBO();
      OracleTransaction tx = (OracleTransaction) null;
      using (OracleConnection connection = new OracleConnection(DALShared.ConnectioniExpnse))
      {
        try
        {
          connection.Open();
          tx = connection.BeginTransaction();
          using (OracleCommand oracleCommand = new OracleCommand(DALShared.IExpnsePackage + ".EXL_IEXPENSE_MOB_HEADER_PRC", connection, tx))
          {
            oracleCommand.CommandType = CommandType.StoredProcedure;
            oracleCommand.Parameters.Add(new OracleParameter("USER_IDS", (object) _InsertUpdateExpenseBO.User_ID));
            oracleCommand.Parameters.Add(new OracleParameter("P_DESCRIPTION", (object) _InsertUpdateExpenseBO.P_DESCRIPTION));
            oracleCommand.Parameters.Add(new OracleParameter("P_EXPENSE_TEMPLATE", (object) _InsertUpdateExpenseBO.P_EXPENSE_TEMPLATE));
            oracleCommand.Parameters.Add(new OracleParameter("P_LOCATION_CODE", (object) _InsertUpdateExpenseBO.P_LOCATION_CODE));
            oracleCommand.Parameters.Add(new OracleParameter("P_LOCATION_DESC", (object) _InsertUpdateExpenseBO.P_LOCATION_DESC));
            oracleCommand.Parameters.Add(new OracleParameter("P_PROJECT_CODE", (object) _InsertUpdateExpenseBO.P_PROJECT_CODE));
            oracleCommand.Parameters.Add(new OracleParameter("P_PROJECT_DESC", (object) _InsertUpdateExpenseBO.P_PROJECT_DESC));
            oracleCommand.Parameters.Add(new OracleParameter("P_SUBMITTED_BY", (object) _InsertUpdateExpenseBO.P_SUBMITTED_BY));
            oracleCommand.Parameters.Add(new OracleParameter("P_TRF_NUMBER", (object) _InsertUpdateExpenseBO.P_TRF_NUMBER));
            oracleCommand.Parameters.Add(new OracleParameter("P_CURRENCY_CODE", (object) _InsertUpdateExpenseBO.P_CURRENCY_CODE));
            oracleCommand.Parameters.Add(new OracleParameter("P_TASK_ID", (object) _InsertUpdateExpenseBO.P_TASK_ID));
            oracleCommand.Parameters.Add(new OracleParameter("P_TASK_CODE", (object) _InsertUpdateExpenseBO.P_TASK_CODE));
            oracleCommand.Parameters.Add(new OracleParameter("P_TASK_DESC", (object) _InsertUpdateExpenseBO.P_TASK_DESC));
            OracleParameter oracleParameter1 = new OracleParameter("P_REPORT_NUMBER", OracleType.VarChar, 100);
            oracleParameter1.Direction = ParameterDirection.InputOutput;
            oracleParameter1.Value = (object) _InsertUpdateExpenseBO.P_REPORT_NUMBER;
            oracleCommand.Parameters.Add(oracleParameter1);
            OracleParameter oracleParameter2 = new OracleParameter("P_REPORT_HEADER_ID", OracleType.Number, 100);
            oracleParameter2.Direction = ParameterDirection.InputOutput;
            oracleParameter2.Value = (object) _InsertUpdateExpenseBO.P_REPORT_HEADER_ID;
            oracleCommand.Parameters.Add(oracleParameter2);
            OracleParameter oracleParameter3 = new OracleParameter("P_STATUS", OracleType.VarChar, 100);
            oracleParameter3.Direction = ParameterDirection.Output;
            oracleCommand.Parameters.Add(oracleParameter3);
            OracleParameter oracleParameter4 = new OracleParameter("P_ERROR_MSG", OracleType.VarChar, 3000);
            oracleParameter4.Direction = ParameterDirection.Output;
            oracleCommand.Parameters.Add(oracleParameter4);
            oracleCommand.Parameters.Add(new OracleParameter("V_RESP_ID", (object) _InsertUpdateExpenseBO.V_RESP_ID));
            OracleParameter oracleParameter5 = new OracleParameter("P_TRF_CHK", OracleType.VarChar, 100);
            oracleParameter5.Direction = ParameterDirection.InputOutput;
            oracleParameter5.Value = (object) _InsertUpdateExpenseBO.P_TRF_CHK;
            oracleCommand.Parameters.Add(oracleParameter5);
            oracleCommand.ExecuteNonQuery();
            string str = Convert.ToString(oracleCommand.Parameters["P_REPORT_NUMBER"].Value);
            empty1 = Convert.ToString(oracleCommand.Parameters["P_STATUS"].Value);
            empty2 = Convert.ToString(oracleCommand.Parameters["P_ERROR_MSG"].Value);
            dalReturnBo.P_TRF_CHK = Convert.ToString(oracleCommand.Parameters["P_TRF_CHK"].Value);
            dalReturnBo.P_REPORT_HEADER_ID = Convert.ToInt32(oracleCommand.Parameters["P_REPORT_HEADER_ID"].Value);
            dalReturnBo.P_REPORT_NUMBER = str;
            dalReturnBo.P_STATUS = empty1;
            dalReturnBo.P_ERROR_MSG = empty2;
          }
          if (empty1.ToLower() == "success")
          {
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
              User_ID = _InsertUpdateExpenseBO.User_ID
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

    public HeaderLOVsBO HeaderLOVs(
      IputExpenseBO _IputExpenseBO,
      out DataTable dtEXPENSE_TEMPLATE,
      out DataTable dtCURRENCY,
      out DataTable dtCURRENCY_INTL)
    {
      using (OracleConnection connection = new OracleConnection(DALShared.ConnectioniExpnse))
      {
        HeaderLOVsBO headerLoVsBo = new HeaderLOVsBO();
        try
        {
          string empty1 = string.Empty;
          string empty2 = string.Empty;
          using (OracleCommand selectCommand = new OracleCommand(DALShared.IExpnsePackage + ".EXL_IEXPENSE_MOB_HEADER_LOV", connection))
          {
            connection.Open();
            selectCommand.CommandType = CommandType.StoredProcedure;
            selectCommand.Parameters.Add(new OracleParameter("User_IDS", (object) _IputExpenseBO.User_ID));
            OracleParameter oracleParameter1 = new OracleParameter("P_DESCRIPTION", OracleType.VarChar, 3000);
            oracleParameter1.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter1);
            OracleParameter oracleParameter2 = new OracleParameter("P_EXPENSE_TEMPLATE", OracleType.VarChar, 3000);
            oracleParameter2.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter2);
            OracleParameter oracleParameter3 = new OracleParameter("P_LOCATION_CODE", OracleType.VarChar, 3000);
            oracleParameter3.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter3);
            OracleParameter oracleParameter4 = new OracleParameter("P_LOCATION_DESC", OracleType.VarChar, 3000);
            oracleParameter4.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter4);
            OracleParameter oracleParameter5 = new OracleParameter("P_PROJECT_CODE", OracleType.VarChar, 3000);
            oracleParameter5.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter5);
            OracleParameter oracleParameter6 = new OracleParameter("P_PROJECT_DESC", OracleType.VarChar, 3000);
            oracleParameter6.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter6);
            OracleParameter oracleParameter7 = new OracleParameter("P_SUBMITTED_BY", OracleType.VarChar, 3000);
            oracleParameter7.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter7);
            OracleParameter oracleParameter8 = new OracleParameter("P_CURRENCY_CODE", OracleType.VarChar, 3000);
            oracleParameter8.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter8);
            OracleParameter oracleParameter9 = new OracleParameter("P_STATUS", OracleType.VarChar, 100);
            oracleParameter9.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter9);
            selectCommand.Parameters.Add(new OracleParameter("RETVAL_EXPENSE_TEMPLATE", OracleType.Cursor)).Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(new OracleParameter("RETVAL_CURRENCY", OracleType.Cursor)).Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(new OracleParameter("RETVAL_CURRENCY_INTL", OracleType.Cursor)).Direction = ParameterDirection.Output;
            OracleParameter oracleParameter10 = new OracleParameter("P_ERROR_MSG", OracleType.VarChar, 3000);
            oracleParameter10.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter10);
            OracleParameter oracleParameter11 = new OracleParameter("P_TASK_ID", OracleType.Number, 3000);
            oracleParameter11.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter11);
            OracleParameter oracleParameter12 = new OracleParameter("P_TASK_CODE", OracleType.VarChar, 3000);
            oracleParameter12.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter12);
            OracleParameter oracleParameter13 = new OracleParameter("P_TASK_NAME", OracleType.VarChar, 3000);
            oracleParameter13.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter13);
            OracleParameter oracleParameter14 = new OracleParameter("P_TRF_LOV", OracleType.VarChar, 3000);
            oracleParameter14.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter14);
            OracleParameter oracleParameter15 = new OracleParameter("P_TRF_OTHERS", OracleType.VarChar, 3000);
            oracleParameter15.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter15);
            selectCommand.Parameters.Add(new OracleParameter("V_RESP_ID", (object) _IputExpenseBO.V_RESP_ID));
            DataSet dataSet = new DataSet();
            new OracleDataAdapter(selectCommand).Fill(dataSet);
            if (dataSet.Tables.Count > 1)
            {
              dtEXPENSE_TEMPLATE = dataSet.Tables[0];
              dtCURRENCY = dataSet.Tables[1];
              dtCURRENCY_INTL = dataSet.Tables[2];
            }
            else
            {
              dtEXPENSE_TEMPLATE = new DataTable();
              dtCURRENCY = new DataTable();
              dtCURRENCY_INTL = new DataTable();
            }
            string str1 = Convert.ToString(selectCommand.Parameters["P_ERROR_MSG"].Value);
            string str2 = Convert.ToString(selectCommand.Parameters["P_STATUS"].Value);
            if (str2.ToLower() == "success")
            {
              headerLoVsBo.P_DESCRIPTION = Convert.ToString(selectCommand.Parameters["P_DESCRIPTION"].Value);
              headerLoVsBo.P_EXPENSE_TEMPLATE = Convert.ToString(selectCommand.Parameters["P_EXPENSE_TEMPLATE"].Value);
              headerLoVsBo.P_LOCATION_CODE = Convert.ToString(selectCommand.Parameters["P_LOCATION_CODE"].Value);
              headerLoVsBo.P_LOCATION_DESC = Convert.ToString(selectCommand.Parameters["P_LOCATION_DESC"].Value);
              headerLoVsBo.P_PROJECT_CODE = Convert.ToString(selectCommand.Parameters["P_PROJECT_CODE"].Value);
              headerLoVsBo.P_PROJECT_DESC = Convert.ToString(selectCommand.Parameters["P_PROJECT_DESC"].Value);
              headerLoVsBo.P_SUBMITTED_BY = Convert.ToString(selectCommand.Parameters["P_SUBMITTED_BY"].Value);
              headerLoVsBo.P_CURRENCY_CODE = Convert.ToString(selectCommand.Parameters["P_CURRENCY_CODE"].Value);
              headerLoVsBo.P_TASK_ID = Convert.ToString(selectCommand.Parameters["P_TASK_ID"].Value);
              headerLoVsBo.P_TASK_CODE = Convert.ToString(selectCommand.Parameters["P_TASK_CODE"].Value);
              headerLoVsBo.P_TASK_NAME = Convert.ToString(selectCommand.Parameters["P_TASK_NAME"].Value);
              headerLoVsBo.P_TRF_LOV = Convert.ToString(selectCommand.Parameters["P_TRF_LOV"].Value);
              headerLoVsBo.P_TRF_OTHERS = Convert.ToString(selectCommand.Parameters["P_TRF_OTHERS"].Value);
              headerLoVsBo.CustomMessage = str1;
            }
            else
              CommonBAL.WriteErrorLog(new ErrorLogger()
              {
                ErrorReturnValue = -1000,
                ErrorMessage = str1,
                ErrorSource = "Oracle SB" + str2,
                ErrorStackTrace = str2,
                ErrorFileName = "Oracle SB" + str2,
                ErrorLine = 0,
                User_ID = _IputExpenseBO.User_ID
              });
          }
        }
        finally
        {
          connection?.Close();
        }
        return headerLoVsBo;
      }
    }

    public DALReturnBO ExpenseLineLOV(
      IputExpenseBO _IputExpenseBO,
      out DataTable dtEXPENSE_TEMPLATE)
    {
      using (OracleConnection connection = new OracleConnection(DALShared.ConnectioniExpnse))
      {
        DALReturnBO dalReturnBo = new DALReturnBO();
        try
        {
          string empty1 = string.Empty;
          string empty2 = string.Empty;
          using (OracleCommand selectCommand = new OracleCommand(DALShared.IExpnsePackage + ".EXL_IEXPENSE_MOB_LINE_LOV", connection))
          {
            connection.Open();
            selectCommand.CommandType = CommandType.StoredProcedure;
            selectCommand.Parameters.Add(new OracleParameter("User_IDS", (object) _IputExpenseBO.User_ID));
            selectCommand.Parameters.Add(new OracleParameter("P_EXPENSE_TEMPLATE", (object) _IputExpenseBO.P_EXPENSE_TEMPLATE));
            OracleParameter oracleParameter1 = new OracleParameter("P_STATUS", OracleType.VarChar, 100);
            oracleParameter1.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter1);
            selectCommand.Parameters.Add(new OracleParameter("RETVAL_EXPENSE_TEMPLATE", OracleType.Cursor)).Direction = ParameterDirection.Output;
            OracleParameter oracleParameter2 = new OracleParameter("P_ERROR_MSG", OracleType.VarChar, 3000);
            oracleParameter2.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter2);
            DataSet dataSet = new DataSet();
            new OracleDataAdapter(selectCommand).Fill(dataSet);
            dtEXPENSE_TEMPLATE = dataSet.Tables.Count <= 0 ? new DataTable() : dataSet.Tables[0];
            string str1 = Convert.ToString(selectCommand.Parameters["P_ERROR_MSG"].Value);
            string str2 = Convert.ToString(selectCommand.Parameters["P_STATUS"].Value);
            dalReturnBo.P_STATUS = str2;
            dalReturnBo.P_ERROR_MSG = str1;
          }
        }
        finally
        {
          connection?.Close();
        }
        return dalReturnBo;
      }
    }

    public DALReturnBO CreateUpdateLines(List<CreateLineBO> _CreateLineBOColl)
    {
      string empty1 = string.Empty;
      string empty2 = string.Empty;
      DALReturnBO updateLines = new DALReturnBO();
      int num1 = 0;
      OracleTransaction tx = (OracleTransaction) null;
      using (OracleConnection connection = new OracleConnection(DALShared.ConnectioniExpnse))
      {
        try
        {
          connection.Open();
          tx = connection.BeginTransaction();
          if (_CreateLineBOColl.Count > 0)
          {
            int num2 = 0;
            foreach (CreateLineBO createLineBo in _CreateLineBOColl)
            {
              ++num2;
              using (OracleCommand oracleCommand = new OracleCommand(DALShared.IExpnsePackage + ".EXL_IEXPENSE_MOB_LINE_PRC", connection, tx))
              {
                oracleCommand.CommandType = CommandType.StoredProcedure;
                oracleCommand.Parameters.Add(new OracleParameter("User_IDS", (object) createLineBo.User_ID));
                oracleCommand.Parameters.Add(new OracleParameter("P_REPORT_NUMBER", (object) createLineBo.P_REPORT_NUMBER));
                OracleParameter oracleParameter1 = new OracleParameter("P_REPORT_LINE_ID", OracleType.Number, 100);
                oracleParameter1.Direction = ParameterDirection.InputOutput;
                oracleParameter1.Value = (object) createLineBo.P_REPORT_LINE_ID;
                oracleCommand.Parameters.Add(oracleParameter1);
                oracleCommand.Parameters.Add(new OracleParameter("P_LINE_SEQ", (object) createLineBo.P_LINE_SEQ));
                OracleParameter oracleParameter2 = new OracleParameter("P_REPORT_DISTRIBUTION_ID", OracleType.Number, 100);
                oracleParameter2.Direction = ParameterDirection.InputOutput;
                oracleParameter2.Value = (object) createLineBo.P_REPORT_DISTRIBUTION_ID;
                oracleCommand.Parameters.Add(oracleParameter2);
                oracleCommand.Parameters.Add(new OracleParameter("P_RECEIPT_DATE", (object) createLineBo.P_RECEIPT_DATE));
                OracleParameter oracleParameter3 = new OracleParameter("P_RECEIPT_AMOUNT", (object) createLineBo.P_RECEIPT_AMOUNT);
                oracleParameter3.Direction = ParameterDirection.InputOutput;
                oracleParameter3.Value = (object) createLineBo.P_RECEIPT_AMOUNT;
                oracleCommand.Parameters.Add(oracleParameter3);
                oracleCommand.Parameters.Add(new OracleParameter("P_EXPENSE_REPORT_ID", (object) createLineBo.P_EXPENSE_REPORT_ID));
                oracleCommand.Parameters.Add(new OracleParameter("P_EXPENSE_TEMPLATE", (object) createLineBo.P_EXPENSE_TEMPLATE));
                oracleCommand.Parameters.Add(new OracleParameter("P_PARAMETER_ID", (object) createLineBo.P_PARAMETER_ID));
                oracleCommand.Parameters.Add(new OracleParameter("P_EXPENSE_TYPE", (object) createLineBo.P_EXPENSE_TYPE));
                oracleCommand.Parameters.Add(new OracleParameter("P_JUSTIFICATION", (object) createLineBo.P_JUSTIFICATION));
                oracleCommand.Parameters.Add(new OracleParameter("P_TASK_ID", (object) Convert.ToInt32(createLineBo.P_TASK_ID)));
                oracleCommand.Parameters.Add(new OracleParameter("P_FLEX_CONCATENATED", (object) createLineBo.P_FLEX_CONCATENATED));
                oracleCommand.Parameters.Add(new OracleParameter("P_TASK_DESC", (object) createLineBo.P_TASK_DESC));
                oracleCommand.Parameters.Add(new OracleParameter("P_PROJECT_CODE", (object) createLineBo.P_PROJECT_CODE));
                oracleCommand.Parameters.Add(new OracleParameter("P_PROJECT_DESC", (object) createLineBo.P_PROJECT_DESC));
                oracleCommand.Parameters.Add(new OracleParameter("P_SUBMITTED_BY", (object) createLineBo.P_SUBMITTED_BY));
                oracleCommand.Parameters.Add(new OracleParameter("P_CURRENCY_CODE", (object) createLineBo.P_CURRENCY_CODE));
                oracleCommand.Parameters.Add(new OracleParameter("P_NUMBER_ATTENDEES", (object) createLineBo.P_NUMBER_ATTENDEES));
                oracleCommand.Parameters.Add(new OracleParameter("P_ATTENDEES", (object) createLineBo.P_ATTENDEES));
                oracleCommand.Parameters.Add(new OracleParameter("P_TRAVEL_TYPE", (object) createLineBo.P_TRAVEL_TYPE));
                oracleCommand.Parameters.Add(new OracleParameter("P_TICKET_CLASS_CODE", (object) createLineBo.P_TICKET_CLASS_CODE));
                oracleCommand.Parameters.Add(new OracleParameter("P_RECEIPT_CURRENCY_CODE", (object) createLineBo.P_RECEIPT_CURRENCY_CODE));
                oracleCommand.Parameters.Add(new OracleParameter("P_RECEIPT_CONVERSION_RATE", (object) createLineBo.P_RECEIPT_CONVERSION_RATE));
                oracleCommand.Parameters.Add(new OracleParameter("P_LOCATION_ID", (object) createLineBo.P_LOCATION_ID));
                oracleCommand.Parameters.Add(new OracleParameter("P_LOCATION", (object) createLineBo.P_LOCATION));
                oracleCommand.Parameters.Add(new OracleParameter("P_CATEGORY_CODE", (object) createLineBo.P_CATEGORY_CODE));
                oracleCommand.Parameters.Add(new OracleParameter("P_NUM_DAYS", (object) createLineBo.P_NUM_DAYS));
                oracleCommand.Parameters.Add(new OracleParameter("P_MERCHANT_NAME", (object) createLineBo.P_MERCHANT_NAME));
                oracleCommand.Parameters.Add(new OracleParameter("P_CREDIT_CARD_TRX_ID", (object) createLineBo.P_CREDIT_CARD_TRX_ID));
                oracleCommand.Parameters.Add(new OracleParameter("CC_TYPE", (object) createLineBo.CC_TYPE));
                oracleCommand.Parameters.Add(new OracleParameter("V_RESP_ID", (object) createLineBo.V_RESP_ID));
                OracleParameter oracleParameter4 = new OracleParameter("P_STATUS", OracleType.VarChar, 100);
                oracleParameter4.Direction = ParameterDirection.Output;
                oracleCommand.Parameters.Add(oracleParameter4);
                OracleParameter oracleParameter5 = new OracleParameter("P_ERROR_MSG", OracleType.VarChar, 3000);
                oracleParameter5.Direction = ParameterDirection.Output;
                oracleCommand.Parameters.Add(oracleParameter5);
                oracleCommand.ExecuteNonQuery();
                string str1 = Convert.ToString(oracleCommand.Parameters["P_STATUS"].Value);
                string str2 = Convert.ToString(oracleCommand.Parameters["P_ERROR_MSG"].Value);
                updateLines.P_STATUS = str1;
                updateLines.P_ERROR_MSG = str2;
                updateLines.P_REPORT_LINE_ID = Convert.ToString(oracleCommand.Parameters["P_REPORT_LINE_ID"].Value);
                updateLines.P_REPORT_DISTRIBUTION_ID = Convert.ToString(oracleCommand.Parameters["P_REPORT_DISTRIBUTION_ID"].Value);
                updateLines.P_RECEIPT_AMOUNT = Convert.ToString(oracleCommand.Parameters["P_RECEIPT_AMOUNT"].Value);
                if (str1.ToLower() != "success")
                {
                  ++num1;
                  updateLines.CustomMessageLine = num2.ToString();
                  CommonBAL.WriteErrorLog(new ErrorLogger()
                  {
                    ErrorReturnValue = -1000,
                    ErrorMessage = str2,
                    ErrorSource = "Oracle SB" + str1,
                    ErrorStackTrace = str1,
                    ErrorFileName = "Oracle SB" + str1,
                    ErrorLine = 0,
                    User_ID = createLineBo.User_ID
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
              User_ID = _CreateLineBOColl[0].User_ID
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
        catch (Exception ex)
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
      return updateLines;
    }
  }
}
