// Decompiled with JetBrains decompiler
// Type: iExpense.Controllers.SaveExpenseDetailsController
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using iExpense.APIServiceBAL;
using iExpense.Logging;
using iExpense.Models;
using System.Web.Http;

namespace iExpense.Controllers
{
  public class SaveExpenseDetailsController : ApiController
  {
    private SaveExpenseDetailsBAL _SaveExpenseDetailsBAL = (SaveExpenseDetailsBAL) null;
    private ILogging _Logging;

    public SaveExpenseDetailsController()
    {
      this._SaveExpenseDetailsBAL = new SaveExpenseDetailsBAL();
      this._Logging = (ILogging) new Logger();
    }

    [HttpPost]
    [Route("api/[controller]/[action]")]
    [ActionName("SaveSubmittedExpenseDetails")]
    public ExpenseDetailsBO SaveSubmittedExpenseDetails(SaveExpenseBO _SaveExpenseBO)
    {
      this._Logging.WriteLog("Called API  SaveSubmittedExpenseDetails : with Data  Created_By : " + _SaveExpenseBO.Created_By + "  Created_Date : " + _SaveExpenseBO.Created_Date + "  CustomMessage : " + _SaveExpenseBO.CustomMessage + "  P_REPORT_NUMBER : " + _SaveExpenseBO.P_REPORT_NUMBER + "  P_TASK_DESC : " + _SaveExpenseBO.P_TASK_DESC + "  P_TASK_ID : " + _SaveExpenseBO.P_TASK_ID + "  SaveLineBOColl : " + (object) _SaveExpenseBO.SaveLineBOColl + "  User_ID : " + _SaveExpenseBO.User_ID + "  P_ATTRIBUTE1 : " + _SaveExpenseBO.P_ATTRIBUTE1 + "  P_ATTRIBUTE10 : " + _SaveExpenseBO.P_ATTRIBUTE10 + "  P_DESCRIPTION : " + _SaveExpenseBO.P_DESCRIPTION + "  P_FLEX_CONCATENATED : " + _SaveExpenseBO.P_FLEX_CONCATENATED + "  P_LOCATION_DESC : " + _SaveExpenseBO.P_LOCATION_DESC + "  P_PROJECT_DESC : " + _SaveExpenseBO.P_PROJECT_DESC);
      return this._SaveExpenseDetailsBAL.SaveSubmittedExpenseDetails(_SaveExpenseBO);
    }
  }
}
