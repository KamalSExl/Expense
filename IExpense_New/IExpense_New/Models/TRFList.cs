// Decompiled with JetBrains decompiler
// Type: iExpense.Models.TRFList
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OracleClient;

namespace iExpense.Models
{
  public class TRFList : BaseBR<TRFLovINModel>
  {
    internal TRFLOVModel getTRFLovList(TRFLovINModel tRFLovModel)
    {
      TRFLOVModel trflovModel = new TRFLOVModel();
      TRFLovOUTModel t = new TRFLovOUTModel();
      TRFLOVModel trfLovList = this.gettrfLovListData(tRFLovModel);
      trfLovList.listTRFLov = trfLovList.dataSet == null ? new List<TRFLovOUTModel>() : this.BindData<TRFLovOUTModel>(t, trfLovList.dataSet.Tables[0]);
      trfLovList.dataSet = (DataSet) null;
      return trfLovList;
    }

    private TRFLOVModel gettrfLovListData(TRFLovINModel tRFLovModel)
    {
      OracleParameter[] oracleParameterArray = new OracleParameter[10];
      oracleParameterArray[0] = new OracleParameter("USER_IDS", (object) tRFLovModel.USER_IDS);
      oracleParameterArray[1] = new OracleParameter("P_SEARCH", (object) tRFLovModel.P_SEARCH);
      oracleParameterArray[2] = new OracleParameter("P_REPORT_NUMBER", (object) tRFLovModel.P_REPORT_NUMBER);
      oracleParameterArray[3] = new OracleParameter("RETVAL", OracleType.Cursor);
      oracleParameterArray[3].Direction = ParameterDirection.Output;
      oracleParameterArray[4] = new OracleParameter("P_STATUS", OracleType.NVarChar, 500, this.P_STATUS);
      oracleParameterArray[4].Direction = ParameterDirection.Output;
      oracleParameterArray[5] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, this.P_ERROR_MSG);
      oracleParameterArray[5].Direction = ParameterDirection.Output;
      oracleParameterArray[6] = new OracleParameter("P_NUM", (object) tRFLovModel.P_NUM);
      oracleParameterArray[7] = new OracleParameter("R_PAGE", (object) tRFLovModel.R_PAGE);
      oracleParameterArray[8] = new OracleParameter("T_CNT", OracleType.Number, 0);
      oracleParameterArray[8].Direction = ParameterDirection.Output;
      oracleParameterArray[9] = new OracleParameter("V_RESP_ID", (object) tRFLovModel.V_RESP_ID);
      return TRFList.ExecuteDatasetTRFLOVList(this.PackageName + ".EXL_IEXPENSE_MOB_TRF_LOV_PRC", oracleParameterArray);
    }

    internal static TRFLOVModel ExecuteDatasetTRFLOVList(
      string commandText,
      params OracleParameter[] commandParameters)
    {
      string connectionString = ConfigurationManager.ConnectionStrings["ConnectioniExpnse"].ConnectionString.ToString();
      TRFLOVModel trflovModel = new TRFLOVModel();
      OrcaleExecutionStatusDetailsModel statusDetailsModel = new OrcaleExecutionStatusDetailsModel();
      DataSet dataSet = new DataSet();
      using (OracleConnection connection = new OracleConnection(connectionString))
      {
        using (OracleCommand oracleCommand = new OracleCommand(commandText, connection))
        {
          connection.Open();
          oracleCommand.CommandTimeout = 1000000;
          oracleCommand.CommandType = CommandType.StoredProcedure;
          oracleCommand.Transaction = connection.BeginTransaction();
          BaseBR<TRFLovINModel>.AttachParameters(oracleCommand, commandParameters);
          new OracleDataAdapter(oracleCommand).Fill(dataSet);
          statusDetailsModel.P_STATUS = oracleCommand.Parameters["P_STATUS"].Value.ToString();
          statusDetailsModel.P_ERROR_MSG = oracleCommand.Parameters["P_ERROR_MSG"].Value.ToString();
          trflovModel.T_CNT = (int) Convert.ToInt16(oracleCommand.Parameters["T_CNT"].Value.ToString());
          trflovModel.dataSet = dataSet;
          oracleCommand.Parameters.Clear();
          oracleCommand.Dispose();
        }
        return trflovModel;
      }
    }
  }
}
