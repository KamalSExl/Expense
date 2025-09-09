// Decompiled with JetBrains decompiler
// Type: iExpense.Models.ManageExpenseDetail
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using System.Data;
using System.Data.OracleClient;

namespace iExpense.Models
{
  public class ManageExpenseDetail : BaseBR<ExpenseReportDetailModel>
  {
    internal OrcaleExecutionStatusDetailsModel PutExpenseReportDetail(
      ExpenseReportDetailModel expenseReportDetailModel)
    {
      OrcaleExecutionStatusDetailsModel statusDetailsModel = new OrcaleExecutionStatusDetailsModel();
      return this.PutExpenseReportDetailData(expenseReportDetailModel);
    }

    private OrcaleExecutionStatusDetailsModel PutExpenseReportDetailData(
      ExpenseReportDetailModel expenseReportDetailModel)
    {
      OracleParameter[] oracleParameterArray = new OracleParameter[6]
      {
        new OracleParameter("USER_IDS", (object) expenseReportDetailModel.USER_IDS),
        new OracleParameter("P_REPORT_NUMBER", (object) expenseReportDetailModel.P_REPORT_NUMBER),
        new OracleParameter("ACTION_KEY", (object) expenseReportDetailModel.ACTION_KEY),
        new OracleParameter("P_STATUS", OracleType.NVarChar, 500, this.P_STATUS),
        null,
        null
      };
      oracleParameterArray[3].Direction = ParameterDirection.Output;
      oracleParameterArray[4] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, this.P_ERROR_MSG);
      oracleParameterArray[4].Direction = ParameterDirection.Output;
      oracleParameterArray[5] = new OracleParameter("V_RESP_ID", (object) expenseReportDetailModel.V_RESP_ID);
      return BaseBR<ExpenseReportDetailModel>.ExecuteNonQuery(this.PackageName + ".EXL_IEXPENSE_MOB_REPORT_SUBMIT", oracleParameterArray);
    }

    internal OrcaleExecutionStatusDetailsModel PutExpenseApproveReject(
      ApproveRejectDetailModel approveRejectDetailModel)
    {
      OrcaleExecutionStatusDetailsModel statusDetailsModel = new OrcaleExecutionStatusDetailsModel();
      return this.PutExpenseApproveRejectData(approveRejectDetailModel);
    }

    private OrcaleExecutionStatusDetailsModel PutExpenseApproveRejectData(
      ApproveRejectDetailModel approveRejectDetailModel)
    {
      OracleParameter[] oracleParameterArray = new OracleParameter[6]
      {
        new OracleParameter("USER_IDS", (object) approveRejectDetailModel.USER_IDS),
        new OracleParameter("I_NOTIFICATION_ID", (object) approveRejectDetailModel.I_NOTIFICATION_ID),
        new OracleParameter("I_ACTION", (object) approveRejectDetailModel.I_ACTION),
        new OracleParameter("I_ACTION_COMMENT", (object) approveRejectDetailModel.I_ACTION_COMMENT),
        new OracleParameter("P_STATUS", OracleType.NVarChar, 500, this.P_STATUS),
        null
      };
      oracleParameterArray[4].Direction = ParameterDirection.Output;
      oracleParameterArray[5] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, this.P_ERROR_MSG);
      oracleParameterArray[5].Direction = ParameterDirection.Output;
      return BaseBR<ExpenseReportDetailModel>.ExecuteNonQuery(this.PackageName + ".EXL_IEXPENSE_APPROVE_ACTION", oracleParameterArray);
    }

    internal NotificationDetailModel GetExpenseNotificationDetail(
      NotificationDetailModel notificationDetailModel)
    {
      DataSet dataSet = new DataSet();
      DataSet notificationDetailData = this.GetExpenseNotificationDetailData(notificationDetailModel);
      if (notificationDetailData.Tables[0].Rows.Count > 0)
        notificationDetailModel = this.FillGenericBusinessEntityFromDatatable<NotificationDetailModel>(notificationDetailModel, notificationDetailData.Tables[0].Rows[0]);
      return notificationDetailModel;
    }

    private DataSet GetExpenseNotificationDetailData(NotificationDetailModel notificationDetailModel)
    {
      OracleParameter[] oracleParameterArray = new OracleParameter[5]
      {
        new OracleParameter("USER_IDS", (object) notificationDetailModel.USER_IDS),
        new OracleParameter("I_NOTIFICATION_ID", (object) notificationDetailModel.I_NOTIFICATION_ID),
        new OracleParameter("RETVAL", OracleType.Cursor),
        null,
        null
      };
      oracleParameterArray[2].Direction = ParameterDirection.Output;
      oracleParameterArray[3] = new OracleParameter("P_STATUS", OracleType.NVarChar, 500, this.P_STATUS);
      oracleParameterArray[3].Direction = ParameterDirection.Output;
      oracleParameterArray[4] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, this.P_ERROR_MSG);
      oracleParameterArray[4].Direction = ParameterDirection.Output;
      return BaseBR<ExpenseReportDetailModel>.ExecuteDataset(this.PackageName + ".EXL_IEXPENSE_MOB_NOTIFY_DETAIL", oracleParameterArray);
    }
  }
}
