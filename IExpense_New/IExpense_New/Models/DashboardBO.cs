// Decompiled with JetBrains decompiler
// Type: iExpense.Models.DashboardBO
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

namespace iExpense.Models
{
  public class DashboardBO : CommonBO
  {
    public string NOTIFICATION_ID { get; set; }

    public string User_ID { get; set; }

    public string Report_Number { get; set; }

    public string Submit_Date { get; set; }

    public string Status { get; set; }

    public string Amount { get; set; }

    public string Purpose { get; set; }

    public string Last_update_Date { get; set; }

    public string FROM_USER { get; set; }

    public string SUBJECT { get; set; }

    public string DUE_DATE { get; set; }

    public string SEND_DATE { get; set; }

    public int Total_Records { get; set; }

    public int ID { get; set; }

    public string WEEK_END_DATE { get; set; }

    public string ITEMIZE_FLAG { get; set; }

    public string CURRENT_APPROVER { get; set; }

    public string MESSAGE_TYPE { get; set; }
  }
}
