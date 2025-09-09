// Decompiled with JetBrains decompiler
// Type: iExpense.BaseBR`1
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using iExpense.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OracleClient;
using System.IO;
using System.Linq;
using System.Reflection;

namespace iExpense
{
  public abstract class BaseBR<BE>
  {
    public string P_STATUS = (string) null;
    public string P_ERROR_MSG = (string) null;
    public int T_CNT = 0;
    public string TrfNumber = (string) null;
    public string PackageName = ConfigurationManager.AppSettings["ERPPackageName"].ToString();

    internal BE FillGenericBusinessEntityFromDatatable<BE>(BE objBe, DataRow objdr)
    {
      try
      {
        foreach (PropertyInfo property in objBe.GetType().GetProperties())
        {
          if (objdr.Table.Columns.Contains(property.Name) && objdr[property.Name] != DBNull.Value)
            objBe.GetType().GetProperty(property.Name).SetValue((object) objBe, objdr[property.Name], (object[]) null);
        }
      }
      catch (IOException ex)
      {
        throw ex;
      }
      catch (FormatException ex)
      {
        throw ex;
      }
      catch (SystemException ex)
      {
        throw ex;
      }
      return objBe;
    }

    protected DataTable getQueryResultAsTable(
      int key,
      string colname,
      string colnext,
      DataTable dt)
    {
      DataRow[] array = dt.AsEnumerable().Where<DataRow>((System.Func<DataRow, bool>) (drow => drow.Field<int>(colname) == key && drow.Field<int>(colnext) > 0)).ToArray<DataRow>();
      DataTable dataTable = new DataTable();
      DataTable queryResultAsTable = dt.Clone();
      foreach (DataRow row in array)
        queryResultAsTable.ImportRow(row);
      return queryResultAsTable;
    }

    protected List<BE> FillGenericBusinessEntityFromDatatable<BE>(BE objBE, DataTable objdt)
    {
      List<BE> beList = new List<BE>();
      try
      {
        foreach (DataRow row in (InternalDataCollectionBase) objdt.Rows)
          beList.Add(this.FillGenericBusinessEntityFromDatatable<BE>((BE) Activator.CreateInstance(typeof (BE)), row));
      }
      catch (IOException ex)
      {
        throw ex;
      }
      catch (FormatException ex)
      {
        throw ex;
      }
      catch (SystemException ex)
      {
        throw ex;
      }
      return beList;
    }

    protected BE FillGenericBusinessEntityFromDatatable(BE objBE, DataRow objdr)
    {
      foreach (PropertyInfo property in objBE.GetType().GetProperties())
      {
        if (objdr.Table.Columns.Contains(property.Name) && objdr[property.Name] != DBNull.Value)
          objBE.GetType().GetProperty(property.Name).SetValue((object) objBE, objdr[property.Name], (object[]) null);
      }
      return objBE;
    }

    protected List<T> BindData<T>(T t, DataTable dt) => this.FillGenericBusinessEntityFromDatatable<T>(t, dt);

    internal static DataSet ExecuteDataset(
      string commandText,
      params OracleParameter[] commandParameters)
    {
      string connectionString = ConfigurationManager.ConnectionStrings["ConnectioniExpnse"].ConnectionString.ToString();
      DataSet dataSet = new DataSet();
      using (OracleConnection connection = new OracleConnection(connectionString))
      {
        try
        {
          using (OracleCommand oracleCommand = new OracleCommand(commandText, connection))
          {
            connection.Open();
            oracleCommand.CommandTimeout = 1000000;
            oracleCommand.CommandType = CommandType.StoredProcedure;
            oracleCommand.Transaction = connection.BeginTransaction();
            BaseBR<BE>.AttachParameters(oracleCommand, commandParameters);
            new OracleDataAdapter(oracleCommand).Fill(dataSet);
            OrcaleExecutionStatusDetailsModel statusDetailsModel = new OrcaleExecutionStatusDetailsModel()
            {
              P_STATUS = oracleCommand.Parameters["P_STATUS"].Value.ToString(),
              P_ERROR_MSG = oracleCommand.Parameters["P_ERROR_MSG"].Value.ToString()
            };
            oracleCommand.Parameters.Clear();
            oracleCommand.Dispose();
          }
          return dataSet;
        }
        finally
        {
          connection?.Close();
        }
      }
    }

    internal static OrcaleExecutionStatusDetailsModel ExecuteNonQuery(
      string commandText,
      params OracleParameter[] commandParameters)
    {
      OrcaleExecutionStatusDetailsModel statusDetailsModel = new OrcaleExecutionStatusDetailsModel();
      using (OracleConnection connection = new OracleConnection(ConfigurationManager.ConnectionStrings["ConnectioniExpnse"].ConnectionString.ToString()))
      {
        try
        {
          using (OracleCommand command = new OracleCommand(commandText, connection))
          {
            connection.Open();
            BaseBR<BE>.AttachParameters(command, commandParameters);
            command.CommandTimeout = 100000000;
            command.CommandType = CommandType.StoredProcedure;
            command.Transaction = connection.BeginTransaction();
            command.ExecuteNonQuery();
            statusDetailsModel.P_STATUS = command.Parameters["P_STATUS"].Value.ToString();
            statusDetailsModel.P_ERROR_MSG = command.Parameters["P_ERROR_MSG"].Value.ToString();
            command.Parameters.Clear();
            command.Dispose();
          }
          return statusDetailsModel;
        }
        finally
        {
          connection?.Close();
        }
      }
    }

    protected static void AttachParameters(
      OracleCommand command,
      OracleParameter[] commandParameters)
    {
      foreach (OracleParameter commandParameter in commandParameters)
      {
        if (commandParameter != null)
        {
          if (commandParameter.Direction == ParameterDirection.InputOutput && commandParameter.Value == null)
            commandParameter.Value = (object) DBNull.Value;
          command.Parameters.Add(commandParameter);
        }
      }
    }
  }
}
