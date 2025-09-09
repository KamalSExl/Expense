// Decompiled with JetBrains decompiler
// Type: iExpense.Models.CurrencyRateInModel
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using System;

namespace iExpense.Models
{
  public class CurrencyRateInModel
  {
    public string USER_IDS { get; set; }

    public string P_REPORT_NUMBER { get; set; }

    public DateTime P_RECEIPT_DATE { get; set; }

    public string P_RECEIPT_CURRENCY { get; set; }

    public string P_REIMBURSE_CURRENCY { get; set; }
  }
}
