// Decompiled with JetBrains decompiler
// Type: iExpense.Models.IputAttachmentExpenseBO
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

namespace iExpense.Models
{
  public class IputAttachmentExpenseBO
  {
    public string User_ID { get; set; }

    public string P_REPORT_NUMBER { get; set; }

    public string P_REPORT_LINE_ID { get; set; }

    public int P_DOCUMENT_ID { get; set; }

    public int P_ATTACHED_DOCUMENT_ID { get; set; }

    public string P_FILE_NAME { get; set; }

    public string P_DATATYPE_NAME { get; set; }

    public string P_FILE_ID { get; set; }
  }
}
