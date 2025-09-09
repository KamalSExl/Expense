// Decompiled with JetBrains decompiler
// Type: iExpense.Models.CreditLineExecutionDetailModel
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

namespace iExpense.Models
{
  public class CreditLineExecutionDetailModel
  {
    public string P_STATUS { get; set; }

    public string P_ERROR_MSG { get; set; }

    public int P_REPORT_LINE_ID { get; set; }

    public int P_REPORT_DISTRIBUTION_ID { get; set; }

    public string P_RECEIPT_AMOUNT { get; set; }
  }
}
