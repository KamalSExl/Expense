// Decompiled with JetBrains decompiler
// Type: iExpense.Models.PerDiemOutDetailModel
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using System;

namespace iExpense.Models
{
  public class PerDiemOutDetailModel
  {
    public Decimal PARAMETER_ID { get; set; }

    public string WEB_PROMPT { get; set; }

    public string ITEM_DESCRIPTION { get; set; }

    public string LINE_TYPE_LOOKUP_CODE { get; set; }

    public string PA_EXPENDITURE_TYPE { get; set; }

    public string P_EXPENSE_TEMPLATE { get; set; }

    public Decimal COMPANY_POLICY_ID { get; set; }

    public string CATEGORY_CODE { get; set; }
  }
}
