// Decompiled with JetBrains decompiler
// Type: iExpense.Models.NotificationDetailModel
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using System;
using System.ComponentModel.DataAnnotations;

namespace iExpense.Models
{
  public class NotificationDetailModel
  {
    public Decimal REPORT_HEADER_ID { get; set; }

    public Decimal NOTIFICATION_ID { get; set; }

    public string P_REPORT_NUMBER { get; set; }

    public string PROJECT_CODE { get; set; }

    public string COST_CODE { get; set; }

    public string DESCRIPTION { get; set; }

    public string TOTAL { get; set; }

    public string SUBJECT { get; set; }

    public string STATUS { get; set; }

    public string FROM_USER { get; set; }

    public string TO_USER { get; set; }

    [Required]
    public int I_NOTIFICATION_ID { get; set; }

    [Required]
    public string USER_IDS { get; set; }

    public string WORKFLOW_APPROVED_FLAG { get; set; }

    public string POLICY_CHECK_FLAG { get; set; }

    public string DEFAULT_CURRENCY_CODE { get; set; }

    public string PROJECT_DESC { get; set; }

    public string TASK_CODE { get; set; }

    public string TASK_DESC { get; set; }

    public string USER_NAME { get; set; }
  }
}
