// Decompiled with JetBrains decompiler
// Type: iExpense.Models.ApproveRejectDetailModel
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

namespace iExpense.Models
{
  public class ApproveRejectDetailModel
  {
    public string USER_IDS { get; set; }

    public int I_NOTIFICATION_ID { get; set; }

    public string I_ACTION { get; set; }

    public string I_ACTION_COMMENT { get; set; }
  }
}
