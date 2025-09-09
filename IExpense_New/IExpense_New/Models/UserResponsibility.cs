// Decompiled with JetBrains decompiler
// Type: iExpense.Models.UserResponsibility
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
  public class UserResponsibility : BaseBR<UserResponsibilityINModel>
  {
    internal UserResponsibilityLOVModel getUserResponsibilityList(
      UserResponsibilityINModel tRFLovModel)
    {
      UserResponsibilityLOVModel responsibilityLovModel = new UserResponsibilityLOVModel();
      UserResponsibilityOUTModel t = new UserResponsibilityOUTModel();
      UserResponsibilityLOVModel responsibilityList = this.gettrfLovListData(tRFLovModel);
      responsibilityList.listTRFLov = responsibilityList.dataSet == null ? new List<UserResponsibilityOUTModel>() : this.BindData<UserResponsibilityOUTModel>(t, responsibilityList.dataSet.Tables[0]);
      responsibilityList.dataSet = (DataSet) null;
      return responsibilityList;
    }

    private UserResponsibilityLOVModel gettrfLovListData(UserResponsibilityINModel tRFLovModel)
    {
      OracleParameter[] oracleParameterArray = new OracleParameter[5]
      {
        new OracleParameter("USER_IDS", (object) tRFLovModel.USER_IDS),
        new OracleParameter("RETVAL", OracleType.Cursor),
        null,
        null,
        null
      };
      oracleParameterArray[1].Direction = ParameterDirection.Output;
      oracleParameterArray[2] = new OracleParameter("P_STATUS", OracleType.NVarChar, 500, this.P_STATUS);
      oracleParameterArray[2].Direction = ParameterDirection.Output;
      oracleParameterArray[3] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, this.P_ERROR_MSG);
      oracleParameterArray[3].Direction = ParameterDirection.Output;
      oracleParameterArray[4] = new OracleParameter("T_CNT", (object) tRFLovModel.T_CNT);
      oracleParameterArray[4].Direction = ParameterDirection.Output;
      return UserResponsibility.ExecuteDatasetTRFLOVList(this.PackageName + ".EXL_IEXPENSE_USER_RESP_PRC", oracleParameterArray);
    }

    internal static UserResponsibilityLOVModel ExecuteDatasetTRFLOVList(
      string commandText,
      params OracleParameter[] commandParameters)
    {
      string connectionString = ConfigurationManager.ConnectionStrings["ConnectioniExpnse"].ConnectionString.ToString();
      UserResponsibilityLOVModel responsibilityLovModel = new UserResponsibilityLOVModel();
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
          BaseBR<UserResponsibilityINModel>.AttachParameters(oracleCommand, commandParameters);
          new OracleDataAdapter(oracleCommand).Fill(dataSet);
          statusDetailsModel.P_STATUS = oracleCommand.Parameters["P_STATUS"].Value.ToString();
          statusDetailsModel.P_ERROR_MSG = oracleCommand.Parameters["P_ERROR_MSG"].Value.ToString();
          responsibilityLovModel.T_CNT = Convert.ToInt32(oracleCommand.Parameters["T_CNT"].Value.ToString());
          responsibilityLovModel.dataSet = dataSet;
          oracleCommand.Parameters.Clear();
          oracleCommand.Dispose();
        }
        return responsibilityLovModel;
      }
    }
  }
}
