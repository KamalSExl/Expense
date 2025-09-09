// Decompiled with JetBrains decompiler
// Type: iExpense.APIServiceDAL.LoginPINDAL
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using iExpense.APIServiceBAL;
using iExpense.Models;
using System;
using System.Data;
using System.Data.OracleClient;
using System.Data.SqlClient;

namespace iExpense.APIServiceDAL
{
  public class LoginPINDAL
  {
    public int SetPIN(mPinBO _mPinBO, out int T_CNT)
    {
      using (OracleConnection connection = new OracleConnection(DALShared.ConnectioniExpnse))
      {
        int num = 0;
        string empty = string.Empty;
        try
        {
          using (OracleCommand oracleCommand = new OracleCommand(DALShared.IExpnsePackage + ".EXL_IEXPENSE_SET_MPIN_PRC", connection))
          {
            connection.Open();
            oracleCommand.CommandType = CommandType.StoredProcedure;
            OracleParameter oracleParameter1 = new OracleParameter("User_IDS", OracleType.VarChar);
            oracleParameter1.Direction = ParameterDirection.Input;
            oracleParameter1.Value = (object) _mPinBO.User_ID;
            oracleCommand.Parameters.Add(oracleParameter1);
            OracleParameter oracleParameter2 = new OracleParameter("Device_IDS", OracleType.VarChar);
            oracleParameter2.Direction = ParameterDirection.Input;
            oracleParameter2.Value = (object) _mPinBO.Device_ID;
            oracleCommand.Parameters.Add(oracleParameter2);
            OracleParameter oracleParameter3 = new OracleParameter("API_KEYS", OracleType.VarChar);
            oracleParameter3.Direction = ParameterDirection.Input;
            oracleParameter3.Value = (object) _mPinBO.API_KEY;
            oracleCommand.Parameters.Add(oracleParameter3);
            OracleParameter oracleParameter4 = new OracleParameter("MPINS", OracleType.Number);
            oracleParameter4.Direction = ParameterDirection.Input;
            oracleParameter4.Value = (object) _mPinBO.Login_PIN;
            oracleCommand.Parameters.Add(oracleParameter4);
            OracleParameter oracleParameter5 = new OracleParameter("Modified_By", OracleType.VarChar);
            oracleParameter5.Direction = ParameterDirection.Input;
            oracleParameter5.Value = (object) _mPinBO.User_ID;
            oracleCommand.Parameters.Add(oracleParameter5);
            OracleParameter oracleParameter6 = new OracleParameter("P_STATUS", OracleType.VarChar, 100);
            oracleParameter6.Direction = ParameterDirection.Output;
            oracleCommand.Parameters.Add(oracleParameter6);
            OracleParameter oracleParameter7 = new OracleParameter("P_ERROR_MSG", OracleType.VarChar, 3000);
            oracleParameter7.Direction = ParameterDirection.Output;
            oracleCommand.Parameters.Add(oracleParameter7);
            OracleParameter oracleParameter8 = new OracleParameter(nameof (T_CNT), OracleType.Number);
            oracleParameter8.Direction = ParameterDirection.Output;
            oracleParameter8.Value = (object) 0;
            oracleCommand.Parameters.Add(oracleParameter8);
            oracleCommand.ExecuteNonQuery();
            string str1 = Convert.ToString(oracleCommand.Parameters["P_STATUS"].Value);
            string str2 = Convert.ToString(oracleCommand.Parameters["P_ERROR_MSG"].Value);
            T_CNT = Convert.ToInt32(oracleCommand.Parameters[nameof (T_CNT)].Value);
            if (str1.ToLower() == "success")
            {
              num = 5002;
            }
            else
            {
              num = 0;
              CommonBAL.WriteErrorLog(new ErrorLogger()
              {
                ErrorReturnValue = -1000,
                ErrorMessage = str2,
                ErrorSource = "Oracle SB" + str1,
                ErrorStackTrace = str2,
                ErrorFileName = "Oracle SB" + str1,
                ErrorLine = 0,
                User_ID = _mPinBO.User_ID
              });
            }
          }
          return num;
        }
        finally
        {
          connection?.Close();
        }
      }
    }

    public int IsValidPIN(string User_ID, int Login_PIN, out int T_CNT)
    {
      using (OracleConnection connection = new OracleConnection(DALShared.ConnectioniExpnse))
      {
        string empty = string.Empty;
        int num = 0;
        using (OracleCommand oracleCommand = new OracleCommand(DALShared.IExpnsePackage + ".EXL_IEXPENSE_VERIFY_MPIN_PRC", connection))
        {
          connection.Open();
          oracleCommand.CommandType = CommandType.StoredProcedure;
          oracleCommand.Parameters.Add(new OracleParameter("User_IDS", (object) User_ID));
          oracleCommand.Parameters.Add(new OracleParameter("MPINS", (object) Login_PIN));
          OracleParameter oracleParameter1 = new OracleParameter("MPIN_FLAG", OracleType.VarChar, 100);
          oracleParameter1.Direction = ParameterDirection.Output;
          oracleCommand.Parameters.Add(oracleParameter1);
          OracleParameter oracleParameter2 = new OracleParameter("P_STATUS", OracleType.VarChar, 100);
          oracleParameter2.Direction = ParameterDirection.Output;
          oracleCommand.Parameters.Add(oracleParameter2);
          OracleParameter oracleParameter3 = new OracleParameter("P_ERROR_MSG", OracleType.VarChar, 3000);
          oracleParameter3.Direction = ParameterDirection.Output;
          oracleCommand.Parameters.Add(oracleParameter3);
          OracleParameter oracleParameter4 = new OracleParameter(nameof (T_CNT), OracleType.Number);
          oracleParameter4.Direction = ParameterDirection.Output;
          oracleParameter4.Value = (object) 0;
          oracleCommand.Parameters.Add(oracleParameter4);
          oracleCommand.ExecuteNonQuery();
          string str1 = Convert.ToString(oracleCommand.Parameters["P_STATUS"].Value);
          string str2 = Convert.ToString(oracleCommand.Parameters["P_ERROR_MSG"].Value);
          string str3 = Convert.ToString(oracleCommand.Parameters["MPIN_FLAG"].Value);
          T_CNT = Convert.ToInt32(oracleCommand.Parameters[nameof (T_CNT)].Value);
          if (str1.ToLower() == "success")
          {
            if (str3.ToLower() == "y")
              num = 5000;
          }
          else
          {
            num = 0;
            CommonBAL.WriteErrorLog(new ErrorLogger()
            {
              ErrorReturnValue = -1000,
              ErrorMessage = str2,
              ErrorSource = "Oracle SB" + str1,
              ErrorStackTrace = str3,
              ErrorFileName = "Oracle SB" + str1,
              ErrorLine = 0,
              User_ID = User_ID
            });
          }
        }
        return num;
      }
    }

    public int ForgetPIN(string User_ID)
    {
      using (SqlConnection connection = new SqlConnection(DALShared.ConnectioniExpnse))
      {
        int num = 0;
        try
        {
          using (SqlCommand sqlCommand = new SqlCommand("CP_ForgetPIN", connection))
          {
            connection.Open();
            sqlCommand.CommandType = CommandType.StoredProcedure;
            sqlCommand.Parameters.Add(new SqlParameter("@User_ID", (object) User_ID));
            SqlParameter sqlParameter = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
            sqlParameter.Direction = ParameterDirection.Output;
            sqlCommand.Parameters.Add(sqlParameter);
            sqlCommand.ExecuteNonQuery();
            return num = Convert.ToInt32(sqlCommand.Parameters["@RETURN_VALUE"].Value);
          }
        }
        finally
        {
          connection?.Close();
        }
      }
    }
  }
}
