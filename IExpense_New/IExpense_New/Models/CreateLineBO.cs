// Decompiled with JetBrains decompiler
// Type: iExpense.Models.CreateLineBO
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using System;

namespace iExpense.Models
{
  public class CreateLineBO : CommonBO
  {
    public string User_ID { get; set; }

    public string P_REPORT_NUMBER { get; set; }

    public string P_REPORT_LINE_ID { get; set; }

    public string P_LINE_SEQ { get; set; }

    public string P_REPORT_DISTRIBUTION_ID { get; set; }

    public string P_RECEIPT_DATE { get; set; }

    public Decimal P_RECEIPT_AMOUNT { get; set; }

    public string P_EXPENSE_REPORT_ID { get; set; }

    public string P_EXPENSE_TEMPLATE { get; set; }

    public string P_PARAMETER_ID { get; set; }

    public string P_EXPENSE_TYPE { get; set; }

    public string P_JUSTIFICATION { get; set; }

    public string P_TASK_ID { get; set; }

    public string P_FLEX_CONCATENATED { get; set; }

    public string P_TASK_DESC { get; set; }

    public string P_PROJECT_CODE { get; set; }

    public string P_PROJECT_DESC { get; set; }

    public string P_SUBMITTED_BY { get; set; }

    public string P_CURRENCY_CODE { get; set; }

    public int P_NUMBER_ATTENDEES { get; set; }

    public string P_ATTENDEES { get; set; }

    public string P_TRAVEL_TYPE { get; set; }

    public string P_TICKET_CLASS_CODE { get; set; }

    public Decimal P_RECEIPT_CONVERSION_RATE { get; set; }

    public string P_RECEIPT_CURRENCY_CODE { get; set; }

    public int P_LOCATION_ID { get; set; }

    public string P_LOCATION { get; set; }

    public string P_CATEGORY_CODE { get; set; }

    public int P_NUM_DAYS { get; set; }

    public string P_ITEMIZE_FLAG { get; set; }

    public int P_ITEMIZE_ID { get; set; }

    public int P_ITEMIZATION_PARENT_ID { get; set; }

    public string P_START_EXPENSE_DATE { get; set; }

    public string P_END_EXPENSE_DATE { get; set; }

    public string P_MERCHANT_NAME { get; set; }

    public int P_CREDIT_CARD_TRX_ID { get; set; }

    public string CC_TYPE { get; set; }

    public string V_RESP_ID { get; set; }
  }
}
