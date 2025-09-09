// Decompiled with JetBrains decompiler
// Type: iExpense.Models.HeaderLOVsBO
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using System.Collections.Generic;

namespace iExpense.Models
{
  public class HeaderLOVsBO : CommonBO
  {
    public string User_ID { get; set; }

    public string P_REPORT_NUMBER { get; set; }

    public string P_DESCRIPTION { get; set; }

    public string P_EXPENSE_TEMPLATE { get; set; }

    public string P_LOCATION_CODE { get; set; }

    public string P_LOCATION_DESC { get; set; }

    public string P_PROJECT_CODE { get; set; }

    public string P_PROJECT_DESC { get; set; }

    public string P_SUBMITTED_BY { get; set; }

    public string P_TRF_NUMBER { get; set; }

    public string P_CURRENCY_CODE { get; set; }

    public string DOMESTICTRAVEL { get; set; }

    public string INTERNATIONALTRAVEL { get; set; }

    public string OTHERS { get; set; }

    public List<CURRENCY> CURRENCYColl { get; set; }

    public List<REPORT> REPORTColl { get; set; }

    public string P_TASK_ID { get; set; }

    public string P_TASK_CODE { get; set; }

    public string P_TASK_NAME { get; set; }

    public string P_TRF_LOV { get; set; }

    public string P_TRF_OTHERS { get; set; }

    public List<CURRENCY> CURRENCYColl_INTL { get; set; }
  }
}
