// Decompiled with JetBrains decompiler
// Type: iExpense.Models.ManageMobileAppVersion
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using System.Data;
using System.Data.OracleClient;

namespace iExpense.Models
{
  public class ManageMobileAppVersion : BaseBR<MobileAppVersionOutModel>
  {
    internal MobileAppVersionOutModel GetMobileAppVersion(
      MobileAppVersionInModel mobileAppVersionInModel)
    {
      MobileAppVersionOutModel objBE = new MobileAppVersionOutModel();
      DataSet mobileAppVersionData = this.GetMobileAppVersionData(mobileAppVersionInModel);
      return mobileAppVersionData.Tables[0].Rows.Count > 0 ? this.FillGenericBusinessEntityFromDatatable(objBE, mobileAppVersionData.Tables[0].Rows[0]) : objBE;
    }

    private DataSet GetMobileAppVersionData(MobileAppVersionInModel mobileAppVersionInModel)
    {
      OracleParameter[] oracleParameterArray = new OracleParameter[4]
      {
        new OracleParameter("USER_IDS", (object) mobileAppVersionInModel.USER_IDS),
        new OracleParameter("RETVAL", OracleType.Cursor),
        null,
        null
      };
      oracleParameterArray[1].Direction = ParameterDirection.Output;
      oracleParameterArray[2] = new OracleParameter("P_STATUS", OracleType.NVarChar, 500, this.P_STATUS);
      oracleParameterArray[2].Direction = ParameterDirection.Output;
      oracleParameterArray[3] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, this.P_ERROR_MSG);
      oracleParameterArray[3].Direction = ParameterDirection.Output;
      return BaseBR<MobileAppVersionOutModel>.ExecuteDataset(this.PackageName + ".EXL_IEXPENSE_MOBILITY_VER_PRC", oracleParameterArray);
    }

    internal OrcaleExecutionStatusDetailsModel PutMobileAppVersion(
      MobileAppVersionOutModel mobileAppVersionOutModel)
    {
      OracleParameter[] oracleParameterArray = new OracleParameter[6]
      {
        new OracleParameter("USER_IDS", (object) mobileAppVersionOutModel.USER_IDS),
        new OracleParameter("P_ANDROID_VERSION", (object) mobileAppVersionOutModel.ANDROID_VERSION),
        new OracleParameter("P_IOS_VERSION", (object) mobileAppVersionOutModel.IOS_VERSION),
        new OracleParameter("P_IGNORE_FLAG", (object) mobileAppVersionOutModel.IGNORE_FLAG),
        new OracleParameter("P_STATUS", OracleType.NVarChar, 500, this.P_STATUS),
        null
      };
      oracleParameterArray[4].Direction = ParameterDirection.Output;
      oracleParameterArray[5] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, this.P_ERROR_MSG);
      oracleParameterArray[5].Direction = ParameterDirection.Output;
      return BaseBR<MobileAppVersionOutModel>.ExecuteNonQuery(this.PackageName + ".EXL_IEXPENSE_MOBILITY_VERSION", oracleParameterArray);
    }
  }
}
