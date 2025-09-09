// Decompiled with JetBrains decompiler
// Type: iExpense.Models.SaveLineBO
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

namespace iExpense.Models
{
  public class SaveLineBO : CommonBO
  {
    public string User_ID { get; set; }

    public string P_REPORT_NUMBER { get; set; }

    public string P_REPORT_LINE_ID { get; set; }

    public string P_TASK_ID { get; set; }

    public string P_TASK_CODE { get; set; }

    public string P_TASK_DESC { get; set; }

    public string P_PROJECT_CODE { get; set; }
  }
}
