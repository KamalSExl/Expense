// Decompiled with JetBrains decompiler
// Type: iExpense.Models.ErrorLogger
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

namespace iExpense.Models
{
  public class ErrorLogger
  {
    public int ErrorReturnValue { get; set; }

    public string User_ID { get; set; }

    public string ErrorMessage { get; set; }

    public string ErrorSource { get; set; }

    public string ErrorStackTrace { get; set; }

    public string ErrorFileName { get; set; }

    public int ErrorLine { get; set; }
  }
}
