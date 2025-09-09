// Decompiled with JetBrains decompiler
// Type: iExpense.Models.ManageFAQDetail
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using System.Collections.Generic;
using System.Data;
using System.Data.OracleClient;

namespace iExpense.Models
{
  public class ManageFAQDetail : BaseBR<FAQDetailOutModel>
  {
    internal List<FAQDetailOutModel> getFAQList(FAQDetailInModel fAQDetailInModel)
    {
      List<FAQDetailOutModel> faqDetailOutModelList = new List<FAQDetailOutModel>();
      return this.BindData<FAQDetailOutModel>(new FAQDetailOutModel(), this.getFAQListData(fAQDetailInModel).Tables[0]);
    }

    private DataSet getFAQListData(FAQDetailInModel fAQDetailInModel)
    {
      OracleParameter[] oracleParameterArray = new OracleParameter[6]
      {
        new OracleParameter("USER_IDS", (object) fAQDetailInModel.USER_IDS),
        new OracleParameter("P_CATEGORY", (object) fAQDetailInModel.P_CATEGORY),
        new OracleParameter("P_SEARCH", (object) fAQDetailInModel.P_SEARCH),
        new OracleParameter("RETVAL_FAQ", OracleType.Cursor),
        null,
        null
      };
      oracleParameterArray[3].Direction = ParameterDirection.Output;
      oracleParameterArray[4] = new OracleParameter("P_STATUS", OracleType.NVarChar, 500, this.P_STATUS);
      oracleParameterArray[4].Direction = ParameterDirection.Output;
      oracleParameterArray[5] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, this.P_ERROR_MSG);
      oracleParameterArray[5].Direction = ParameterDirection.Output;
      return BaseBR<FAQDetailOutModel>.ExecuteDataset(this.PackageName + ".EXL_IEXPENSE_MOB_FAQ_PRC", oracleParameterArray);
    }
  }
}
