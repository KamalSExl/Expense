// Decompiled with JetBrains decompiler
// Type: iExpense.Models.TravelLovsDetailModel
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using System.Collections.Generic;

namespace iExpense.Models
{
  public class TravelLovsDetailModel
  {
    public List<LOVModel> listTravelType { get; set; }

    public List<LOVModel> listTravelClass { get; set; }

    public string P_STATUS { get; set; }

    public string P_ERROR_MSG { get; set; }
  }
}
