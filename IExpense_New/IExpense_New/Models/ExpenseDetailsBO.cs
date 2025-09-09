// Decompiled with JetBrains decompiler
// Type: iExpense.Models.ExpenseDetailsBO
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using System.Collections.Generic;

namespace iExpense.Models
{
  public class ExpenseDetailsBO : CommonBO
  {
    public int ID { get; set; }

    public string User_ID { get; set; }

    public string Report_Number { get; set; }

    public string P_REPORT_NUMBER { get; set; }

    public string EXPENSE_NUMBER { get; set; }

    public string EXPENSE_DATES_RANGE1 { get; set; }

    public string EXPENSE_DATES_RANGE2 { get; set; }

    public string PURPOSE { get; set; }

    public string SUBMITTED_DATE { get; set; }

    public string TRF_NUMBER { get; set; }

    public string PROJECT_CODE { get; set; }

    public string PROJECT_DESCRIPTION { get; set; }

    public string DELIVERY_LOCATION_CODE { get; set; }

    public string DELIVERY_LOCATION { get; set; }

    public string REPORT_AMOUNT { get; set; }

    public string REIMBURSEMENT_AMOUNT { get; set; }

    public string REIMBURSABLE_AMOUNT { get; set; }

    public string ATTACHMENTS_FILE_NAME { get; set; }

    public string REPORT_AMOUNT_CURRENCY { get; set; }

    public string REIMBURSEMENT_AMOUNT_CURRENCY { get; set; }

    public string CustomMessageLine { get; set; }

    public int P_REPORT_HEADER_ID { get; set; }

    public string CURRENCY_CODE_NAME { get; set; }

    public string REPORT_TYPE { get; set; }

    public string EXPENSE_REPORT_ID { get; set; }

    public string ATTRIBUTE5 { get; set; }

    public string P_SUBMITTED_BY { get; set; }

    public List<AttachmentBO> ExpenseLineAttachmentBO { get; set; }

    public List<iExpense.Models.LINEBO> LINEBO { get; set; }

    public List<iExpense.Models.DISTBO> DISTBO { get; set; }

    public List<iExpense.Models.ExpenseLineBO> ExpenseLineBO { get; set; }

    public List<AttachmentBO> ExpenseAttachmentBO { get; set; }

    public List<iExpense.Models.CCPersonalBO> CCPersonalBO { get; set; }

    public string ATTRIBUTE2 { get; set; }

    public string TASK_CODE { get; set; }

    public string TASK_DESC { get; set; }

    public string WEEK_END_DATE { get; set; }

    public string P_TRF_LOV { get; set; }

    public string P_TRF_OTHERS { get; set; }

    public string P_TRF_CHK { get; set; }
  }
}
