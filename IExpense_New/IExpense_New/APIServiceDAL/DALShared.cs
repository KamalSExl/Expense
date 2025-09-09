// Decompiled with JetBrains decompiler
// Type: iExpense.APIServiceDAL.DALShared
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using iExpense.Models;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace iExpense.APIServiceDAL
{
  internal sealed class DALShared
  {
    private DALShared()
    {
    }

    public static string APIKey => ConfigurationSettings.AppSettings[ConstantsBO.APIKey].ToString();

    public static string ConnectioniExpnse => ConfigurationManager.ConnectionStrings[nameof (ConnectioniExpnse)].ConnectionString.ToString();

    public static string IExpnsePackage => ConfigurationSettings.AppSettings["ERPPackageName"].ToString();

    public static DataTable Get_Master_Configuration(
      string sTableName,
      string sColumns,
      string sFilterColumns,
      string sFilterValue)
    {
      DataSet dataSet = new DataSet();
      DataTable masterConfiguration = new DataTable();
      SqlConnection connection = new SqlConnection(DALShared.ConnectioniExpnse);
      try
      {
        connection.Open();
        SqlCommand selectCommand = new SqlCommand("CP_Get_Master_Configuration", connection);
        selectCommand.CommandType = CommandType.StoredProcedure;
        selectCommand.Parameters.Add(new SqlParameter("@TableName", (object) sTableName));
        selectCommand.Parameters.Add(new SqlParameter("@columnList", (object) sColumns));
        selectCommand.Parameters.Add(new SqlParameter("@FilterColumns", (object) sFilterColumns));
        selectCommand.Parameters.Add(new SqlParameter("@FilterValue", (object) sFilterValue));
        new SqlDataAdapter(selectCommand).Fill(dataSet);
        if (dataSet.Tables.Count > 0)
          masterConfiguration = dataSet.Tables[0];
      }
      finally
      {
        connection?.Close();
      }
      return masterConfiguration;
    }

    public static DataTable CP_Get_Master_Configuration_orderBy(
      string sTableName,
      string sColumns,
      string sFilterColumns,
      string sFilterValue,
      string sOrderByField,
      string sOrderByValue)
    {
      DataSet dataSet = new DataSet();
      DataTable configurationOrderBy = new DataTable();
      SqlConnection connection = new SqlConnection(DALShared.ConnectioniExpnse);
      try
      {
        connection.Open();
        SqlCommand selectCommand = new SqlCommand(nameof (CP_Get_Master_Configuration_orderBy), connection);
        selectCommand.CommandType = CommandType.StoredProcedure;
        selectCommand.Parameters.Add(new SqlParameter("@TableName", (object) sTableName));
        selectCommand.Parameters.Add(new SqlParameter("@columnList", (object) sColumns));
        selectCommand.Parameters.Add(new SqlParameter("@OrderByField", (object) sOrderByField));
        selectCommand.Parameters.Add(new SqlParameter("@OrderByValue", (object) sOrderByValue));
        selectCommand.Parameters.Add(new SqlParameter("@FilterColumns", (object) sFilterColumns));
        selectCommand.Parameters.Add(new SqlParameter("@FilterValue", (object) sFilterValue));
        new SqlDataAdapter(selectCommand).Fill(dataSet);
        if (dataSet.Tables.Count > 0)
          configurationOrderBy = dataSet.Tables[0];
      }
      finally
      {
        connection?.Close();
      }
      return configurationOrderBy;
    }
  }
}
