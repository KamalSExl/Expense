// Decompiled with JetBrains decompiler
// Type: iExpense.Models.PolicyVoilationCheckDetailModel
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using System;

namespace iExpense.Models
{
  public class PolicyVoilationCheckDetailModel
  {
    public Decimal POLICY_CHECK_CNT { get; set; }

    public string POLICY_CHECK_FLAG { get; set; }

    public string P_STATUS { get; set; }

    public string P_ERROR_MSG { get; set; }
  }
}
