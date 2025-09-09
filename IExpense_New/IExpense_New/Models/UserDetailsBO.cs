// Decompiled with JetBrains decompiler
// Type: iExpense.Models.UserDetailsBO
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

namespace iExpense.Models
{
  public class UserDetailsBO
  {
    public string User_ID { get; set; }

    public string Password { get; set; }

    public string Device_ID { get; set; }

    public string API_KEY { get; set; }

    public int P_NUM { get; set; }

    public int R_PAGE { get; set; }

    public int V_RESP_ID { get; set; }

    public string P_APP_VERSION { get; set; }
  }
}
