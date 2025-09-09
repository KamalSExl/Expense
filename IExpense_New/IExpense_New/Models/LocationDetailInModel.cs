// Decompiled with JetBrains decompiler
// Type: iExpense.Models.LocationDetailInModel
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using System.ComponentModel.DataAnnotations;

namespace iExpense.Models
{
  public class LocationDetailInModel
  {
    [Required]
    public string USER_IDS { get; set; }

    public string P_REPORT_NUMBER { get; set; }

    public int P_PARAMETER_ID { get; set; }

    public string P_SEARCH { get; set; }

    public int P_NUM { get; set; }

    public int R_PAGE { get; set; }

    public int T_CNT { get; set; }
  }
}
