// Decompiled with JetBrains decompiler
// Type: iExpense.Models.CreditCardDetailModel
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using System;
using System.ComponentModel.DataAnnotations;

namespace iExpense.Models
{
  public class CreditCardDetailModel
  {
    [Required]
    public string USER_IDS { get; set; }

    public int P_REPORT_HEADER_ID { get; set; }

    public string P_REPORT_NUMBER { get; set; }

    public string LOCATION { get; set; }

    public Decimal TRX_ID { get; set; }

    public Decimal CARD_PROGRAM_ID { get; set; }

    public string TRANSACTION_DATE { get; set; }

    public Decimal TRANSACTION_AMOUNT { get; set; }

    public Decimal BILLED_AMOUNT { get; set; }

    public string POSTED_CURRENCY_CODE { get; set; }

    public string BILLED_CURRENCY_CODE { get; set; }

    public string MERCHANT_NAME1 { get; set; }

    public string MERCHANT_COUNTRY { get; set; }

    public string CATEGORY { get; set; }

    public string COMPANY_PREPAID_INVOICE_ID { get; set; }

    public Decimal EXPENSED_AMOUNT { get; set; }

    public Decimal CARD_ID { get; set; }

    public string BILLED_DATE { get; set; }

    public string POSTED_DATE { get; set; }

    public string SELECTED { get; set; }

    public string TRXN_DETAIL_FLAG { get; set; }

    public Decimal Age { get; set; }

    public int P_NUM { get; set; }

    public int R_PAGE { get; set; }
  }
}
