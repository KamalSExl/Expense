// Decompiled with JetBrains decompiler
// Type: iExpense.APIServiceBAL.ManagePerDiemDetails
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using iExpense.APIServiceDAL;
using iExpense.Models;
using System.Collections.Generic;
using System.Data;

namespace iExpense.APIServiceBAL
{
  public class ManagePerDiemDetails : BaseBR<PerDiemOutDetailModel>
  {
    internal List<PerDiemOutDetailModel> getPerDiemList(PerDiemDetailModel perDiemDetailModel)
    {
      List<PerDiemOutDetailModel> diemOutDetailModelList = new List<PerDiemOutDetailModel>();
      PerDiemOutDetailModel t = new PerDiemOutDetailModel();
      ManagePerDiemData managePerDiemData = new ManagePerDiemData();
      DataSet dataSet = new DataSet();
      DataSet perDiemData = managePerDiemData.getPerDiemData(perDiemDetailModel);
      return this.BindData<PerDiemOutDetailModel>(t, perDiemData.Tables[0]);
    }
  }
}
