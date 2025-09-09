// Decompiled with JetBrains decompiler
// Type: iExpense.APIServiceBAL.DashboardBAL
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using iExpense.APIServiceDAL;
using iExpense.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web.Hosting;

namespace iExpense.APIServiceBAL
{
  public class DashboardBAL
  {
    private DashboardBO _DashboardBO;
    private DashboardDAL _DashboardDAL;

    public List<DashboardBO> SubmittedExpense(UserDetailsBO _UserDetailsBO)
    {
      this._DashboardBO = new DashboardBO();
      List<DashboardBO> dashboardBoList = new List<DashboardBO>();
      int i_Total_Records = 0;
      try
      {
        using (HostingEnvironment.Impersonate())
        {
          if (!string.IsNullOrEmpty(_UserDetailsBO.User_ID))
          {
            if (!ConstantsBO._regexLoginID.IsMatch(_UserDetailsBO.User_ID))
            {
              this._DashboardBO.CustomMessage = ConstantsBO.UserIDIncorrectFormate;
              this._DashboardBO.ReturnValue = -1000;
              dashboardBoList.Add(this._DashboardBO);
              return dashboardBoList;
            }
            DataTable dataTable1 = new DataTable();
            this._DashboardDAL = new DashboardDAL();
            DataTable dataTable2 = this._DashboardDAL.SubmittedExpense(_UserDetailsBO, out i_Total_Records);
            if (dataTable2 != null)
            {
              if (dataTable2.Rows.Count > 0)
              {
                foreach (DataRow row in (InternalDataCollectionBase) dataTable2.Rows)
                {
                  this._DashboardBO = new DashboardBO();
                  this._DashboardBO.Report_Number = CommonBAL.GetColumValue(row["REPORT_NUMBER"]);
                  this._DashboardBO.User_ID = _UserDetailsBO.User_ID;
                  this._DashboardBO.Amount = CommonBAL.GetColumValue(row["REPORT_TOTAL_CURRENCY"]);
                  this._DashboardBO.Status = CommonBAL.GetColumValue(row["STATUS_CODE"]);
                  this._DashboardBO.Submit_Date = CommonBAL.GetColumValue(row["REPORT_SUBMITTED_DATE"]);
                  this._DashboardBO.Purpose = CommonBAL.GetColumValue(row["PURPOSE"]);
                  this._DashboardBO.ITEMIZE_FLAG = CommonBAL.GetColumValue(row["ITEMIZE_FLAG"]);
                  this._DashboardBO.CURRENT_APPROVER = CommonBAL.GetColumValue(row["CURRENT_APPROVER"]);
                  this._DashboardBO.Total_Records = i_Total_Records;
                  this._DashboardBO.ReturnValue = 2000;
                  dashboardBoList.Add(this._DashboardBO);
                }
                if (dashboardBoList.Count <= 0)
                {
                  this._DashboardBO.ReturnValue = -1011;
                  this._DashboardBO.Error = ConstantsBO.NoItemsFound;
                  this._DashboardBO.CustomMessage = ConstantsBO.NoItemsFound;
                  this._DashboardBO.User_ID = _UserDetailsBO.User_ID;
                  this._DashboardBO.ExceptionMessage = ConstantsBO.NoItemsFound;
                  this._DashboardBO.StackTrace = ConstantsBO.NoItemsFound;
                  dashboardBoList = new List<DashboardBO>();
                  dashboardBoList.Add(this._DashboardBO);
                }
              }
              else
              {
                this._DashboardBO.ReturnValue = -1011;
                this._DashboardBO.Error = ConstantsBO.NoItemsFound;
                this._DashboardBO.CustomMessage = ConstantsBO.NoItemsFound;
                this._DashboardBO.User_ID = _UserDetailsBO.User_ID;
                this._DashboardBO.ExceptionMessage = ConstantsBO.NoItemsFound;
                this._DashboardBO.StackTrace = ConstantsBO.NoItemsFound;
                dashboardBoList = new List<DashboardBO>();
                dashboardBoList.Add(this._DashboardBO);
              }
            }
          }
        }
      }
      catch (IOException ex)
      {
        this._DashboardBO.ReturnValue = -1000;
        this._DashboardBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._DashboardBO.Error = ex.Message;
        this._DashboardBO.ExceptionMessage = ex.Source;
        this._DashboardBO.StackTrace = ex.StackTrace;
        dashboardBoList = new List<DashboardBO>();
        dashboardBoList.Add(this._DashboardBO);
      }
      catch (FormatException ex)
      {
        this._DashboardBO.ReturnValue = -1000;
        this._DashboardBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._DashboardBO.Error = ex.Message;
        this._DashboardBO.ExceptionMessage = ex.Source;
        this._DashboardBO.StackTrace = ex.StackTrace;
        dashboardBoList = new List<DashboardBO>();
        dashboardBoList.Add(this._DashboardBO);
      }
      catch (TimeoutException ex)
      {
        this._DashboardBO.ReturnValue = -1000;
        this._DashboardBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._DashboardBO.Error = ex.Message;
        this._DashboardBO.ExceptionMessage = ex.Source;
        this._DashboardBO.StackTrace = ex.StackTrace;
        dashboardBoList = new List<DashboardBO>();
        dashboardBoList.Add(this._DashboardBO);
      }
      catch (SystemException ex)
      {
        this._DashboardBO.ReturnValue = -1000;
        this._DashboardBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._DashboardBO.Error = ex.Message;
        this._DashboardBO.ExceptionMessage = ex.Source;
        this._DashboardBO.StackTrace = ex.StackTrace;
        dashboardBoList = new List<DashboardBO>();
        dashboardBoList.Add(this._DashboardBO);
      }
      return dashboardBoList;
    }

    public List<DashboardBO> InProgressExpense(UserDetailsBO _UserDetailsBO)
    {
      this._DashboardBO = new DashboardBO();
      List<DashboardBO> dashboardBoList = new List<DashboardBO>();
      int i_Total_Records = 0;
      try
      {
        using (HostingEnvironment.Impersonate())
        {
          if (!string.IsNullOrEmpty(_UserDetailsBO.User_ID))
          {
            if (!ConstantsBO._regexLoginID.IsMatch(_UserDetailsBO.User_ID))
            {
              this._DashboardBO.CustomMessage = ConstantsBO.UserIDIncorrectFormate;
              this._DashboardBO.ReturnValue = -1000;
              dashboardBoList.Add(this._DashboardBO);
              return dashboardBoList;
            }
            DataTable dataTable1 = new DataTable();
            this._DashboardDAL = new DashboardDAL();
            DataTable dataTable2 = this._DashboardDAL.InProgressExpense(_UserDetailsBO, out i_Total_Records);
            if (dataTable2 != null)
            {
              if (dataTable2.Rows.Count > 0)
              {
                foreach (DataRow row in (InternalDataCollectionBase) dataTable2.Rows)
                {
                  this._DashboardBO = new DashboardBO();
                  this._DashboardBO.Report_Number = CommonBAL.GetColumValue(row["REPORT_NUMBER"]);
                  this._DashboardBO.User_ID = _UserDetailsBO.User_ID;
                  this._DashboardBO.Amount = CommonBAL.GetColumValue(row["REPORT_TOTAL_CURRENCY"]);
                  this._DashboardBO.Status = CommonBAL.GetColumValue(row["STATUS"]);
                  this._DashboardBO.Last_update_Date = CommonBAL.GetColumValue(row["WEEK_END_DATE"]);
                  this._DashboardBO.Purpose = CommonBAL.GetColumValue(row["PURPOSE"]);
                  this._DashboardBO.WEEK_END_DATE = CommonBAL.GetColumValue(row["WEEK_END_DATE"]);
                  this._DashboardBO.ITEMIZE_FLAG = CommonBAL.GetColumValue(row["ITEMIZE_FLAG"]);
                  this._DashboardBO.Total_Records = i_Total_Records;
                  this._DashboardBO.ReturnValue = 2000;
                  dashboardBoList.Add(this._DashboardBO);
                }
                if (dashboardBoList.Count <= 0)
                {
                  this._DashboardBO.ReturnValue = -1011;
                  this._DashboardBO.Error = ConstantsBO.NoItemsFound;
                  this._DashboardBO.CustomMessage = ConstantsBO.NoItemsFound;
                  this._DashboardBO.User_ID = _UserDetailsBO.User_ID;
                  this._DashboardBO.ExceptionMessage = ConstantsBO.NoItemsFound;
                  this._DashboardBO.StackTrace = ConstantsBO.NoItemsFound;
                  dashboardBoList = new List<DashboardBO>();
                  dashboardBoList.Add(this._DashboardBO);
                }
              }
              else
              {
                this._DashboardBO.ReturnValue = -1011;
                this._DashboardBO.Error = ConstantsBO.NoItemsFound;
                this._DashboardBO.CustomMessage = ConstantsBO.NoItemsFound;
                this._DashboardBO.User_ID = _UserDetailsBO.User_ID;
                this._DashboardBO.ExceptionMessage = ConstantsBO.NoItemsFound;
                this._DashboardBO.StackTrace = ConstantsBO.NoItemsFound;
                dashboardBoList = new List<DashboardBO>();
                dashboardBoList.Add(this._DashboardBO);
              }
            }
          }
        }
      }
      catch (IOException ex)
      {
        this._DashboardBO.ReturnValue = -1000;
        this._DashboardBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._DashboardBO.Error = ex.Message;
        this._DashboardBO.ExceptionMessage = ex.Source;
        this._DashboardBO.StackTrace = ex.StackTrace;
        dashboardBoList = new List<DashboardBO>();
        dashboardBoList.Add(this._DashboardBO);
      }
      catch (FormatException ex)
      {
        this._DashboardBO.ReturnValue = -1000;
        this._DashboardBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._DashboardBO.Error = ex.Message;
        this._DashboardBO.ExceptionMessage = ex.Source;
        this._DashboardBO.StackTrace = ex.StackTrace;
        dashboardBoList = new List<DashboardBO>();
        dashboardBoList.Add(this._DashboardBO);
      }
      catch (TimeoutException ex)
      {
        this._DashboardBO.ReturnValue = -1000;
        this._DashboardBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._DashboardBO.Error = ex.Message;
        this._DashboardBO.ExceptionMessage = ex.Source;
        this._DashboardBO.StackTrace = ex.StackTrace;
        dashboardBoList = new List<DashboardBO>();
        dashboardBoList.Add(this._DashboardBO);
      }
      catch (SystemException ex)
      {
        this._DashboardBO.ReturnValue = -1000;
        this._DashboardBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._DashboardBO.Error = ex.Message;
        this._DashboardBO.ExceptionMessage = ex.Source;
        this._DashboardBO.StackTrace = ex.StackTrace;
        dashboardBoList = new List<DashboardBO>();
        dashboardBoList.Add(this._DashboardBO);
      }
      return dashboardBoList;
    }

    public List<DashboardBO> NotificationExpense(UserDetailsBO _UserDetailsBO)
    {
      this._DashboardBO = new DashboardBO();
      List<DashboardBO> dashboardBoList = new List<DashboardBO>();
      int i_Total_Records = 0;
      try
      {
        using (HostingEnvironment.Impersonate())
        {
          if (!string.IsNullOrEmpty(_UserDetailsBO.User_ID))
          {
            if (!ConstantsBO._regexLoginID.IsMatch(_UserDetailsBO.User_ID))
            {
              this._DashboardBO.CustomMessage = ConstantsBO.UserIDIncorrectFormate;
              this._DashboardBO.ReturnValue = -1000;
              dashboardBoList.Add(this._DashboardBO);
              return dashboardBoList;
            }
            DataTable dataTable1 = new DataTable();
            this._DashboardDAL = new DashboardDAL();
            DataTable dataTable2 = this._DashboardDAL.NotificationExpense(_UserDetailsBO, out i_Total_Records);
            if (dataTable2 != null)
            {
              if (dataTable2.Rows.Count > 0)
              {
                foreach (DataRow row in (InternalDataCollectionBase) dataTable2.Rows)
                {
                  this._DashboardBO = new DashboardBO();
                  this._DashboardBO.User_ID = _UserDetailsBO.User_ID;
                  this._DashboardBO.FROM_USER = CommonBAL.GetColumValue(row["FROM_USER"]);
                  this._DashboardBO.SUBJECT = CommonBAL.GetColumValue(row["SUBJECT"]);
                  this._DashboardBO.DUE_DATE = CommonBAL.GetColumValue(row["DUE_DATE"]);
                  this._DashboardBO.SEND_DATE = CommonBAL.GetColumValue(row["BEGIN_DATE"]);
                  this._DashboardBO.NOTIFICATION_ID = CommonBAL.GetColumValue(row["NOTIFICATION_ID"]);
                  this._DashboardBO.MESSAGE_TYPE = CommonBAL.GetColumValue(row["MESSAGE_TYPE"]);
                  this._DashboardBO.Report_Number = CommonBAL.GetColumValue(row["REPORT_NUMBER"]);
                  this._DashboardBO.Total_Records = i_Total_Records;
                  this._DashboardBO.ReturnValue = 2000;
                  dashboardBoList.Add(this._DashboardBO);
                }
                if (dashboardBoList.Count <= 0)
                {
                  this._DashboardBO.ReturnValue = -1011;
                  this._DashboardBO.Error = ConstantsBO.NoItemsFound;
                  this._DashboardBO.CustomMessage = ConstantsBO.NoItemsFound;
                  this._DashboardBO.User_ID = _UserDetailsBO.User_ID;
                  this._DashboardBO.ExceptionMessage = ConstantsBO.NoItemsFound;
                  this._DashboardBO.StackTrace = ConstantsBO.NoItemsFound;
                  dashboardBoList = new List<DashboardBO>();
                  dashboardBoList.Add(this._DashboardBO);
                }
              }
              else
              {
                this._DashboardBO.ReturnValue = -1011;
                this._DashboardBO.Error = ConstantsBO.NoItemsFound;
                this._DashboardBO.CustomMessage = ConstantsBO.NoItemsFound;
                this._DashboardBO.User_ID = _UserDetailsBO.User_ID;
                this._DashboardBO.ExceptionMessage = ConstantsBO.NoItemsFound;
                this._DashboardBO.StackTrace = ConstantsBO.NoItemsFound;
                dashboardBoList = new List<DashboardBO>();
                dashboardBoList.Add(this._DashboardBO);
              }
            }
          }
        }
      }
      catch (IOException ex)
      {
        this._DashboardBO.ReturnValue = -1000;
        this._DashboardBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._DashboardBO.Error = ex.Message;
        this._DashboardBO.ExceptionMessage = ex.Source;
        this._DashboardBO.StackTrace = ex.StackTrace;
        dashboardBoList = new List<DashboardBO>();
        dashboardBoList.Add(this._DashboardBO);
      }
      catch (FormatException ex)
      {
        this._DashboardBO.ReturnValue = -1000;
        this._DashboardBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._DashboardBO.Error = ex.Message;
        this._DashboardBO.ExceptionMessage = ex.Source;
        this._DashboardBO.StackTrace = ex.StackTrace;
        dashboardBoList = new List<DashboardBO>();
        dashboardBoList.Add(this._DashboardBO);
      }
      catch (TimeoutException ex)
      {
        this._DashboardBO.ReturnValue = -1000;
        this._DashboardBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._DashboardBO.Error = ex.Message;
        this._DashboardBO.ExceptionMessage = ex.Source;
        this._DashboardBO.StackTrace = ex.StackTrace;
        dashboardBoList = new List<DashboardBO>();
        dashboardBoList.Add(this._DashboardBO);
      }
      catch (SystemException ex)
      {
        this._DashboardBO.ReturnValue = -1000;
        this._DashboardBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._DashboardBO.Error = ex.Message;
        this._DashboardBO.ExceptionMessage = ex.Source;
        this._DashboardBO.StackTrace = ex.StackTrace;
        dashboardBoList = new List<DashboardBO>();
        dashboardBoList.Add(this._DashboardBO);
      }
      return dashboardBoList;
    }

    public DashboardBO NotificationCount(UserDetailsBO _UserDetailsBO)
    {
      this._DashboardBO = new DashboardBO();
      try
      {
        using (HostingEnvironment.Impersonate())
        {
          if (!string.IsNullOrEmpty(_UserDetailsBO.User_ID))
          {
            if (!ConstantsBO._regexLoginID.IsMatch(_UserDetailsBO.User_ID))
            {
              this._DashboardBO.CustomMessage = ConstantsBO.UserIDIncorrectFormate;
              this._DashboardBO.ReturnValue = -1000;
              return this._DashboardBO;
            }
            this._DashboardDAL = new DashboardDAL();
            this._DashboardBO.Total_Records = this._DashboardDAL.NotificationCount(_UserDetailsBO);
            this._DashboardBO.User_ID = _UserDetailsBO.User_ID;
            this._DashboardBO.ReturnValue = 2000;
            this._DashboardBO.CustomMessage = ConstantsBO.SuccessMessage;
          }
        }
      }
      catch (IOException ex)
      {
        this._DashboardBO.ReturnValue = -1000;
        this._DashboardBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._DashboardBO.Error = ex.Message;
        this._DashboardBO.ExceptionMessage = ex.Source;
        this._DashboardBO.StackTrace = ex.StackTrace;
      }
      catch (FormatException ex)
      {
        this._DashboardBO.ReturnValue = -1000;
        this._DashboardBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._DashboardBO.Error = ex.Message;
        this._DashboardBO.ExceptionMessage = ex.Source;
        this._DashboardBO.StackTrace = ex.StackTrace;
      }
      catch (TimeoutException ex)
      {
        this._DashboardBO.ReturnValue = -1000;
        this._DashboardBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._DashboardBO.Error = ex.Message;
        this._DashboardBO.ExceptionMessage = ex.Source;
        this._DashboardBO.StackTrace = ex.StackTrace;
      }
      catch (SystemException ex)
      {
        this._DashboardBO.ReturnValue = -1000;
        this._DashboardBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._DashboardBO.Error = ex.Message;
        this._DashboardBO.ExceptionMessage = ex.Source;
        this._DashboardBO.StackTrace = ex.StackTrace;
      }
      return this._DashboardBO;
    }
  }
}
