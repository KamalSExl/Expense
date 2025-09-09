// Decompiled with JetBrains decompiler
// Type: iExpense.Models.AttachmentBO
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

namespace iExpense.Models
{
  public class AttachmentBO
  {
    public string DOCUMENT_ID { get; set; }

    public string ATTACHED_DOCUMENT_ID { get; set; }

    public string FILE_NAME { get; set; }

    public string DATATYPE_NAME { get; set; }

    public string FILE_ID { get; set; }

    public string REPORT_LINE_ID { get; set; }

    public string LAST_UPDATE_DATE { get; set; }
  }
}
