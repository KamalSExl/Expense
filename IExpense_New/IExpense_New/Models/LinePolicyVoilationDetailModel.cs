// Decompiled with JetBrains decompiler
// Type: iExpense.Models.LinePolicyVoilationDetailModel
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using System.ComponentModel.DataAnnotations;

namespace iExpense.Models
{
  public class LinePolicyVoilationDetailModel
  {
    [Required]
    public string USER_IDS { get; set; }

    public string P_REPORT_NUMBER { get; set; }

    [Required]
    public int P_DIST_LINE_NUMBER { get; set; }
  }
}
