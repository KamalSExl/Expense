// Decompiled with JetBrains decompiler
// Type: iExpense.APIServiceDAL.ManagePerDiemData
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using iExpense.Models;
using System.Data;
using System.Data.OracleClient;

namespace iExpense.APIServiceDAL
{
  public class ManagePerDiemData : BaseBR<PerDiemOutDetailModel>
  {
    internal DataSet getPerDiemData(PerDiemDetailModel perDiemDetailModel)
    {
      OracleParameter[] oracleParameterArray = new OracleParameter[10];
      oracleParameterArray[0] = new OracleParameter("USER_IDS", (object) perDiemDetailModel.USER_IDS);
      oracleParameterArray[1] = new OracleParameter("P_EXPENSE_TEMPLATE", (object) perDiemDetailModel.P_EXPENSE_TEMPLATE);
      oracleParameterArray[2] = new OracleParameter("P_STATUS", OracleType.NVarChar, 500, this.P_STATUS);
      oracleParameterArray[2].Direction = ParameterDirection.Output;
      oracleParameterArray[3] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, this.P_ERROR_MSG);
      oracleParameterArray[3].Direction = ParameterDirection.Output;
      oracleParameterArray[4] = new OracleParameter("RETVAL_EXPENSE_TEMPLATE", OracleType.Cursor);
      oracleParameterArray[4].Direction = ParameterDirection.Output;
      return BaseBR<PerDiemOutDetailModel>.ExecuteDataset(DALShared.IExpnsePackage + ".EXL_IEXPENSE_MOB_PER_DIEM_LOV", oracleParameterArray);
    }
  }
}
