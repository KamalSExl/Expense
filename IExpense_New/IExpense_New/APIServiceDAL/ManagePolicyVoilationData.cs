// Decompiled with JetBrains decompiler
// Type: iExpense.APIServiceDAL.ManagePolicyVoilationData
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
  public class ManagePolicyVoilationData : BaseBR<PolicyVoilationListModel>
  {
    internal DataSet getPolicyVoilationData(
      PolicyVoilationDetailModel policyVoilationDetailModel)
    {
      OracleParameter[] oracleParameterArray = new OracleParameter[10];
      oracleParameterArray[0] = new OracleParameter("USER_IDS", (object) policyVoilationDetailModel.USER_IDS);
      oracleParameterArray[1] = new OracleParameter("P_REPORT_NUMBER", (object) policyVoilationDetailModel.P_REPORT_NUMBER);
      oracleParameterArray[2] = new OracleParameter("P_STATUS", OracleType.NVarChar, 500, this.P_STATUS);
      oracleParameterArray[2].Direction = ParameterDirection.Output;
      oracleParameterArray[3] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, this.P_ERROR_MSG);
      oracleParameterArray[3].Direction = ParameterDirection.Output;
      oracleParameterArray[4] = new OracleParameter("RETVAL_POLICY_VIO_LIST", OracleType.Cursor);
      oracleParameterArray[4].Direction = ParameterDirection.Output;
      return BaseBR<PolicyVoilationListModel>.ExecuteDataset(DALShared.IExpnsePackage + ".EXL_IEXPENSE_MOB_POL_VIO_LIST", oracleParameterArray);
    }

    internal DataSet getPolicyVoilationData(
      LinePolicyVoilationDetailModel linePolicyVoilationDetailModel)
    {
      OracleParameter[] oracleParameterArray = new OracleParameter[10];
      oracleParameterArray[0] = new OracleParameter("USER_IDS", (object) linePolicyVoilationDetailModel.USER_IDS);
      oracleParameterArray[1] = new OracleParameter("P_REPORT_NUMBER", (object) linePolicyVoilationDetailModel.P_REPORT_NUMBER);
      oracleParameterArray[2] = new OracleParameter("P_STATUS", OracleType.NVarChar, 500, this.P_STATUS);
      oracleParameterArray[2].Direction = ParameterDirection.Output;
      oracleParameterArray[3] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, this.P_ERROR_MSG);
      oracleParameterArray[3].Direction = ParameterDirection.Output;
      oracleParameterArray[4] = new OracleParameter("RETVAL_POLICY_VIO_LIST", OracleType.Cursor);
      oracleParameterArray[4].Direction = ParameterDirection.Output;
      oracleParameterArray[5] = new OracleParameter("P_DIST_LINE_NUMBER", (object) linePolicyVoilationDetailModel.P_DIST_LINE_NUMBER);
      return BaseBR<PolicyVoilationListModel>.ExecuteDataset(DALShared.IExpnsePackage + ".EXL_IEXPENSE_MOB_POL_VIO_LINE", oracleParameterArray);
    }

    internal PolicyVoilationCheckDetailModel getPolicyVoilationCheckData(
      PolicyVoilationDetailModel policyVoilationDetailModel)
    {
      PolicyVoilationCheckDetailModel checkDetailModel = new PolicyVoilationCheckDetailModel();
      OracleParameter[] oracleParameterArray = new OracleParameter[6]
      {
        new OracleParameter("USER_IDS", (object) policyVoilationDetailModel.USER_IDS),
        new OracleParameter("P_REPORT_NUMBER", (object) policyVoilationDetailModel.P_REPORT_NUMBER),
        new OracleParameter("P_STATUS", OracleType.NVarChar, 500, this.P_STATUS),
        null,
        null,
        null
      };
      oracleParameterArray[2].Direction = ParameterDirection.Output;
      oracleParameterArray[3] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, this.P_ERROR_MSG);
      oracleParameterArray[3].Direction = ParameterDirection.Output;
      oracleParameterArray[4] = new OracleParameter("POLICY_CHECK_CNT", (object) checkDetailModel.POLICY_CHECK_CNT);
      oracleParameterArray[4].Direction = ParameterDirection.Output;
      oracleParameterArray[5] = new OracleParameter("POLICY_CHECK_FLAG", OracleType.NVarChar, 500, checkDetailModel.POLICY_CHECK_FLAG);
      oracleParameterArray[5].Direction = ParameterDirection.Output;
      return ManagePolicyVoilationData.ExecutePolicyVoilation(DALShared.IExpnsePackage + ".EXL_IEXPENSE_MOB_POLICY_CHECK", oracleParameterArray);
    }

    internal static PolicyVoilationCheckDetailModel ExecutePolicyVoilation(
      string commandText,
      params OracleParameter[] commandParameters)
    {
      string connectionString = ConfigurationManager.ConnectionStrings["ConnectioniExpnse"].ConnectionString.ToString();
      PolicyVoilationCheckDetailModel checkDetailModel = new PolicyVoilationCheckDetailModel();
      DataSet dataSet = new DataSet();
      using (OracleConnection connection = new OracleConnection(connectionString))
      {
        try
        {
          connection.Open();
          using (OracleCommand oracleCommand = new OracleCommand(commandText, connection))
          {
            oracleCommand.CommandTimeout = 1000000;
            oracleCommand.CommandType = CommandType.StoredProcedure;
            oracleCommand.Transaction = connection.BeginTransaction();
            BaseBR<PolicyVoilationListModel>.AttachParameters(oracleCommand, commandParameters);
            new OracleDataAdapter(oracleCommand).Fill(dataSet);
            checkDetailModel.P_STATUS = oracleCommand.Parameters["P_STATUS"].Value.ToString();
            checkDetailModel.P_ERROR_MSG = oracleCommand.Parameters["P_ERROR_MSG"].Value.ToString();
            checkDetailModel.POLICY_CHECK_CNT = (Decimal) Convert.ToInt32(oracleCommand.Parameters["POLICY_CHECK_CNT"].Value.ToString());
            checkDetailModel.POLICY_CHECK_FLAG = Convert.ToString(oracleCommand.Parameters["POLICY_CHECK_FLAG"].Value.ToString());
            oracleCommand.Parameters.Clear();
            oracleCommand.Dispose();
          }
        }
        finally
        {
          connection?.Close();
        }
        return checkDetailModel;
      }
    }
  }
}
