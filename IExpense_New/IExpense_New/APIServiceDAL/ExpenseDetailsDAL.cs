// Decompiled with JetBrains decompiler
// Type: iExpense.APIServiceDAL.ExpenseDetailsDAL
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using iExpense.APIServiceBAL;
using iExpense.Models;
using System;
using System.Data;
using System.Data.OracleClient;

namespace iExpense.APIServiceDAL
{
  public class ExpenseDetailsDAL
  {
    public DataTable SubmittedExpenseDetails(
      IputExpenseBO _IputExpenseBO,
      out DataTable dtLINEDetials,
      out DataTable dtDATE_RANGE,
      out DataTable dtATTACHMENTS,
      out DataTable dtLineATTACHMENTS,
      out DataTable dtLineDIST,
      out DataTable dt_CC_PERSONAL)
    {
      using (OracleConnection connection = new OracleConnection(DALShared.ConnectioniExpnse))
      {
        try
        {
          DataTable dataTable = new DataTable();
          using (OracleCommand selectCommand = new OracleCommand(DALShared.IExpnsePackage + ".EXL_IEXPENSE_MOB_SUBMITTED_PRC", connection))
          {
            connection.Open();
            selectCommand.CommandType = CommandType.StoredProcedure;
            selectCommand.Parameters.Add(new OracleParameter("User_IDS", (object) _IputExpenseBO.User_ID));
            selectCommand.Parameters.Add(new OracleParameter("P_REPORT_NUMBER", (object) _IputExpenseBO.REPORT_NUMBER));
            OracleParameter oracleParameter1 = new OracleParameter("P_STATUS", OracleType.VarChar, 100);
            oracleParameter1.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter1);
            OracleParameter oracleParameter2 = new OracleParameter("P_ERROR_MSG", OracleType.VarChar, 3000);
            oracleParameter2.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter2);
            selectCommand.Parameters.Add(new OracleParameter("RETVAL_HEADER", OracleType.Cursor)).Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(new OracleParameter("RETVAL_LINE", OracleType.Cursor)).Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(new OracleParameter("RETVAL_DATE_RANGE", OracleType.Cursor)).Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(new OracleParameter("RETVAL_ATTACHMENT", OracleType.Cursor)).Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(new OracleParameter("RETVAL_ATTACHMENT_LINE", OracleType.Cursor)).Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(new OracleParameter("RETVAL_DIST", OracleType.Cursor)).Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(new OracleParameter("RETVAL_CC_PERSONAL", OracleType.Cursor)).Direction = ParameterDirection.Output;
            DataSet dataSet = new DataSet();
            new OracleDataAdapter(selectCommand).Fill(dataSet);
            if (dataSet.Tables.Count > 0)
            {
              dataTable = dataSet.Tables[0];
              dtLINEDetials = dataSet.Tables[1];
              dtDATE_RANGE = dataSet.Tables[2];
              dtATTACHMENTS = dataSet.Tables[3];
              dtLineATTACHMENTS = dataSet.Tables[4];
              dtLineDIST = dataSet.Tables[5];
              dt_CC_PERSONAL = dataSet.Tables[6];
            }
            else
            {
              dtLINEDetials = new DataTable();
              dtDATE_RANGE = new DataTable();
              dtATTACHMENTS = new DataTable();
              dtLineATTACHMENTS = new DataTable();
              dtLineDIST = new DataTable();
              dt_CC_PERSONAL = new DataTable();
            }
            string str1 = Convert.ToString(selectCommand.Parameters["P_STATUS"].Value);
            string str2 = Convert.ToString(selectCommand.Parameters["P_ERROR_MSG"].Value);
            if (str1.ToLower() != "success")
              CommonBAL.WriteErrorLog(new ErrorLogger()
              {
                ErrorReturnValue = -1000,
                ErrorMessage = str2,
                ErrorSource = "Oracle SB" + str1,
                ErrorStackTrace = str1,
                ErrorFileName = "Oracle SB" + str1,
                ErrorLine = 0,
                User_ID = _IputExpenseBO.User_ID
              });
          }
          return dataTable;
        }
        finally
        {
          connection?.Close();
        }
      }
    }

    public DataTable InProgressExpenseDetails(
      IputExpenseBO _IputExpenseBO,
      out DataTable dtLINEDetials,
      out DataTable dtDATE_RANGE,
      out DataTable dtATTACHMENTS,
      out DataTable dtLineATTACHMENTS,
      out DataTable dtDIST,
      out DataTable dt_CC_PERSONAL,
      out string TRF_LOV,
      out string TRF_OTHERS)
    {
      using (OracleConnection connection = new OracleConnection(DALShared.ConnectioniExpnse))
      {
        try
        {
          DataTable dataTable = new DataTable();
          using (OracleCommand selectCommand = new OracleCommand(DALShared.IExpnsePackage + ".EXL_IEXPENSE_MOB_UPDATED_PRC", connection))
          {
            connection.Open();
            selectCommand.CommandType = CommandType.StoredProcedure;
            selectCommand.Parameters.Add(new OracleParameter("User_IDS", (object) _IputExpenseBO.User_ID));
            selectCommand.Parameters.Add(new OracleParameter("P_REPORT_NUMBER", (object) _IputExpenseBO.REPORT_NUMBER));
            OracleParameter oracleParameter1 = new OracleParameter("P_STATUS", OracleType.VarChar, 100);
            oracleParameter1.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter1);
            OracleParameter oracleParameter2 = new OracleParameter("P_ERROR_MSG", OracleType.VarChar, 3000);
            oracleParameter2.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter2);
            selectCommand.Parameters.Add(new OracleParameter("RETVAL_HEADER", OracleType.Cursor)).Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(new OracleParameter("RETVAL_LINE", OracleType.Cursor)).Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(new OracleParameter("RETVAL_ATTACHMENT", OracleType.Cursor)).Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(new OracleParameter("RETVAL_ATTACHMENT_LINE", OracleType.Cursor)).Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(new OracleParameter("RETVAL_DIST", OracleType.Cursor)).Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(new OracleParameter("RETVAL_CC_PERSONAL", OracleType.Cursor)).Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(new OracleParameter("V_RESP_ID", (object) _IputExpenseBO.V_RESP_ID));
            OracleParameter oracleParameter3 = new OracleParameter("P_TRF_LOV", OracleType.VarChar, 3000);
            oracleParameter3.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter3);
            OracleParameter oracleParameter4 = new OracleParameter("P_TRF_OTHERS", OracleType.VarChar, 3000);
            oracleParameter4.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter4);
            DataSet dataSet = new DataSet();
            new OracleDataAdapter(selectCommand).Fill(dataSet);
            if (dataSet.Tables.Count > 0)
            {
              dataTable = dataSet.Tables[0];
              dtLINEDetials = dataSet.Tables[1];
              dtDATE_RANGE = new DataTable();
              dtATTACHMENTS = dataSet.Tables[2];
              dtLineATTACHMENTS = dataSet.Tables[3];
              dtDIST = dataSet.Tables[4];
              dt_CC_PERSONAL = dataSet.Tables[5];
            }
            else
            {
              dtLINEDetials = new DataTable();
              dtDATE_RANGE = new DataTable();
              dtATTACHMENTS = new DataTable();
              dtLineATTACHMENTS = new DataTable();
              dtDIST = new DataTable();
              dt_CC_PERSONAL = new DataTable();
            }
            string str1 = Convert.ToString(selectCommand.Parameters["P_STATUS"].Value);
            string str2 = Convert.ToString(selectCommand.Parameters["P_ERROR_MSG"].Value);
            TRF_LOV = Convert.ToString(selectCommand.Parameters["P_TRF_LOV"].Value);
            TRF_OTHERS = Convert.ToString(selectCommand.Parameters["P_TRF_OTHERS"].Value);
            if (str1.ToLower() != "success")
              CommonBAL.WriteErrorLog(new ErrorLogger()
              {
                ErrorReturnValue = -1000,
                ErrorMessage = str2,
                ErrorSource = "Oracle SB" + str1,
                ErrorStackTrace = str1,
                ErrorFileName = "Oracle SB" + str1,
                ErrorLine = 0,
                User_ID = _IputExpenseBO.User_ID
              });
          }
          return dataTable;
        }
        finally
        {
          connection?.Close();
        }
      }
    }

    public DataTable GetiExpenseAttachments(
      IputAttachmentExpenseBO _IputAttachmentExpenseBO,
      out DataTable dtLINEattachments)
    {
      using (OracleConnection connection = new OracleConnection(DALShared.ConnectioniExpnse))
      {
        try
        {
          DataTable dataTable = new DataTable();
          using (OracleCommand selectCommand = new OracleCommand(DALShared.IExpnsePackage + ".EXL_IEXPENSE_MOB_ATTACH_PRC", connection))
          {
            connection.Open();
            selectCommand.CommandType = CommandType.StoredProcedure;
            selectCommand.Parameters.Add(new OracleParameter("User_IDS", (object) _IputAttachmentExpenseBO.User_ID));
            selectCommand.Parameters.Add(new OracleParameter("P_REPORT_NUMBER", (object) _IputAttachmentExpenseBO.P_REPORT_NUMBER));
            selectCommand.Parameters.Add(new OracleParameter("P_REPORT_LINE_ID", (object) _IputAttachmentExpenseBO.P_REPORT_LINE_ID));
            selectCommand.Parameters.Add(new OracleParameter("P_DOCUMENT_ID", (object) _IputAttachmentExpenseBO.P_DOCUMENT_ID));
            selectCommand.Parameters.Add(new OracleParameter("P_ATTACHED_DOCUMENT_ID", (object) _IputAttachmentExpenseBO.P_ATTACHED_DOCUMENT_ID));
            selectCommand.Parameters.Add(new OracleParameter("P_FILE_NAME", (object) _IputAttachmentExpenseBO.P_FILE_NAME));
            selectCommand.Parameters.Add(new OracleParameter("P_DATATYPE_NAME", (object) _IputAttachmentExpenseBO.P_DATATYPE_NAME));
            selectCommand.Parameters.Add(new OracleParameter("P_FILE_ID", (object) _IputAttachmentExpenseBO.P_FILE_ID));
            OracleParameter oracleParameter1 = new OracleParameter("P_STATUS", OracleType.VarChar, 100);
            oracleParameter1.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter1);
            OracleParameter oracleParameter2 = new OracleParameter("P_ERROR_MSG", OracleType.VarChar, 3000);
            oracleParameter2.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter2);
            selectCommand.Parameters.Add(new OracleParameter("RETVAL_ATTACH_FILE", OracleType.Cursor)).Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(new OracleParameter("RETVAL_ATTACH_BLOB", OracleType.Blob)).Direction = ParameterDirection.Output;
            DataSet dataSet = new DataSet();
            new OracleDataAdapter(selectCommand).Fill(dataSet);
            if (dataSet.Tables.Count > 0)
            {
              dataTable = dataSet.Tables[0];
              dtLINEattachments = new DataTable();
            }
            else
            {
              dataTable = new DataTable();
              dtLINEattachments = new DataTable();
            }
            string str1 = Convert.ToString(selectCommand.Parameters["P_STATUS"].Value);
            string str2 = Convert.ToString(selectCommand.Parameters["P_ERROR_MSG"].Value);
            OracleLob oracleLob = (OracleLob) selectCommand.Parameters["RETVAL_ATTACH_BLOB"].Value;
            if (str1.ToLower() != "success")
              CommonBAL.WriteErrorLog(new ErrorLogger()
              {
                ErrorReturnValue = -1000,
                ErrorMessage = str2,
                ErrorSource = "Oracle SB" + str1,
                ErrorStackTrace = str1,
                ErrorFileName = "Oracle SB" + str1,
                ErrorLine = 0,
                User_ID = _IputAttachmentExpenseBO.User_ID
              });
          }
          return dataTable;
        }
        finally
        {
          connection?.Close();
        }
      }
    }

    public DataTable NotificationExpense(UserDetailsBO _UserDetailsBO, out int i_Total_Records)
    {
      DataTable dataTable = new DataTable();
      using (OracleConnection connection = new OracleConnection(DALShared.ConnectioniExpnse))
      {
        try
        {
          using (OracleCommand selectCommand = new OracleCommand(DALShared.IExpnsePackage + ".EXL_IEXPENSE_MOB_NOTIFY_P1", connection))
          {
            connection.Open();
            selectCommand.CommandType = CommandType.StoredProcedure;
            selectCommand.Parameters.Add(new OracleParameter("User_IDS", (object) _UserDetailsBO.User_ID));
            selectCommand.Parameters.Add(new OracleParameter("P_NUM", (object) _UserDetailsBO.P_NUM));
            selectCommand.Parameters.Add(new OracleParameter("R_PAGE", (object) _UserDetailsBO.R_PAGE));
            OracleParameter oracleParameter1 = new OracleParameter("P_STATUS", OracleType.VarChar, 100);
            oracleParameter1.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter1);
            OracleParameter oracleParameter2 = new OracleParameter("P_ERROR_MSG", OracleType.VarChar, 3000);
            oracleParameter2.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter2);
            selectCommand.Parameters.Add(new OracleParameter("RETVAL", OracleType.Cursor)).Direction = ParameterDirection.Output;
            DataSet dataSet = new DataSet();
            new OracleDataAdapter(selectCommand).Fill(dataSet);
            if (dataSet.Tables.Count > 0)
              dataTable = dataSet.Tables[0];
            string str1 = Convert.ToString(selectCommand.Parameters["P_STATUS"].Value);
            string str2 = Convert.ToString(selectCommand.Parameters["P_ERROR_MSG"].Value);
            i_Total_Records = 20;
            if (str1.ToLower() != "success")
              CommonBAL.WriteErrorLog(new ErrorLogger()
              {
                ErrorReturnValue = -1000,
                ErrorMessage = str2,
                ErrorSource = "Oracle SB" + str1,
                ErrorStackTrace = str1,
                ErrorFileName = "Oracle SB" + str1,
                ErrorLine = 0,
                User_ID = _UserDetailsBO.User_ID
              });
          }
        }
        finally
        {
          connection?.Close();
        }
        return dataTable;
      }
    }

    public DataTable ProjectLOV(LOVBO _LOVBO, out int i_Total_Records)
    {
      using (OracleConnection connection = new OracleConnection(DALShared.ConnectioniExpnse))
      {
        DataTable dataTable = new DataTable();
        try
        {
          using (OracleCommand selectCommand = new OracleCommand(DALShared.IExpnsePackage + ".EXL_IEXPENSE_MOB_PROJ_TASK_LOV", connection))
          {
            connection.Open();
            selectCommand.CommandType = CommandType.StoredProcedure;
            selectCommand.Parameters.Add(new OracleParameter("User_IDS", (object) _LOVBO.User_ID));
            selectCommand.Parameters.Add(new OracleParameter("P_REPORT_NUMBER", (object) _LOVBO.P_REPORT_NUMBER));
            selectCommand.Parameters.Add(new OracleParameter("P_SEARCH", (object) _LOVBO.P_SEARCH));
            selectCommand.Parameters.Add(new OracleParameter("P_NUM", (object) _LOVBO.P_NUM));
            selectCommand.Parameters.Add(new OracleParameter("R_PAGE", (object) _LOVBO.R_PAGE));
            OracleParameter oracleParameter1 = new OracleParameter("P_STATUS", OracleType.VarChar, 100);
            oracleParameter1.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter1);
            OracleParameter oracleParameter2 = new OracleParameter("P_ERROR_MSG", OracleType.VarChar, 3000);
            oracleParameter2.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter2);
            OracleParameter oracleParameter3 = new OracleParameter("T_CNT", OracleType.VarChar, 3000);
            oracleParameter3.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter3);
            selectCommand.Parameters.Add(new OracleParameter("RETVAL", OracleType.Cursor)).Direction = ParameterDirection.Output;
            DataSet dataSet = new DataSet();
            new OracleDataAdapter(selectCommand).Fill(dataSet);
            if (dataSet.Tables.Count > 0)
              dataTable = dataSet.Tables[0];
            string str1 = Convert.ToString(selectCommand.Parameters["P_STATUS"].Value);
            string str2 = Convert.ToString(selectCommand.Parameters["P_ERROR_MSG"].Value);
            i_Total_Records = Convert.ToInt32(selectCommand.Parameters["T_CNT"].Value);
            if (str1.ToLower() != "success")
              CommonBAL.WriteErrorLog(new ErrorLogger()
              {
                ErrorReturnValue = -1000,
                ErrorMessage = str2,
                ErrorSource = "Oracle SB" + str1,
                ErrorStackTrace = str1,
                ErrorFileName = "Oracle SB" + str1,
                ErrorLine = 0,
                User_ID = _LOVBO.User_ID
              });
          }
        }
        finally
        {
          connection?.Close();
        }
        return dataTable;
      }
    }

    public DataTable TaskLOV(LOVBO _LOVBO, out int i_Total_Records)
    {
      using (OracleConnection connection = new OracleConnection(DALShared.ConnectioniExpnse))
      {
        DataTable dataTable = new DataTable();
        try
        {
          using (OracleCommand selectCommand = new OracleCommand(DALShared.IExpnsePackage + ".EXL_IEXPENSE_MOB_TASK_LOV_PRC", connection))
          {
            connection.Open();
            selectCommand.CommandType = CommandType.StoredProcedure;
            selectCommand.Parameters.Add(new OracleParameter("User_IDS", (object) _LOVBO.User_ID));
            selectCommand.Parameters.Add(new OracleParameter("P_REPORT_NUMBER", (object) _LOVBO.P_REPORT_NUMBER));
            selectCommand.Parameters.Add(new OracleParameter("P_PROJECT_NUMBER", (object) _LOVBO.P_PROJECT_NUMBER));
            selectCommand.Parameters.Add(new OracleParameter("P_SEARCH", (object) _LOVBO.P_SEARCH));
            selectCommand.Parameters.Add(new OracleParameter("P_NUM", (object) _LOVBO.P_NUM));
            selectCommand.Parameters.Add(new OracleParameter("R_PAGE", (object) _LOVBO.R_PAGE));
            OracleParameter oracleParameter1 = new OracleParameter("P_STATUS", OracleType.VarChar, 100);
            oracleParameter1.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter1);
            OracleParameter oracleParameter2 = new OracleParameter("P_ERROR_MSG", OracleType.VarChar, 3000);
            oracleParameter2.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter2);
            OracleParameter oracleParameter3 = new OracleParameter("T_CNT", OracleType.VarChar, 3000);
            oracleParameter3.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter3);
            selectCommand.Parameters.Add(new OracleParameter("RETVAL", OracleType.Cursor)).Direction = ParameterDirection.Output;
            DataSet dataSet = new DataSet();
            new OracleDataAdapter(selectCommand).Fill(dataSet);
            if (dataSet.Tables.Count > 0)
              dataTable = dataSet.Tables[0];
            string str1 = Convert.ToString(selectCommand.Parameters["P_STATUS"].Value);
            string str2 = Convert.ToString(selectCommand.Parameters["P_ERROR_MSG"].Value);
            i_Total_Records = Convert.ToInt32(selectCommand.Parameters["T_CNT"].Value);
            if (str1.ToLower() != "success")
              CommonBAL.WriteErrorLog(new ErrorLogger()
              {
                ErrorReturnValue = -1000,
                ErrorMessage = str2,
                ErrorSource = "Oracle SB" + str1,
                ErrorStackTrace = str1,
                ErrorFileName = "Oracle SB" + str1,
                ErrorLine = 0,
                User_ID = _LOVBO.User_ID
              });
          }
        }
        finally
        {
          connection?.Close();
        }
        return dataTable;
      }
    }

    public DataTable LocationLOV(LOVBO _LOVBO, out int i_Total_Records)
    {
      using (OracleConnection connection = new OracleConnection(DALShared.ConnectioniExpnse))
      {
        DataTable dataTable = new DataTable();
        try
        {
          using (OracleCommand selectCommand = new OracleCommand(DALShared.IExpnsePackage + ".EXL_IEXPENSE_MOB_LOC_LOV_PRC", connection))
          {
            connection.Open();
            selectCommand.CommandType = CommandType.StoredProcedure;
            selectCommand.Parameters.Add(new OracleParameter("User_IDS", (object) _LOVBO.User_ID));
            selectCommand.Parameters.Add(new OracleParameter("P_REPORT_NUMBER", (object) _LOVBO.P_REPORT_NUMBER));
            selectCommand.Parameters.Add(new OracleParameter("P_PROJECT_NUMBER", (object) _LOVBO.P_PROJECT_NUMBER));
            selectCommand.Parameters.Add(new OracleParameter("P_SEARCH", (object) _LOVBO.P_SEARCH));
            selectCommand.Parameters.Add(new OracleParameter("P_NUM", (object) _LOVBO.P_NUM));
            selectCommand.Parameters.Add(new OracleParameter("R_PAGE", (object) _LOVBO.R_PAGE));
            OracleParameter oracleParameter1 = new OracleParameter("P_STATUS", OracleType.VarChar, 100);
            oracleParameter1.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter1);
            OracleParameter oracleParameter2 = new OracleParameter("T_CNT", OracleType.VarChar, 3000);
            oracleParameter2.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter2);
            OracleParameter oracleParameter3 = new OracleParameter("P_ERROR_MSG", OracleType.VarChar, 3000);
            oracleParameter3.Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(oracleParameter3);
            selectCommand.Parameters.Add(new OracleParameter("RETVAL", OracleType.Cursor)).Direction = ParameterDirection.Output;
            DataSet dataSet = new DataSet();
            new OracleDataAdapter(selectCommand).Fill(dataSet);
            if (dataSet.Tables.Count > 0)
              dataTable = dataSet.Tables[0];
            string str1 = Convert.ToString(selectCommand.Parameters["P_STATUS"].Value);
            string str2 = Convert.ToString(selectCommand.Parameters["P_ERROR_MSG"].Value);
            i_Total_Records = Convert.ToInt32(selectCommand.Parameters["T_CNT"].Value);
            if (str1.ToLower() != "success")
              CommonBAL.WriteErrorLog(new ErrorLogger()
              {
                ErrorReturnValue = -1000,
                ErrorMessage = str2,
                ErrorSource = "Oracle SB" + str1,
                ErrorStackTrace = str1,
                ErrorFileName = "Oracle SB" + str1,
                ErrorLine = 0,
                User_ID = _LOVBO.User_ID
              });
          }
        }
        finally
        {
          connection?.Close();
        }
        return dataTable;
      }
    }
  }
}
