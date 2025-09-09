// Decompiled with JetBrains decompiler
// Type: iExpense.Controllers.CreateUpdateExpenseDetailsController
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using iExpense.APIServiceBAL;
using iExpense.Logging;
using iExpense.Models;
using System.Collections.Generic;
using System.Web.Http;

namespace iExpense.Controllers
{
  public class CreateUpdateExpenseDetailsController : ApiController
  {
    private ILogging _Logging;
    private CreateUpdateExpenseBAL _InsertExpenseDetailsBAL = (CreateUpdateExpenseBAL) null;

    public CreateUpdateExpenseDetailsController()
    {
      this._InsertExpenseDetailsBAL = new CreateUpdateExpenseBAL();
      this._Logging = (ILogging) new Logger();
    }

    [Route("api/[controller]/[action]")]
    [ActionName("CreateUpdateExpense")]
    [HttpPost]
    public ExpenseDetailsBO CreateUpdateExpense(CreateUpdateExpenseBO _InsertUpdateExpenseBO)
    {
      this._Logging.WriteLog("Called API  (api/CreateUpdateExpenseDetails/CreateUpdateExpense) : with Data User_ID           : " + _InsertUpdateExpenseBO.User_ID + " P_PROJECT_CODE    : " + _InsertUpdateExpenseBO.P_PROJECT_CODE + " P_PROJECT_DESC   : " + _InsertUpdateExpenseBO.P_PROJECT_DESC + " P_REPORT_NUMBER   : " + _InsertUpdateExpenseBO.P_REPORT_NUMBER + " P_REPORT_HEADER_ID   : " + (object) _InsertUpdateExpenseBO.P_REPORT_HEADER_ID + " P_SUBMITTED_BY    : " + _InsertUpdateExpenseBO.P_SUBMITTED_BY + " P_TRF_NUMBER      : " + _InsertUpdateExpenseBO.P_TRF_NUMBER + " P_TASK_CODE       : " + _InsertUpdateExpenseBO.P_TASK_CODE + " P_TRF_CHK       : " + _InsertUpdateExpenseBO.P_TRF_CHK);
      return this._InsertExpenseDetailsBAL.InsertUpdateExpenseDetails(_InsertUpdateExpenseBO);
    }

    [ActionName("HeaderLOVs")]
    [Route("api/[controller]/[action]")]
    [HttpPost]
    public HeaderLOVsBO HeaderLOVs(IputExpenseBO _IputExpenseBO)
    {
      this._Logging.WriteLog("Called API  (api/CreateUpdateExpenseDetails/HeaderLOVs) : with Data User_ID            : " + _IputExpenseBO.User_ID + " P_REPORT_NUMBER    : " + _IputExpenseBO.P_REPORT_NUMBER + " P_EXPENSE_TEMPLATE : " + _IputExpenseBO.P_EXPENSE_TEMPLATE + " P_NUM              : " + (object) _IputExpenseBO.P_NUM + " R_PAGE             : " + (object) _IputExpenseBO.R_PAGE);
      return this._InsertExpenseDetailsBAL.HeaderLOVs(_IputExpenseBO);
    }

    [ActionName("ExpenseLineLOV")]
    [Route("api/[controller]/[action]")]
    [HttpPost]
    public ExpenseLineLOVBO ExpenseLineLOV(IputExpenseBO _IputExpenseBO)
    {
      this._Logging.WriteLog("Called API  (api/CreateUpdateExpenseDetails/ExpenseLineLOV) : with Data User_ID            : " + _IputExpenseBO.User_ID + " P_REPORT_NUMBER    : " + _IputExpenseBO.P_REPORT_NUMBER + " P_EXPENSE_TEMPLATE : " + _IputExpenseBO.P_EXPENSE_TEMPLATE + " P_NUM              : " + (object) _IputExpenseBO.P_NUM + " R_PAGE             : " + (object) _IputExpenseBO.R_PAGE);
      return this._InsertExpenseDetailsBAL.ExpenseLineLOV(_IputExpenseBO);
    }

    [ActionName("CreateUpdateLines")]
    [HttpPost]
    [Route("api/[controller]/[action]")]
    public CommonOutputBO CreateUpdateLines(List<CreateLineBO> _CreateLineBOColl) => this._InsertExpenseDetailsBAL.CreateUpdateLines(_CreateLineBOColl);
  }
}
