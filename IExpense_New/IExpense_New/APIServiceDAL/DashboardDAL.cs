// Decompiled with JetBrains decompiler
// Type: iExpense.APIServiceDAL.DashboardDAL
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
  public class DashboardDAL
  {
    public DataTable SubmittedExpense(UserDetailsBO _UserDetailsBO, out int i_Total_Records)
    {
      using (OracleConnection connection = new OracleConnection(DALShared.ConnectioniExpnse))
      {
        try
        {
          DataTable dataTable = new DataTable();
          using (OracleCommand selectCommand = new OracleCommand(DALShared.IExpnsePackage + ".EXL_IEXPENSE_MOB_SUBMITTED_P1", connection))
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
            selectCommand.Parameters.Add(new OracleParameter("T_CNT", OracleType.Int32)).Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(new OracleParameter("V_RESP_ID", (object) _UserDetailsBO.V_RESP_ID));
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
                User_ID = _UserDetailsBO.User_ID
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

    public DataTable InProgressExpense(UserDetailsBO _UserDetailsBO, out int i_Total_Records)
    {
      using (OracleConnection connection = new OracleConnection(DALShared.ConnectioniExpnse))
      {
        try
        {
          DataTable dataTable = new DataTable();
          using (OracleCommand selectCommand = new OracleCommand(DALShared.IExpnsePackage + ".EXL_IEXPENSE_MOB_UPDATED_P1", connection))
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
            selectCommand.Parameters.Add(new OracleParameter("T_CNT", OracleType.Int32)).Direction = ParameterDirection.Output;
            selectCommand.Parameters.Add(new OracleParameter("V_RESP_ID", (object) _UserDetailsBO.V_RESP_ID));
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
                User_ID = _UserDetailsBO.User_ID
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
      using (OracleConnection connection = new OracleConnection(DALShared.ConnectioniExpnse))
      {
        try
        {
          DataTable dataTable = new DataTable();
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
          return dataTable;
        }
        finally
        {
          connection?.Close();
        }
      }
    }

    public int NotificationCount(UserDetailsBO _UserDetailsBO)
    {
      using (OracleConnection connection = new OracleConnection(DALShared.ConnectioniExpnse))
      {
        try
        {
          int num = 0;
          using (OracleCommand oracleCommand = new OracleCommand(DALShared.IExpnsePackage + ".EXL_IEXPENSE_MOB_NOTIFY_CNT_P1", connection))
          {
            connection.Open();
            oracleCommand.CommandType = CommandType.StoredProcedure;
            oracleCommand.Parameters.Add(new OracleParameter("User_IDS", (object) _UserDetailsBO.User_ID));
            OracleParameter oracleParameter1 = new OracleParameter("P_STATUS", OracleType.VarChar, 100);
            oracleParameter1.Direction = ParameterDirection.Output;
            oracleCommand.Parameters.Add(oracleParameter1);
            OracleParameter oracleParameter2 = new OracleParameter("P_ERROR_MSG", OracleType.VarChar, 3000);
            oracleParameter2.Direction = ParameterDirection.Output;
            oracleCommand.Parameters.Add(oracleParameter2);
            oracleCommand.Parameters.Add(new OracleParameter("P_CNT", OracleType.Int32)).Direction = ParameterDirection.Output;
            oracleCommand.ExecuteNonQuery();
            string str1 = Convert.ToString(oracleCommand.Parameters["P_STATUS"].Value);
            string str2 = Convert.ToString(oracleCommand.Parameters["P_ERROR_MSG"].Value);
            num = Convert.ToInt32(oracleCommand.Parameters["P_CNT"].Value);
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
          return num;
        }
        finally
        {
          connection?.Close();
        }
      }
    }
  }
}
