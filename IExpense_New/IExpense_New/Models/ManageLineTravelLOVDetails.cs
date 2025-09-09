// Decompiled with JetBrains decompiler
// Type: iExpense.Models.ManageLineTravelLOVDetails
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using System.Collections.Generic;
using System.Data;
using System.Data.OracleClient;

namespace iExpense.Models
{
  public class ManageLineTravelLOVDetails : BaseBR<DeleteLineDetailModel>
  {
    internal TravelLovsDetailModel getTravelLOVs(DeleteLineDetailModel deleteLineDetailModel)
    {
      DataSet dataSet = new DataSet();
      TravelLovsDetailModel travelLoVs = new TravelLovsDetailModel();
      LOVModel t = new LOVModel();
      DataSet travelLovData = this.getTravelLOVData(deleteLineDetailModel);
      travelLoVs.listTravelType = this.BindData<LOVModel>(t, travelLovData.Tables[0]);
      travelLoVs.listTravelClass = this.BindData<LOVModel>(t, travelLovData.Tables[1]);
      return travelLoVs;
    }

    private DataSet getTravelLOVData(DeleteLineDetailModel deleteLineDetailModel)
    {
      OracleParameter[] oracleParameterArray = new OracleParameter[5]
      {
        new OracleParameter("USER_IDS", (object) deleteLineDetailModel.USER_IDS),
        new OracleParameter("RETVAL_TRAVEL_TYPE", OracleType.Cursor),
        null,
        null,
        null
      };
      oracleParameterArray[1].Direction = ParameterDirection.Output;
      oracleParameterArray[2] = new OracleParameter("RETVAL_TRAVEL_CLASS", OracleType.Cursor);
      oracleParameterArray[2].Direction = ParameterDirection.Output;
      oracleParameterArray[3] = new OracleParameter("P_STATUS", OracleType.NVarChar, 500, this.P_STATUS);
      oracleParameterArray[3].Direction = ParameterDirection.Output;
      oracleParameterArray[4] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, this.P_ERROR_MSG);
      oracleParameterArray[4].Direction = ParameterDirection.Output;
      return BaseBR<DeleteLineDetailModel>.ExecuteDataset(this.PackageName + ".EXL_IEXPENSE_MOB_TRAVEL_LOV", oracleParameterArray);
    }

    internal List<CurrencyLovsDetailModel> getCurrencyLOVs(
      DeleteLineDetailModel deleteLineDetailModel)
    {
      DataSet dataSet = new DataSet();
      DataSet currencyLovData = this.getCurrencyLOVData(deleteLineDetailModel);
      CurrencyLovsDetailModel t = new CurrencyLovsDetailModel();
      List<CurrencyLovsDetailModel> currencyLovsDetailModelList = new List<CurrencyLovsDetailModel>();
      return this.BindData<CurrencyLovsDetailModel>(t, currencyLovData.Tables[0]);
    }

    private DataSet getCurrencyLOVData(DeleteLineDetailModel deleteLineDetailModel)
    {
      OracleParameter[] oracleParameterArray = new OracleParameter[4]
      {
        new OracleParameter("USER_IDS", (object) deleteLineDetailModel.USER_IDS),
        new OracleParameter("RETVAL_CURRENCY", OracleType.Cursor),
        null,
        null
      };
      oracleParameterArray[1].Direction = ParameterDirection.Output;
      oracleParameterArray[2] = new OracleParameter("P_STATUS", OracleType.NVarChar, 500, this.P_STATUS);
      oracleParameterArray[2].Direction = ParameterDirection.Output;
      oracleParameterArray[3] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, this.P_ERROR_MSG);
      oracleParameterArray[3].Direction = ParameterDirection.Output;
      return BaseBR<DeleteLineDetailModel>.ExecuteDataset(this.PackageName + ".EXL_IEXPENSE_MOB_CURRENCY_LOV", oracleParameterArray);
    }
  }
}
