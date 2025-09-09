// Decompiled with JetBrains decompiler
// Type: iExpense.Models.DeleteLineDetailModel
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

namespace iExpense.Models
{
  public class DeleteLineDetailModel
  {
    public string USER_IDS { get; set; }

    public string P_REPORT_NUMBER { get; set; }

    public int? P_REPORT_LINE_ID { get; set; }

    public int P_CREDIT_CARD_TRX_ID { get; set; }

    public string CC_TYPE { get; set; }
  }
}
