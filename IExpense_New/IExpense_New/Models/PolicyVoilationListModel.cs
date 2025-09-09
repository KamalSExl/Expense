// Decompiled with JetBrains decompiler
// Type: iExpense.Models.PolicyVoilationListModel
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using System;

namespace iExpense.Models
{
  public class PolicyVoilationListModel
  {
    public Decimal REPORT_HEADER_ID { get; set; }

    public Decimal DISTRIBUTION_LINE_NUMBER { get; set; }

    public Decimal VIOLATION_NUMBER { get; set; }

    public string VIOLATION_TYPE { get; set; }

    public Decimal ALLOWABLE_AMOUNT { get; set; }

    public Decimal EXCEEDED_AMOUNT { get; set; }

    public DateTime VIOLATION_DATE { get; set; }

    public string VIOLATION_MSG { get; set; }
  }
}
