// Decompiled with JetBrains decompiler
// Type: iExpense.APIServiceBAL.CommonBAL
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using iExpense.Logging;
using iExpense.Models;
using System;
using System.Configuration;
using System.Data;
using System.Data.OracleClient;

namespace iExpense.APIServiceBAL
{
  public class CommonBAL : BaseBR<string>
  {
    private ILogging _Logging;
    private static bool IsLogging = ConfigurationManager.AppSettings[nameof (IsLogging)].ToString() == "Y";
    private new static string PackageName = ConfigurationManager.AppSettings["ERPPackageName"].ToString();

    private CommonBAL() => this._Logging = (ILogging) new Logger();

    public static string GetColumValue(object ColumValue)
    {
      string empty = string.Empty;
      return ColumValue != DBNull.Value ? Convert.ToString(ColumValue) : string.Empty;
    }

    public static bool WriteErrorLog(ErrorLogger _ErrorLogger)
    {
      bool flag = false;
      if (CommonBAL.IsLogging)
      {
        OracleParameter[] oracleParameterArray = new OracleParameter[5]
        {
          new OracleParameter("P_MESSAGE", (object) _ErrorLogger),
          new OracleParameter("P_STATUS", OracleType.NVarChar, 500, (string) null),
          null,
          null,
          null
        };
        oracleParameterArray[1].Direction = ParameterDirection.Output;
        oracleParameterArray[2] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, (string) null);
        oracleParameterArray[2].Direction = ParameterDirection.Output;
        BaseBR<string>.ExecuteNonQuery(CommonBAL.PackageName + ".EXL_IEXPENSE_LOG", oracleParameterArray);
        flag = true;
      }
      return flag;
    }
  }
}
