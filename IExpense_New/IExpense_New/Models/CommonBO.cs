// Decompiled with JetBrains decompiler
// Type: iExpense.Models.CommonBO
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

namespace iExpense.Models
{
  public class CommonBO
  {
    public string Created_Date { get; set; }

    public string Created_By { get; set; }

    public string Modified_Date { get; set; }

    public string Modified_By { get; set; }

    public int ReturnValue { get; set; }

    public string CustomMessage { get; set; }

    public string Error { get; set; }

    public string ExceptionMessage { get; set; }

    public string StackTrace { get; set; }

    public bool Is_PinSet { get; set; }

    public int T_CNT { get; set; }
  }
}
