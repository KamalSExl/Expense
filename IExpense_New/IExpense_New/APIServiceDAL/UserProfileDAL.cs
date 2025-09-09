// Decompiled with JetBrains decompiler
// Type: iExpense.APIServiceDAL.UserProfileDAL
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
  public class UserProfileDAL
  {
    public int RegisterUser(UserProfileBO objUserProfileDetails, out string ValidationMessage)
    {
      int num = 0;
      using (OracleConnection connection = new OracleConnection(DALShared.ConnectioniExpnse))
      {
        try
        {
          using (OracleCommand oracleCommand = new OracleCommand(DALShared.IExpnsePackage + ".EXL_IEXPENSE_MAIN_PRC", connection))
          {
            connection.Open();
            oracleCommand.CommandType = CommandType.StoredProcedure;
            oracleCommand.Parameters.Add(new OracleParameter("User_IDS", (object) objUserProfileDetails.User_ID));
            oracleCommand.Parameters.Add(new OracleParameter("User_Display_Name", (object) objUserProfileDetails.EmployeeName));
            oracleCommand.Parameters.Add(new OracleParameter("Device_IDS", (object) objUserProfileDetails.DeviceID));
            oracleCommand.Parameters.Add(new OracleParameter("PINHASH", (object) "E3R3R111"));
            oracleCommand.Parameters.Add(new OracleParameter("Salt", (object) "S3S3S3111"));
            oracleCommand.Parameters.Add(new OracleParameter("Email", (object) objUserProfileDetails.Email));
            oracleCommand.Parameters.Add(new OracleParameter("API_KEYS", (object) objUserProfileDetails.API_KEY));
            oracleCommand.Parameters.Add(new OracleParameter("MPINS", (object) -1));
            oracleCommand.Parameters.Add(new OracleParameter("Is_Notification", (object) objUserProfileDetails.Is_Notification));
            oracleCommand.Parameters.Add(new OracleParameter("Is_Email", (object) objUserProfileDetails.Is_Email));
            oracleCommand.Parameters.Add(new OracleParameter("Created_By", (object) objUserProfileDetails.Created_By));
            oracleCommand.Parameters.Add(new OracleParameter("Modified_By", (object) objUserProfileDetails.Modified_By));
            OracleParameter oracleParameter1 = new OracleParameter("P_STATUS", OracleType.VarChar, 100);
            oracleParameter1.Direction = ParameterDirection.Output;
            oracleCommand.Parameters.Add(oracleParameter1);
            OracleParameter oracleParameter2 = new OracleParameter("P_ERROR_MSG", OracleType.VarChar, 3000);
            oracleParameter2.Direction = ParameterDirection.Output;
            oracleCommand.Parameters.Add(oracleParameter2);
            oracleCommand.ExecuteNonQuery();
            string str1 = Convert.ToString(oracleCommand.Parameters["P_STATUS"].Value);
            string str2 = Convert.ToString(oracleCommand.Parameters["P_ERROR_MSG"].Value);
            ValidationMessage = str2;
            num = !(str1.ToLower() == "success") ? 0 : 2000;
          }
        }
        finally
        {
          connection?.Close();
        }
      }
      return num;
    }

    public DataTable GetRegisterUser(UserDetailsBO _UserDetailsBO)
    {
      using (OracleConnection connection = new OracleConnection(DALShared.ConnectioniExpnse))
      {
        DataTable registerUser = new DataTable();
        using (OracleCommand selectCommand = new OracleCommand(DALShared.IExpnsePackage + ".EXL_IEXPENSE_USER_DETAIL_PRC", connection))
        {
          connection.Open();
          selectCommand.CommandType = CommandType.StoredProcedure;
          selectCommand.Parameters.Add(new OracleParameter("User_IDS", (object) _UserDetailsBO.User_ID));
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
            registerUser = dataSet.Tables[0];
          string str1 = Convert.ToString(selectCommand.Parameters["P_STATUS"].Value);
          string str2 = Convert.ToString(selectCommand.Parameters["P_ERROR_MSG"].Value);
          if (str1.ToLower() != "success" || str1.ToLower() != "suc")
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
        return registerUser;
      }
    }

    public UserProfileBO GetiExpense(string User_ID, UserProfileBO _UserProfileBO)
    {
      using (OracleConnection connection = new OracleConnection(DALShared.ConnectioniExpnse))
      {
        using (OracleCommand oracleCommand = new OracleCommand(DALShared.IExpnsePackage + ".EXL_iExpense_LOGIN_PRC", connection))
        {
          connection.Open();
          oracleCommand.CommandType = CommandType.StoredProcedure;
          OracleParameter oracleParameter1 = new OracleParameter("P_EMPLOYEE_ID", OracleType.Number);
          oracleParameter1.Direction = ParameterDirection.Input;
          oracleParameter1.Value = (object) User_ID;
          oracleCommand.Parameters.Add(oracleParameter1);
          OracleParameter oracleParameter2 = new OracleParameter("P_EMP_NUMBER", OracleType.Number);
          oracleParameter2.Direction = ParameterDirection.Output;
          oracleCommand.Parameters.Add(oracleParameter2);
          OracleParameter oracleParameter3 = new OracleParameter("P_EMP_NAME", OracleType.Char, 80);
          oracleParameter3.Direction = ParameterDirection.Output;
          oracleCommand.Parameters.Add(oracleParameter3);
          OracleParameter oracleParameter4 = new OracleParameter("P_MANAGER_NAME", OracleType.Char, 100);
          oracleParameter4.Direction = ParameterDirection.Output;
          oracleCommand.Parameters.Add(oracleParameter4);
          OracleParameter oracleParameter5 = new OracleParameter("P_JOB_NAME", OracleType.Char, 100);
          oracleParameter5.Direction = ParameterDirection.Output;
          oracleCommand.Parameters.Add(oracleParameter5);
          OracleParameter oracleParameter6 = new OracleParameter("P_STATUS", OracleType.Char, 100);
          oracleParameter6.Direction = ParameterDirection.Output;
          oracleCommand.Parameters.Add(oracleParameter6);
          OracleParameter oracleParameter7 = new OracleParameter("P_ERROR_MSG", OracleType.Char, 100);
          oracleParameter7.Direction = ParameterDirection.Output;
          oracleCommand.Parameters.Add(oracleParameter7);
          oracleCommand.ExecuteNonQuery();
          _UserProfileBO.P_EMP_NUMBER = Convert.ToInt32(oracleCommand.Parameters["P_EMP_NUMBER"].Value);
          _UserProfileBO.P_EMP_NAME = Convert.ToString(oracleCommand.Parameters["P_EMP_NAME"].Value);
          _UserProfileBO.P_MANAGER_NAME = Convert.ToString(oracleCommand.Parameters["P_MANAGER_NAME"].Value);
          _UserProfileBO.P_JOB_NAME = Convert.ToString(oracleCommand.Parameters["P_JOB_NAME"].Value);
          _UserProfileBO.P_STATUS = Convert.ToString(oracleCommand.Parameters["P_STATUS"].Value);
          _UserProfileBO.P_ERROR_MSG = Convert.ToString(oracleCommand.Parameters["P_ERROR_MSG"].Value);
        }
      }
      return _UserProfileBO;
    }
  }
}
