// Decompiled with JetBrains decompiler
// Type: iExpense.Models.ManageLineDetails
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using System.Data;
using System.Data.OracleClient;

namespace iExpense.Models
{
  public class ManageLineDetails : BaseBR<DeleteLineDetailModel>
  {
    internal OrcaleExecutionStatusDetailsModel DeleteAttachmentDetail(
      DeleteLineDetailModel deleteLineDetailModel)
    {
      OrcaleExecutionStatusDetailsModel statusDetailsModel = new OrcaleExecutionStatusDetailsModel();
      return this.DeleteAttachmentDetailData(deleteLineDetailModel);
    }

    private OrcaleExecutionStatusDetailsModel DeleteAttachmentDetailData(
      DeleteLineDetailModel deleteLineDetailModel)
    {
      OracleParameter[] oracleParameterArray = new OracleParameter[7]
      {
        new OracleParameter("USER_IDS", (object) deleteLineDetailModel.USER_IDS),
        new OracleParameter("P_REPORT_NUMBER", (object) deleteLineDetailModel.P_REPORT_NUMBER),
        new OracleParameter("P_REPORT_LINE_ID", (object) deleteLineDetailModel.P_REPORT_LINE_ID),
        new OracleParameter("P_STATUS", OracleType.NVarChar, 500, this.P_STATUS),
        null,
        null,
        null
      };
      oracleParameterArray[3].Direction = ParameterDirection.Output;
      oracleParameterArray[4] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, this.P_ERROR_MSG);
      oracleParameterArray[4].Direction = ParameterDirection.Output;
      oracleParameterArray[5] = new OracleParameter("P_CREDIT_CARD_TRX_ID", (object) deleteLineDetailModel.P_CREDIT_CARD_TRX_ID);
      oracleParameterArray[6] = new OracleParameter("CC_TYPE", (object) deleteLineDetailModel.CC_TYPE);
      return BaseBR<DeleteLineDetailModel>.ExecuteNonQuery(this.PackageName + ".EXL_IEXPENSE_MOB_LINE_DELETE", oracleParameterArray);
    }
  }
}
