// Decompiled with JetBrains decompiler
// Type: iExpense.Models.ManageDisclaimer
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using System.Configuration;
using System.Data;
using System.Data.OracleClient;

namespace iExpense.Models
{
  public class ManageDisclaimer : BaseBR<DisclaimerDetailModel>
  {
    internal DisclaimerDetailModel GetDisclaimerDetail(DisclaimerInputModel disclaimerInputModel)
    {
      DisclaimerDetailModel disclaimerDetailModel = new DisclaimerDetailModel();
      return this.GetDisclaimerDetailData(disclaimerInputModel);
    }

    private DisclaimerDetailModel GetDisclaimerDetailData(DisclaimerInputModel disclaimerInputModel)
    {
      OracleParameter[] oracleParameterArray = new OracleParameter[11];
      oracleParameterArray[0] = new OracleParameter("USER_IDS", (object) disclaimerInputModel.USER_IDS);
      oracleParameterArray[1] = new OracleParameter("P_ACTION", (object) disclaimerInputModel.P_ACTION);
      oracleParameterArray[2] = new OracleParameter("P_DISCLAIMER_FLAG", OracleType.NVarChar, 500, disclaimerInputModel.P_DISCLAIMER_FLAG);
      oracleParameterArray[2].Direction = ParameterDirection.Output;
      oracleParameterArray[3] = new OracleParameter("P_DISCLAIMER_TEXT", OracleType.Clob, 5000, disclaimerInputModel.P_DISCLAIMER_TEXT);
      oracleParameterArray[3].Direction = ParameterDirection.Output;
      oracleParameterArray[4] = new OracleParameter("P_STATUS", OracleType.NVarChar, 500, this.P_STATUS);
      oracleParameterArray[4].Direction = ParameterDirection.Output;
      oracleParameterArray[5] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, this.P_ERROR_MSG);
      oracleParameterArray[5].Direction = ParameterDirection.Output;
      oracleParameterArray[6] = new OracleParameter("P_USER_STATUS", OracleType.NVarChar, 500, disclaimerInputModel.P_USER_STATUS);
      oracleParameterArray[6].Direction = ParameterDirection.Output;
      oracleParameterArray[7] = new OracleParameter("P_FULL_NAME", OracleType.NVarChar, 500, disclaimerInputModel.P_USER_STATUS);
      oracleParameterArray[7].Direction = ParameterDirection.Output;
      oracleParameterArray[8] = new OracleParameter("P_EMAIL", OracleType.NVarChar, 500, disclaimerInputModel.P_EMAIL == null ? " " : disclaimerInputModel.P_EMAIL);
      oracleParameterArray[8].Direction = ParameterDirection.Output;
      oracleParameterArray[9] = new OracleParameter("P_FIRST_NAME", OracleType.NVarChar, 500, disclaimerInputModel.P_EMAIL == null ? " " : disclaimerInputModel.P_FIRST_NAME);
      oracleParameterArray[9].Direction = ParameterDirection.Output;
      oracleParameterArray[10] = new OracleParameter("V_RESP_ID", (object) disclaimerInputModel.V_RESP_ID);
      return ManageDisclaimer.ExecuteNonQueryDisclaimer(this.PackageName + ".EXL_IEXPENSE_MOB_DISCLAIMER", oracleParameterArray);
    }

    internal static DisclaimerDetailModel ExecuteNonQueryDisclaimer(
      string commandText,
      params OracleParameter[] commandParameters)
    {
      string connectionString = ConfigurationManager.ConnectionStrings["ConnectioniExpnse"].ConnectionString.ToString();
      DisclaimerDetailModel disclaimerDetailModel = new DisclaimerDetailModel();
      DataSet dataSet = new DataSet();
      using (OracleConnection connection = new OracleConnection(connectionString))
      {
        using (OracleCommand oracleCommand = new OracleCommand(commandText, connection))
        {
          connection.Open();
          oracleCommand.CommandTimeout = 1000000;
          oracleCommand.CommandType = CommandType.StoredProcedure;
          oracleCommand.Transaction = connection.BeginTransaction();
          BaseBR<DisclaimerDetailModel>.AttachParameters(oracleCommand, commandParameters);
          new OracleDataAdapter(oracleCommand).Fill(dataSet);
          disclaimerDetailModel.P_STATUS = oracleCommand.Parameters["P_STATUS"].Value.ToString();
          disclaimerDetailModel.P_ERROR_MSG = oracleCommand.Parameters["P_ERROR_MSG"].Value.ToString();
          disclaimerDetailModel.P_DISCLAIMER_FLAG = oracleCommand.Parameters["P_DISCLAIMER_FLAG"].Value.ToString();
          disclaimerDetailModel.P_USER_STATUS = oracleCommand.Parameters["P_USER_STATUS"].Value.ToString();
          disclaimerDetailModel.P_DISCLAIMER_TEXT = ((OracleLob) oracleCommand.Parameters["P_DISCLAIMER_TEXT"].Value).Value.ToString();
          disclaimerDetailModel.P_FULL_NAME = oracleCommand.Parameters["P_FULL_NAME"].Value.ToString();
          disclaimerDetailModel.P_EMAIL = oracleCommand.Parameters["P_EMAIL"].Value.ToString();
          disclaimerDetailModel.P_FIRST_NAME = oracleCommand.Parameters["P_FIRST_NAME"].Value.ToString();
          oracleCommand.Parameters.Clear();
          oracleCommand.Dispose();
        }
        return disclaimerDetailModel;
      }
    }
  }
}
