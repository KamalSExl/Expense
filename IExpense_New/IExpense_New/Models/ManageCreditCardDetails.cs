// Decompiled with JetBrains decompiler
// Type: iExpense.Models.ManageCreditCardDetails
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
  public class ManageCreditCardDetails : BaseBR<CreditCardDetailModel>
  {
    internal CreditCardModel getCreditCardDetailList(CreditCardDetailModel creditCardDetailModel)
    {
      CreditCardModel creditCardModel = new CreditCardModel();
      CreditCardModel cardDetailListData = this.getCreditCardDetailListData(creditCardDetailModel);
      cardDetailListData.listCreditCardDetailModel = cardDetailListData.dataSet == null ? new List<CreditCardDetailModel>() : this.BindData<CreditCardDetailModel>(creditCardDetailModel, cardDetailListData.dataSet.Tables[0]);
      cardDetailListData.dataSet = (DataSet) null;
      return cardDetailListData;
    }

    private CreditCardModel getCreditCardDetailListData(CreditCardDetailModel creditCardDetailModel)
    {
      OracleParameter[] oracleParameterArray = new OracleParameter[9];
      oracleParameterArray[0] = new OracleParameter("USER_IDS", (object) creditCardDetailModel.USER_IDS);
      oracleParameterArray[1] = new OracleParameter("P_REPORT_HEADER_ID", (object) creditCardDetailModel.P_REPORT_HEADER_ID);
      oracleParameterArray[2] = new OracleParameter("P_REPORT_NUMBER", (object) creditCardDetailModel.P_REPORT_NUMBER);
      oracleParameterArray[3] = new OracleParameter("RETVAL_CREDIT", OracleType.Cursor);
      oracleParameterArray[3].Direction = ParameterDirection.Output;
      oracleParameterArray[4] = new OracleParameter("P_STATUS", OracleType.NVarChar, 500, this.P_STATUS);
      oracleParameterArray[4].Direction = ParameterDirection.Output;
      oracleParameterArray[5] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, this.P_ERROR_MSG);
      oracleParameterArray[5].Direction = ParameterDirection.Output;
      oracleParameterArray[6] = new OracleParameter("P_NUM", (object) creditCardDetailModel.P_NUM);
      oracleParameterArray[7] = new OracleParameter("R_PAGE", (object) creditCardDetailModel.R_PAGE);
      oracleParameterArray[8] = new OracleParameter("T_CNT", OracleType.Number, 0);
      oracleParameterArray[8].Direction = ParameterDirection.Output;
      return ManageCreditCardDetails.ExecuteDatasetCreditCardDetailList(this.PackageName + ".EXL_IEXPENSE_MOB_CREDIT_PRC", oracleParameterArray);
    }

    internal static CreditCardModel ExecuteDatasetCreditCardDetailList(
      string commandText,
      params OracleParameter[] commandParameters)
    {
      string connectionString = ConfigurationManager.ConnectionStrings["ConnectioniExpnse"].ConnectionString.ToString();
      CreditCardModel creditCardModel = new CreditCardModel();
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
          BaseBR<CreditCardDetailModel>.AttachParameters(oracleCommand, commandParameters);
          new OracleDataAdapter(oracleCommand).Fill(dataSet);
          statusDetailsModel.P_STATUS = oracleCommand.Parameters["P_STATUS"].Value.ToString();
          statusDetailsModel.P_ERROR_MSG = oracleCommand.Parameters["P_ERROR_MSG"].Value.ToString();
          creditCardModel.T_CNT = (int) Convert.ToInt16(oracleCommand.Parameters["T_CNT"].Value.ToString());
          creditCardModel.dataSet = dataSet;
          oracleCommand.Parameters.Clear();
          oracleCommand.Dispose();
        }
        return creditCardModel;
      }
    }

    internal CreditLineExecutionDetailModel PutCreditCardLineDetail(
      CreditCardLineDetailModel creditCardLineDetailModel)
    {
      CreditLineExecutionDetailModel executionDetailModel = new CreditLineExecutionDetailModel();
      return this.PutCreditCardLineDetailData(creditCardLineDetailModel);
    }

    private CreditLineExecutionDetailModel PutCreditCardLineDetailData(
      CreditCardLineDetailModel creditCardLineDetailModel)
    {
      OracleParameter[] oracleParameterArray = new OracleParameter[35];
      oracleParameterArray[0] = new OracleParameter("USER_IDS", (object) creditCardLineDetailModel.USER_IDS);
      oracleParameterArray[1] = new OracleParameter("P_REPORT_NUMBER", (object) creditCardLineDetailModel.P_REPORT_NUMBER);
      oracleParameterArray[2] = new OracleParameter("P_REPORT_LINE_ID", (object) creditCardLineDetailModel.P_REPORT_LINE_ID);
      oracleParameterArray[2].Direction = ParameterDirection.InputOutput;
      oracleParameterArray[3] = new OracleParameter("P_LINE_SEQ", (object) creditCardLineDetailModel.P_LINE_SEQ);
      oracleParameterArray[4] = new OracleParameter("P_REPORT_DISTRIBUTION_ID", (object) creditCardLineDetailModel.P_REPORT_DISTRIBUTION_ID);
      oracleParameterArray[4].Direction = ParameterDirection.InputOutput;
      oracleParameterArray[5] = new OracleParameter("P_RECEIPT_DATE", (object) creditCardLineDetailModel.P_RECEIPT_DATE);
      oracleParameterArray[6] = new OracleParameter("P_RECEIPT_AMOUNT", (object) creditCardLineDetailModel.P_RECEIPT_AMOUNT);
      oracleParameterArray[6].Direction = ParameterDirection.InputOutput;
      oracleParameterArray[7] = new OracleParameter("P_EXPENSE_REPORT_ID", (object) creditCardLineDetailModel.P_EXPENSE_REPORT_ID);
      oracleParameterArray[8] = new OracleParameter("P_EXPENSE_TEMPLATE", (object) creditCardLineDetailModel.P_EXPENSE_TEMPLATE);
      oracleParameterArray[9] = new OracleParameter("P_PARAMETER_ID", (object) creditCardLineDetailModel.P_PARAMETER_ID);
      oracleParameterArray[10] = new OracleParameter("P_EXPENSE_TYPE", (object) creditCardLineDetailModel.P_EXPENSE_TYPE);
      oracleParameterArray[11] = new OracleParameter("P_JUSTIFICATION", (object) creditCardLineDetailModel.P_JUSTIFICATION);
      oracleParameterArray[12] = new OracleParameter("P_TASK_ID", (object) creditCardLineDetailModel.P_TASK_ID);
      oracleParameterArray[13] = new OracleParameter("P_FLEX_CONCATENATED", (object) creditCardLineDetailModel.P_FLEX_CONCATENATED);
      oracleParameterArray[14] = new OracleParameter("P_TASK_DESC", (object) creditCardLineDetailModel.P_TASK_DESC);
      oracleParameterArray[15] = new OracleParameter("P_PROJECT_CODE", (object) creditCardLineDetailModel.P_PROJECT_CODE);
      oracleParameterArray[16] = new OracleParameter("P_PROJECT_DESC", (object) creditCardLineDetailModel.P_PROJECT_DESC);
      oracleParameterArray[17] = new OracleParameter("P_SUBMITTED_BY", (object) creditCardLineDetailModel.P_SUBMITTED_BY);
      oracleParameterArray[18] = new OracleParameter("P_CURRENCY_CODE", (object) creditCardLineDetailModel.P_CURRENCY_CODE);
      oracleParameterArray[19] = new OracleParameter("P_MERCHANT_NAME", (object) creditCardLineDetailModel.P_MERCHANT_NAME);
      oracleParameterArray[20] = new OracleParameter("P_CREDIT_CARD_TRX_ID", (object) creditCardLineDetailModel.P_CREDIT_CARD_TRX_ID);
      oracleParameterArray[21] = new OracleParameter("P_STATUS", OracleType.NVarChar, 500, this.P_STATUS);
      oracleParameterArray[21].Direction = ParameterDirection.Output;
      oracleParameterArray[22] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, this.P_ERROR_MSG);
      oracleParameterArray[22].Direction = ParameterDirection.Output;
      oracleParameterArray[23] = new OracleParameter("P_NUMBER_ATTENDEES", (object) creditCardLineDetailModel.P_NUMBER_ATTENDEES);
      oracleParameterArray[24] = new OracleParameter("P_ATTENDEES", creditCardLineDetailModel.P_ATTENDEES == null ? (object) " " : (object) creditCardLineDetailModel.P_ATTENDEES);
      oracleParameterArray[25] = new OracleParameter("P_TRAVEL_TYPE", (object) creditCardLineDetailModel.P_TRAVEL_TYPE);
      oracleParameterArray[26] = new OracleParameter("P_TICKET_CLASS_CODE", (object) creditCardLineDetailModel.P_TICKET_CLASS_CODE);
      oracleParameterArray[27] = new OracleParameter("P_RECEIPT_CURRENCY_CODE", (object) creditCardLineDetailModel.P_RECEIPT_CURRENCY_CODE);
      oracleParameterArray[28] = new OracleParameter("P_RECEIPT_CONVERSION_RATE", (object) creditCardLineDetailModel.P_RECEIPT_CONVERSION_RATE);
      oracleParameterArray[29] = new OracleParameter("P_LOCATION_ID", (object) creditCardLineDetailModel.P_LOCATION_ID);
      oracleParameterArray[30] = new OracleParameter("P_LOCATION", (object) creditCardLineDetailModel.P_LOCATION);
      oracleParameterArray[31] = new OracleParameter("P_CATEGORY_CODE", (object) creditCardLineDetailModel.P_CATEGORY_CODE);
      oracleParameterArray[32] = new OracleParameter("CC_TYPE", (object) creditCardLineDetailModel.CC_TYPE);
      oracleParameterArray[33] = new OracleParameter("P_NUM_DAYS", (object) creditCardLineDetailModel.P_NUM_DAYS);
      oracleParameterArray[34] = new OracleParameter("V_RESP_ID", (object) creditCardLineDetailModel.V_RESP_ID);
      return ManageCreditCardDetails.ExecuteCreditLineNonQuery(this.PackageName + ".EXL_IEXPENSE_MOB_LINE_CARD_PRC", oracleParameterArray);
    }

    private static CreditLineExecutionDetailModel ExecuteCreditLineNonQuery(
      string commandText,
      params OracleParameter[] commandParameters)
    {
      CreditLineExecutionDetailModel executionDetailModel = new CreditLineExecutionDetailModel();
      DataSet dataSet = new DataSet();
      using (OracleConnection connection = new OracleConnection(ConfigurationManager.ConnectionStrings["ConnectioniExpnse"].ConnectionString.ToString()))
      {
        using (OracleCommand oracleCommand = new OracleCommand(commandText, connection))
        {
          connection.Open();
          oracleCommand.CommandTimeout = 1000000;
          oracleCommand.CommandType = CommandType.StoredProcedure;
          oracleCommand.Transaction = connection.BeginTransaction();
          BaseBR<CreditCardDetailModel>.AttachParameters(oracleCommand, commandParameters);
          new OracleDataAdapter(oracleCommand).Fill(dataSet);
          executionDetailModel.P_STATUS = oracleCommand.Parameters["P_STATUS"].Value.ToString();
          executionDetailModel.P_ERROR_MSG = oracleCommand.Parameters["P_ERROR_MSG"].Value.ToString();
          executionDetailModel.P_REPORT_LINE_ID = Convert.ToInt32(oracleCommand.Parameters["P_REPORT_LINE_ID"].Value.ToString());
          executionDetailModel.P_REPORT_DISTRIBUTION_ID = Convert.ToInt32(oracleCommand.Parameters["P_REPORT_DISTRIBUTION_ID"].Value.ToString());
          executionDetailModel.P_RECEIPT_AMOUNT = oracleCommand.Parameters["P_RECEIPT_AMOUNT"].Value.ToString();
          oracleCommand.Parameters.Clear();
          oracleCommand.Dispose();
        }
        return executionDetailModel;
      }
    }

    internal CreditCardCountModel getCreditCardDetailCount(
      CreditCardDetailModel creditCardDetailModel)
    {
      CreditCardCountModel objBe = new CreditCardCountModel();
      DataSet dataSet = new DataSet();
      DataSet cardDetailCountData = this.getCreditCardDetailCountData(creditCardDetailModel);
      return this.FillGenericBusinessEntityFromDatatable<CreditCardCountModel>(objBe, cardDetailCountData.Tables[0].Rows[0]);
    }

    private DataSet getCreditCardDetailCountData(CreditCardDetailModel creditCardDetailModel)
    {
      OracleParameter[] oracleParameterArray = new OracleParameter[4]
      {
        new OracleParameter("USER_IDS", (object) creditCardDetailModel.USER_IDS),
        new OracleParameter("T_CNT", OracleType.Cursor),
        null,
        null
      };
      oracleParameterArray[1].Direction = ParameterDirection.Output;
      oracleParameterArray[2] = new OracleParameter("P_STATUS", OracleType.NVarChar, 500, this.P_STATUS);
      oracleParameterArray[2].Direction = ParameterDirection.Output;
      oracleParameterArray[3] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, this.P_ERROR_MSG);
      oracleParameterArray[3].Direction = ParameterDirection.Output;
      return BaseBR<CreditCardDetailModel>.ExecuteDataset(this.PackageName + ".EXL_IEXPENSE_MOB_CREDIT_CNT", oracleParameterArray);
    }
  }
}
