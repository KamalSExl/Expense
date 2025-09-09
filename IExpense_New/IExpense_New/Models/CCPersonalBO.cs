// Decompiled with JetBrains decompiler
// Type: iExpense.Models.CCPersonalBO
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

namespace iExpense.Models
{
  public class CCPersonalBO
  {
    public string TRX_ID { get; set; }

    public string CARD_PROGRAM_ID { get; set; }

    public string TRANSACTION_AMOUNT { get; set; }

    public string BILLED_AMOUNT { get; set; }

    public string BILLED_CURRENCY_CODE { get; set; }

    public string POSTED_AMOUNT { get; set; }

    public string POSTED_CURRENCY_CODE { get; set; }

    public string MERCHANT_NAME1 { get; set; }

    public string FOLIO_TYPE { get; set; }

    public string CATEGORY { get; set; }

    public string REPORT_HEADER_ID { get; set; }

    public string CURRENCY_CONVERSION_RATE { get; set; }

    public string TRANSACTION_DATE { get; set; }
  }
}
