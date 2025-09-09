// Decompiled with JetBrains decompiler
// Type: iExpense.APIServiceDAL.ManageLocationData
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using iExpense.Models;
using System;
using System.Configuration;
using System.Data;
using System.Data.OracleClient;

namespace iExpense.APIServiceDAL
{
  public class ManageLocationData : BaseBR<LocationDetailOutModel>
  {
    internal LocationDetailModel getLocationLOVData(LocationDetailInModel locationDetailInModel)
    {
      OracleParameter[] oracleParameterArray = new OracleParameter[10];
      oracleParameterArray[0] = new OracleParameter("USER_IDS", (object) locationDetailInModel.USER_IDS);
      oracleParameterArray[1] = new OracleParameter("P_REPORT_NUMBER", (object) locationDetailInModel.P_REPORT_NUMBER);
      oracleParameterArray[2] = new OracleParameter("P_PARAMETER_ID", (object) locationDetailInModel.P_PARAMETER_ID);
      oracleParameterArray[3] = new OracleParameter("P_STATUS", OracleType.NVarChar, 500, this.P_STATUS);
      oracleParameterArray[3].Direction = ParameterDirection.Output;
      oracleParameterArray[4] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, this.P_ERROR_MSG);
      oracleParameterArray[4].Direction = ParameterDirection.Output;
      oracleParameterArray[5] = new OracleParameter("P_SEARCH", (object) locationDetailInModel.P_SEARCH);
      oracleParameterArray[6] = new OracleParameter("P_NUM", (object) locationDetailInModel.P_NUM);
      oracleParameterArray[7] = new OracleParameter("R_PAGE", (object) locationDetailInModel.R_PAGE);
      oracleParameterArray[8] = new OracleParameter("T_CNT", (object) locationDetailInModel.T_CNT);
      oracleParameterArray[8].Direction = ParameterDirection.Output;
      oracleParameterArray[9] = new OracleParameter("RETVAL", OracleType.Cursor);
      oracleParameterArray[9].Direction = ParameterDirection.Output;
      return ManageLocationData.ExecuteLocationDataset(DALShared.IExpnsePackage + ".EXL_IEXPENSE_MOB_LOC_LIST_PRC", oracleParameterArray);
    }

    internal static LocationDetailModel ExecuteLocationDataset(
      string commandText,
      params OracleParameter[] commandParameters)
    {
      string connectionString = ConfigurationManager.ConnectionStrings["ConnectioniExpnse"].ConnectionString.ToString();
      LocationDetailModel locationDetailModel = new LocationDetailModel();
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
            BaseBR<LocationDetailOutModel>.AttachParameters(oracleCommand, commandParameters);
            new OracleDataAdapter(oracleCommand).Fill(dataSet);
            locationDetailModel.listLocation = dataSet.Tables[0];
            locationDetailModel.P_STATUS = oracleCommand.Parameters["P_STATUS"].Value.ToString();
            locationDetailModel.P_ERROR_MSG = oracleCommand.Parameters["P_ERROR_MSG"].Value.ToString();
            locationDetailModel.T_CNT = Convert.ToInt32(oracleCommand.Parameters["T_CNT"].Value.ToString());
            oracleCommand.Parameters.Clear();
            oracleCommand.Dispose();
          }
          return locationDetailModel;
        }
        finally
        {
          connection?.Close();
        }
      }
    }
  }
}
