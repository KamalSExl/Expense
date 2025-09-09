// Decompiled with JetBrains decompiler
// Type: iExpense.Models.ProjectLOVBO
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

namespace iExpense.Models
{
  public class ProjectLOVBO : CommonBO
  {
    public string User_ID { get; set; }

    public string P_REPORT_NUMBER { get; set; }

    public string PROJECT_CODE { get; set; }

    public string PROJECT_DESCRIPTION { get; set; }

    public string TASK_CODE { get; set; }

    public string TASK_NAME { get; set; }

    public string TASK_ID { get; set; }

    public string P_SEARCH { get; set; }

    public int P_NUM { get; set; }

    public int R_PAGE { get; set; }

    public int Total_Records { get; set; }
  }
}
