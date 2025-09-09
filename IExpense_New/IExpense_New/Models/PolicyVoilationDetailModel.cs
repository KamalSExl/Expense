// Decompiled with JetBrains decompiler
// Type: iExpense.Models.PolicyVoilationDetailModel
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using System.ComponentModel.DataAnnotations;

namespace iExpense.Models
{
  public class PolicyVoilationDetailModel
  {
    [Required]
    public string USER_IDS { get; set; }

    public string P_REPORT_NUMBER { get; set; }
  }
}
