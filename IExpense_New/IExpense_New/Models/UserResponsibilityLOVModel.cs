// Decompiled with JetBrains decompiler
// Type: iExpense.Models.UserResponsibilityLOVModel
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using System.Collections.Generic;
using System.Data;

namespace iExpense.Models
{
  public class UserResponsibilityLOVModel
  {
    public int T_CNT { get; set; }

    public List<UserResponsibilityOUTModel> listTRFLov { get; set; }

    public DataSet dataSet { get; set; }
  }
}
