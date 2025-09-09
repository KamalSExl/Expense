// Decompiled with JetBrains decompiler
// Type: iExpense.APIServiceBAL.ManageLocationDetails
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using iExpense.APIServiceDAL;
using iExpense.Models;

namespace iExpense.APIServiceBAL
{
  public class ManageLocationDetails : BaseBR<LocationDetailOutModel>
  {
    internal LocationDetailModel getLocationLOV(LocationDetailInModel locationDetailInModel)
    {
      LocationDetailModel locationDetailModel = new LocationDetailModel();
      ManageLocationData manageLocationData = new ManageLocationData();
      LocationDetailOutModel locationDetailOutModel = new LocationDetailOutModel();
      return manageLocationData.getLocationLOVData(locationDetailInModel);
    }
  }
}
