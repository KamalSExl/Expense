// Decompiled with JetBrains decompiler
// Type: iExpense.Models.DisclaimerInputModel
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

namespace iExpense.Models
{
  public class DisclaimerInputModel
  {
    public string USER_IDS { get; set; }

    public string P_ACTION { get; set; }

    public string P_DISCLAIMER_FLAG { get; set; }

    public string P_DISCLAIMER_TEXT { get; set; }

    public string P_USER_STATUS { get; set; }

    public string P_FULL_NAME { get; set; }

    public string P_EMAIL { get; set; }

    public string P_FIRST_NAME { get; set; }

    public int V_RESP_ID { get; set; }
  }
}
