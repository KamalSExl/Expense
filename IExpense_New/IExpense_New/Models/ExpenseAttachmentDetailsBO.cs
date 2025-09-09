// Decompiled with JetBrains decompiler
// Type: iExpense.Models.ExpenseAttachmentDetailsBO
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using System.Collections.Generic;

namespace iExpense.Models
{
  public class ExpenseAttachmentDetailsBO : CommonBO
  {
    public string User_ID { get; set; }

    public List<HeaderAttachmentBO> HeaderAttachmentColl { get; set; }
  }
}
