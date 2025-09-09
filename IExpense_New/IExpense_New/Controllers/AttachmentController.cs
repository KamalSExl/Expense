using System;
using System.Web.Http;
using iExpense.Models;
using iExpense.Logging;
using System.IO;


namespace iExpense.Controllers
{
    [RoutePrefix("api/Attachment")]
    public class AttachmentController : BaseApiController
    {
        ILogging _Logging;
        AttachmentController() : base() { _Logging = new Logger(); }

        [HttpPost]
        [Route("PutAttachmentDetail")]
        public APIResponse PutAttachmentDetail(AttachmentDetailModel attachmentDetailModel)
        {
            _Logging.WriteLog("Called API  (api/Attachment/PutAttachmentDetail) : with Data  ACTION_KEY : " + attachmentDetailModel.ACTION_KEY
                + "  P_ATTACHED_DOCUMENT_ID : " + attachmentDetailModel.P_ATTACHED_DOCUMENT_ID
                + "  P_DATATYPE_NAME : " + attachmentDetailModel.P_DATATYPE_NAME
                + "  P_DOCUMENT_ID : " + attachmentDetailModel.P_DOCUMENT_ID
                + "  P_FILE_ID : " + attachmentDetailModel.P_FILE_ID
                + "  P_FILE_NAME : " + attachmentDetailModel.P_FILE_NAME
                + "  P_REPORT_LINE_ID : " + attachmentDetailModel.P_REPORT_LINE_ID
                + "  P_REPORT_NUMBER : " + attachmentDetailModel.P_REPORT_NUMBER
                + "  RETVAL_ATTACH_BLOB : " + attachmentDetailModel.RETVAL_ATTACH_BLOB
                + "  USER_IDS : " + attachmentDetailModel.USER_IDS
                + "  P_FILE_CONTENT_TYPE : " + attachmentDetailModel.P_FILE_CONTENT_TYPE);
            try
            {
                APIResponse apiresponse = new APIResponse();
                if (ModelState.IsValid)
                {

                    ManageAttachmentDetail manageAttachmentDetail = new ManageAttachmentDetail();
                    OrcaleExecutionStatusDetailsModel orcaleExecutionStatusDetailsModel = new OrcaleExecutionStatusDetailsModel();
                    orcaleExecutionStatusDetailsModel = manageAttachmentDetail.PutAttachmentDetail(attachmentDetailModel);
                    apiresponse = new APIResponse(orcaleExecutionStatusDetailsModel);
                    return apiresponse;
                }
                else
                {
                    return apiresponse = new APIResponse(ModelStateError(ModelState));
                }
            }
            catch (IOException ex)
            {
                APIResponse apiresponse = new APIResponse(ex.Message);
                _Logging.WriteLog(ex.Message.ToString());
                return apiresponse;
            }
            catch (FormatException ex)
            {
                APIResponse apiresponse = new APIResponse(ex.Message);
                _Logging.WriteLog(ex.Message.ToString());
                return apiresponse;

            }
             catch (SystemException ex)
            {
                APIResponse apiresponse = new APIResponse(ex.Message);
                _Logging.WriteLog(ex.Message.ToString());
                return apiresponse;
            }
            
        }
      
        [HttpPost]
        [Route("DeleteAttachmentDetail")]
        public APIResponse DeleteAttachmentDetail(DeleteAttachmentDetailModel deleteAttachmentDetailModel)
        {
            _Logging.WriteLog("Called API   (api/Attachment/DeleteAttachmentDetail)  : with Data  ACTION_KEY : " + deleteAttachmentDetailModel.ACTION_KEY
                + "  P_ATTACHED_DOCUMENT_ID : " + deleteAttachmentDetailModel.P_ATTACHED_DOCUMENT_ID
                + "  P_DOCUMENT_ID : " + deleteAttachmentDetailModel.P_DOCUMENT_ID
                + "  P_FILE_ID : " + deleteAttachmentDetailModel.P_FILE_ID
                + "  P_REPORT_LINE_ID : " + deleteAttachmentDetailModel.P_REPORT_LINE_ID
                + "  P_REPORT_NUMBER : " + deleteAttachmentDetailModel.P_REPORT_NUMBER
                + "  USER_IDS : " + deleteAttachmentDetailModel.USER_IDS);

            try
            {
                APIResponse apiresponse = new APIResponse();
                if (ModelState.IsValid)
                {

                    ManageAttachmentDetail manageAttachmentDetail = new ManageAttachmentDetail();
                    OrcaleExecutionStatusDetailsModel orcaleExecutionStatusDetailsModel = new OrcaleExecutionStatusDetailsModel();
                    orcaleExecutionStatusDetailsModel = manageAttachmentDetail.DeleteAttachmentDetail(deleteAttachmentDetailModel);
                    apiresponse = new APIResponse(orcaleExecutionStatusDetailsModel);
                    return apiresponse;
                }
                else
                {
                    return apiresponse = new APIResponse(ModelStateError(ModelState));
                }

            }
            catch (IOException ex)
            {
                APIResponse apiresponse = new APIResponse(ex.Message);
                _Logging.WriteLog(ex.Message.ToString());
                return apiresponse;
            }
            catch (FormatException ex)
            {
                APIResponse apiresponse = new APIResponse(ex.Message);
                _Logging.WriteLog(ex.Message.ToString());
                return apiresponse;

            }
             catch (SystemException ex)
            {
                APIResponse apiresponse = new APIResponse(ex.Message);
                _Logging.WriteLog(ex.Message.ToString());
                return apiresponse;
            }   
        }
    }
}
