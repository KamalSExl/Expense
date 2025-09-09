// Decompiled with JetBrains decompiler
// Type: iExpense.APIServiceBAL.ManagePolicyVoilations
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using iExpense.APIServiceDAL;
using iExpense.Models;
using System.Collections.Generic;
using System.Data;

namespace iExpense.APIServiceBAL
{
  public class ManagePolicyVoilations : BaseBR<PolicyVoilationListModel>
  {
    internal List<PolicyVoilationListModel> getPolicyVoilationsList(
      PolicyVoilationDetailModel policyVoilationDetailModel)
    {
      PolicyVoilationListModel t = new PolicyVoilationListModel();
      ManagePolicyVoilationData policyVoilationData1 = new ManagePolicyVoilationData();
      DataSet dataSet = new DataSet();
      DataSet policyVoilationData2 = policyVoilationData1.getPolicyVoilationData(policyVoilationDetailModel);
      List<PolicyVoilationListModel> voilationListModelList = new List<PolicyVoilationListModel>();
      return this.BindData<PolicyVoilationListModel>(t, policyVoilationData2.Tables[0]);
    }

    internal PolicyVoilationCheckDetailModel getPolicyVoilationsDetail(
      PolicyVoilationDetailModel policyVoilationDetailModel)
    {
      PolicyVoilationCheckDetailModel checkDetailModel = new PolicyVoilationCheckDetailModel();
      return new ManagePolicyVoilationData().getPolicyVoilationCheckData(policyVoilationDetailModel);
    }

    internal List<PolicyVoilationListModel> getLinePolicyVoilationsList(
      LinePolicyVoilationDetailModel linePolicyVoilationDetailModel)
    {
      PolicyVoilationListModel t = new PolicyVoilationListModel();
      ManagePolicyVoilationData policyVoilationData1 = new ManagePolicyVoilationData();
      DataSet dataSet = new DataSet();
      DataSet policyVoilationData2 = policyVoilationData1.getPolicyVoilationData(linePolicyVoilationDetailModel);
      List<PolicyVoilationListModel> voilationListModelList = new List<PolicyVoilationListModel>();
      return this.BindData<PolicyVoilationListModel>(t, policyVoilationData2.Tables[0]);
    }
  }
}
