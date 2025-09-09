// Decompiled with JetBrains decompiler
// Type: iExpense.Models.AttachmentDetailModel
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using System.ComponentModel.DataAnnotations;

namespace iExpense.Models
{
  public class AttachmentDetailModel
  {
    [Required]
    public string USER_IDS { get; set; }

    [Required]
    public string P_REPORT_NUMBER { get; set; }

    public int P_REPORT_LINE_ID { get; set; }

    public int P_DOCUMENT_ID { get; set; }

    public int P_ATTACHED_DOCUMENT_ID { get; set; }

    [Required]
    public string P_FILE_NAME { get; set; }

    [Required]
    public string P_DATATYPE_NAME { get; set; }

    public int P_FILE_ID { get; set; }

    public string P_STATUS { get; set; }

    public string P_ERROR_MSG { get; set; }

    [Required]
    public string RETVAL_ATTACH_BLOB { get; set; }

    public string ACTION_KEY { get; set; }

    [Required]
    public string P_FILE_CONTENT_TYPE { get; set; }
  }
}
