// Decompiled with JetBrains decompiler
// Type: iExpense.Models.CurrencyRateOutModel
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using System;

namespace iExpense.Models
{
  public class CurrencyRateOutModel
  {
    public string FROM_CURRENCY { get; set; }

    public string TO_CURRENCY { get; set; }

    public Decimal? CONVERSION_RATE { get; set; }
  }
}
