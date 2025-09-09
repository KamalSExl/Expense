// Decompiled with JetBrains decompiler
// Type: iExpense.Models.ManageAttachmentDetail
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using System;
using System.Data;
using System.Data.OracleClient;

namespace iExpense.Models
{
  public class ManageAttachmentDetail : BaseBR<AttachmentDetailModel>
  {
    internal OrcaleExecutionStatusDetailsModel PutAttachmentDetail(
      AttachmentDetailModel attachmentDetailModel)
    {
      OrcaleExecutionStatusDetailsModel statusDetailsModel = new OrcaleExecutionStatusDetailsModel();
      return this.PutAttachmentDetailData(attachmentDetailModel);
    }

    private OrcaleExecutionStatusDetailsModel PutAttachmentDetailData(
      AttachmentDetailModel attachmentDetailModel)
    {
      byte[] numArray = Convert.FromBase64String(attachmentDetailModel.RETVAL_ATTACH_BLOB);
      OracleParameter[] oracleParameterArray = new OracleParameter[13]
      {
        new OracleParameter("USER_IDS", (object) attachmentDetailModel.USER_IDS),
        new OracleParameter("P_REPORT_NUMBER", (object) attachmentDetailModel.P_REPORT_NUMBER),
        new OracleParameter("P_REPORT_LINE_ID", (object) attachmentDetailModel.P_REPORT_LINE_ID),
        new OracleParameter("P_DOCUMENT_ID", (object) attachmentDetailModel.P_DOCUMENT_ID),
        new OracleParameter("P_ATTACHED_DOCUMENT_ID", (object) attachmentDetailModel.P_ATTACHED_DOCUMENT_ID),
        new OracleParameter("P_FILE_NAME", (object) attachmentDetailModel.P_FILE_NAME),
        new OracleParameter("P_DATATYPE_NAME", (object) attachmentDetailModel.P_DATATYPE_NAME),
        new OracleParameter("P_FILE_ID", (object) attachmentDetailModel.P_FILE_ID),
        new OracleParameter("RETVAL_ATTACH_BLOB", (object) numArray),
        null,
        null,
        null,
        null
      };
      oracleParameterArray[8].OracleType = OracleType.Blob;
      oracleParameterArray[9] = new OracleParameter("P_STATUS", OracleType.NVarChar, 500, this.P_STATUS);
      oracleParameterArray[9].Direction = ParameterDirection.Output;
      oracleParameterArray[10] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, this.P_ERROR_MSG);
      oracleParameterArray[10].Direction = ParameterDirection.Output;
      oracleParameterArray[11] = new OracleParameter("ACTION_KEY", (object) attachmentDetailModel.ACTION_KEY);
      oracleParameterArray[12] = new OracleParameter("P_FILE_CONTENT_TYPE", (object) attachmentDetailModel.P_FILE_CONTENT_TYPE);
      return BaseBR<AttachmentDetailModel>.ExecuteNonQuery(this.PackageName + ".EXL_IEXPENSE_MOB_ATTACH_H_PRC", oracleParameterArray);
    }

    internal OrcaleExecutionStatusDetailsModel DeleteAttachmentDetail(
      DeleteAttachmentDetailModel deleteAttachmentDetailModel)
    {
      OrcaleExecutionStatusDetailsModel statusDetailsModel = new OrcaleExecutionStatusDetailsModel();
      return this.DeleteAttachmentDetailData(deleteAttachmentDetailModel);
    }

    private OrcaleExecutionStatusDetailsModel DeleteAttachmentDetailData(
      DeleteAttachmentDetailModel deleteAttachmentDetailModel)
    {
      OracleParameter[] oracleParameterArray = new OracleParameter[9]
      {
        new OracleParameter("USER_IDS", (object) deleteAttachmentDetailModel.USER_IDS),
        new OracleParameter("P_REPORT_NUMBER", (object) deleteAttachmentDetailModel.P_REPORT_NUMBER),
        new OracleParameter("P_REPORT_LINE_ID", (object) deleteAttachmentDetailModel.P_REPORT_LINE_ID),
        new OracleParameter("P_DOCUMENT_ID", (object) deleteAttachmentDetailModel.P_DOCUMENT_ID),
        new OracleParameter("P_ATTACHED_DOCUMENT_ID", (object) deleteAttachmentDetailModel.P_ATTACHED_DOCUMENT_ID),
        new OracleParameter("P_FILE_ID", (object) deleteAttachmentDetailModel.P_FILE_ID),
        new OracleParameter("ACTION_KEY", (object) deleteAttachmentDetailModel.ACTION_KEY),
        new OracleParameter("P_STATUS", OracleType.NVarChar, 500, this.P_STATUS),
        null
      };
      oracleParameterArray[7].Direction = ParameterDirection.Output;
      oracleParameterArray[8] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, this.P_ERROR_MSG);
      oracleParameterArray[8].Direction = ParameterDirection.Output;
      return BaseBR<AttachmentDetailModel>.ExecuteNonQuery(this.PackageName + ".EXL_IEXPENSE_MOB_ATTACH_DELETE", oracleParameterArray);
    }
  }
}
