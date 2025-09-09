// Decompiled with JetBrains decompiler
// Type: iExpense.Models.ManageCurrencyRate
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using System.Data;
using System.Data.OracleClient;

namespace iExpense.Models
{
  public class ManageCurrencyRate : BaseBR<CurrencyRateOutModel>
  {
    internal CurrencyRateOutModel GetCurrencyRateDetail(CurrencyRateInModel currencyRateInModel)
    {
      DataSet dataSet = new DataSet();
      DataSet currencyRateDetailData = this.GetCurrencyRateDetailData(currencyRateInModel);
      CurrencyRateOutModel objBE = new CurrencyRateOutModel();
      return currencyRateDetailData.Tables[0].Rows.Count > 0 ? this.FillGenericBusinessEntityFromDatatable(objBE, currencyRateDetailData.Tables[0].Rows[0]) : objBE;
    }

    private DataSet GetCurrencyRateDetailData(CurrencyRateInModel currencyRateInModel)
    {
      OracleParameter[] oracleParameterArray = new OracleParameter[8];
      oracleParameterArray[0] = new OracleParameter("USER_IDS", (object) currencyRateInModel.USER_IDS);
      oracleParameterArray[1] = new OracleParameter("RETVAL_CURR_RATES", OracleType.Cursor);
      oracleParameterArray[1].Direction = ParameterDirection.Output;
      oracleParameterArray[2] = new OracleParameter("P_STATUS", OracleType.NVarChar, 500, this.P_STATUS);
      oracleParameterArray[2].Direction = ParameterDirection.Output;
      oracleParameterArray[3] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, this.P_ERROR_MSG);
      oracleParameterArray[3].Direction = ParameterDirection.Output;
      oracleParameterArray[4] = new OracleParameter("P_RECEIPT_CURRENCY", (object) currencyRateInModel.P_RECEIPT_CURRENCY);
      oracleParameterArray[5] = new OracleParameter("P_RECEIPT_DATE", (object) currencyRateInModel.P_RECEIPT_DATE);
      oracleParameterArray[6] = new OracleParameter("P_REIMBURSE_CURRENCY", (object) currencyRateInModel.P_REIMBURSE_CURRENCY);
      oracleParameterArray[7] = new OracleParameter("P_REPORT_NUMBER", (object) currencyRateInModel.P_REPORT_NUMBER);
      return BaseBR<CurrencyRateOutModel>.ExecuteDataset(this.PackageName + ".EXL_IEXPENSE_CURR_RATES_PRC", oracleParameterArray);
    }
  }
}
