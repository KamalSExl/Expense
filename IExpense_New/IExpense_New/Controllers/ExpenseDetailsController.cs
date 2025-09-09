// Decompiled with JetBrains decompiler
// Type: iExpense.Controllers.ExpenseDetailsController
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
    public class ExpenseDetailsController : ApiController
    {
        private ExpenseDetailsBAL _ExpenseDetailsBAL = (ExpenseDetailsBAL)null;
        private ILogging _Logging;

        public ExpenseDetailsController()
        {
            this._ExpenseDetailsBAL = new ExpenseDetailsBAL();
            this._Logging = (ILogging)new Logger();
        }

        [Route("api/[controller]/[action]")]
        [HttpPost]
        [ActionName("SubmittedExpenseDetails")]
        public ExpenseDetailsBO SubmittedExpenseDetails(IputExpenseBO _IputExpenseBO)
        {
            this._Logging.WriteLog("Called API  (api/ExpenseDetails/SubmittedExpenseDetails) : with Data User_ID           : " + _IputExpenseBO.User_ID + " P_EXPENSE_TEMPLATE: " + _IputExpenseBO.P_EXPENSE_TEMPLATE + " P_REPORT_NUMBER   : " + _IputExpenseBO.P_REPORT_NUMBER + " REPORT_NUMBER     : " + _IputExpenseBO.REPORT_NUMBER + " P_NUM             : " + (object)_IputExpenseBO.P_NUM);
            return this._ExpenseDetailsBAL.SubmittedExpenseDetails(_IputExpenseBO);
        }

        [ActionName("InProgressExpenseDetails")]
        [HttpPost]
        [Route("api/[controller]/[action]")]
        public ExpenseDetailsBO InProgressExpenseDetails(IputExpenseBO _IputExpenseBO)
        {
            this._Logging.WriteLog("Called API  (api/ExpenseDetails/InProgressExpenseDetails) : with Data User_ID           : " + _IputExpenseBO.User_ID + " P_EXPENSE_TEMPLATE: " + _IputExpenseBO.P_EXPENSE_TEMPLATE + " P_REPORT_NUMBER   : " + _IputExpenseBO.P_REPORT_NUMBER + " REPORT_NUMBER     : " + _IputExpenseBO.REPORT_NUMBER + " P_NUM             : " + (object)_IputExpenseBO.P_NUM);
            return this._ExpenseDetailsBAL.InProgressExpenseDetails(_IputExpenseBO);
        }

        [ActionName("GetiExpenseAttachments")]
        [Route("api/[controller]/[action]")]
        [HttpPost]
        public ExpenseAttachmentDetailsBO GetiExpenseAttachments(
          IputAttachmentExpenseBO _IputAttachmentExpenseBO)
        {
            _Logging.WriteLog("Called API  (api/ExpenseDetails/GetiExpenseAttachments) : with Data User_ID           : " + _IputAttachmentExpenseBO.User_ID + " P_ATTACHED_DOCUMENT_ID: " + (object)_IputAttachmentExpenseBO.P_ATTACHED_DOCUMENT_ID + " P_REPORT_NUMBER   : " + _IputAttachmentExpenseBO.P_REPORT_NUMBER + " P_DOCUMENT_ID     : " + (object)_IputAttachmentExpenseBO.P_DOCUMENT_ID + " P_FILE_ID         : " + _IputAttachmentExpenseBO.P_FILE_ID + " P_REPORT_LINE_ID  : " + _IputAttachmentExpenseBO.P_REPORT_LINE_ID + " P_FILE_NAME       : " + _IputAttachmentExpenseBO.P_FILE_NAME);
            _Logging.ManageDateLog("Start GetIExpenseAttachment API");
            var model = _ExpenseDetailsBAL.GetiExpenseAttachments(_IputAttachmentExpenseBO);
            _Logging.ManageDateLog("End GetIExpenseAttachment API");
            
            return model;
        }

        [HttpPost]
        [Route("api/[controller]/[action]")]
        [ActionName("ProjectLOV")]
        public List<ProjectLOVBO> ProjectLOV(LOVBO _LOVBO)
        {
            this._Logging.WriteLog("Called API  (api/ExpenseDetails/ProjectLOV) : with Data User_ID           : " + _LOVBO.User_ID + " P_PROJECT_NUMBER: " + _LOVBO.P_PROJECT_NUMBER + " P_REPORT_NUMBER   : " + _LOVBO.P_REPORT_NUMBER + " P_SEARCH          : " + _LOVBO.P_SEARCH + " P_NUM             : " + (object)_LOVBO.P_NUM);
            return this._ExpenseDetailsBAL.ProjectLOV(_LOVBO);
        }

        [ActionName("TaskLOV")]
        [Route("api/[controller]/[action]")]
        [HttpPost]
        public List<iExpense.Models.TaskLOV> TaskLOV(LOVBO _LOVBO)
        {
            this._Logging.WriteLog("Called API  (api/ExpenseDetails/TaskLOV) : with Data User_ID           : " + _LOVBO.User_ID + " P_PROJECT_NUMBER  : " + _LOVBO.P_PROJECT_NUMBER + " P_REPORT_NUMBER   : " + _LOVBO.P_REPORT_NUMBER + " P_SEARCH          : " + _LOVBO.P_SEARCH + " P_NUM             : " + (object)_LOVBO.P_NUM + " R_PAGE            : " + (object)_LOVBO.R_PAGE);
            return this._ExpenseDetailsBAL.TaskLOV(_LOVBO);
        }

        [HttpPost]
        [ActionName("LocationLOV")]
        [Route("api/[controller]/[action]")]
        public List<iExpense.Models.LocationLOV> LocationLOV(LOVBO _LOVBO)
        {
            this._Logging.WriteLog("Called API  (api/ExpenseDetails/LocationLOV) : with Data User_ID           : " + _LOVBO.User_ID + " P_PROJECT_NUMBER  : " + _LOVBO.P_PROJECT_NUMBER + " P_REPORT_NUMBER   : " + _LOVBO.P_REPORT_NUMBER + " P_SEARCH          : " + _LOVBO.P_SEARCH + " P_NUM             : " + (object)_LOVBO.P_NUM + " R_PAGE            : " + (object)_LOVBO.R_PAGE);
            return this._ExpenseDetailsBAL.LocationLOV(_LOVBO);
        }
    }
}
