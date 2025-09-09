// Decompiled with JetBrains decompiler
// Type: iExpense.APIServiceBAL.ValidateUserBAL
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using iExpense.APIServiceDAL;
using iExpense.Logging;
using iExpense.Models;
using Microsoft.Security.Application;
using System;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using System.IO;
using System.Text.RegularExpressions;
using System.Web.Hosting;

namespace iExpense.APIServiceBAL
{
  public class ValidateUserBAL
  {
    private ILogging _Logging;
    private UserProfileBO _UserProfileBO;
    private UserProfileDAL _UserProfileDAL;

    public ValidateUserBAL()
    {
      this._Logging = (ILogging) new Logger();
      this._UserProfileBO = new UserProfileBO();
    }

    public UserProfileBO UserDetials(string User)
    {
      User = User.Trim();
      try
      {
        if (!string.IsNullOrEmpty(User))
        {
          if (!ConstantsBO._regexLoginID.IsMatch(User))
          {
            this._UserProfileBO.CustomMessage = ConstantsBO.UserIDIncorrectFormate;
            this._UserProfileBO.ReturnValue = -1000;
            return this._UserProfileBO;
          }
          using (HostingEnvironment.Impersonate())
          {
            using (PrincipalContext context = new PrincipalContext(ContextType.Domain, "corp.exlservice.com", "DC=corp,DC=exlservice,DC=com"))
            {
              UserPrincipal byIdentity = UserPrincipal.FindByIdentity(context, User);
              if (byIdentity != null)
              {
                DirectoryEntry underlyingObject = byIdentity.GetUnderlyingObject() as DirectoryEntry;
                try
                {
                  if (underlyingObject != null)
                  {
                    this._UserProfileBO.Is_UserValid = true;
                    string columValue1 = CommonBAL.GetColumValue(underlyingObject.Properties["name"].Value);
                    string columValue2 = CommonBAL.GetColumValue(underlyingObject.Properties["mail"].Value);
                    string columValue3 = CommonBAL.GetColumValue(underlyingObject.Properties["mobile"].Value);
                    CommonBAL.GetColumValue(underlyingObject.Properties["streetAddress"].Value);
                    CommonBAL.GetColumValue(underlyingObject.Properties["l"].Value);
                    this._UserProfileBO.EmployeeName = columValue1;
                    this._UserProfileBO.User_ID = User;
                    this._UserProfileBO.Email = columValue2;
                    this._UserProfileBO.Register_Mobile_No = columValue3;
                  }
                  else
                  {
                    this._UserProfileBO.CustomMessage = ConstantsBO.UserIDIncorrectFormate;
                    this._UserProfileBO.ReturnValue = -1000;
                    return this._UserProfileBO;
                  }
                }
                catch (IOException ex)
                {
                  this._Logging.WriteLog(ex.Message.ToString());
                  this._UserProfileBO.ReturnValue = -1000;
                  this._UserProfileBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
                  this._UserProfileBO.Error = ex.Message;
                  this._UserProfileBO.ExceptionMessage = ex.Source;
                  this._UserProfileBO.StackTrace = ex.StackTrace;
                }
                catch (FormatException ex)
                {
                  this._Logging.WriteLog(ex.Message.ToString());
                  this._UserProfileBO.ReturnValue = -1000;
                  this._UserProfileBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
                  this._UserProfileBO.Error = ex.Message;
                  this._UserProfileBO.ExceptionMessage = ex.Source;
                  this._UserProfileBO.StackTrace = ex.StackTrace;
                }
                catch (SystemException ex)
                {
                  this._Logging.WriteLog(ex.Message.ToString());
                  this._UserProfileBO.ReturnValue = -1000;
                  this._UserProfileBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
                  this._UserProfileBO.Error = ex.Message;
                  this._UserProfileBO.ExceptionMessage = ex.Source;
                  this._UserProfileBO.StackTrace = ex.StackTrace;
                }
                finally
                {
                  underlyingObject?.Dispose();
                }
              }
            }
          }
        }
        else
        {
          this._UserProfileBO.CustomMessage = ConstantsBO.BlankUserID;
          this._UserProfileBO.ReturnValue = -1000;
          return this._UserProfileBO;
        }
      }
      catch (IOException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._UserProfileBO.ReturnValue = -1000;
        this._UserProfileBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._UserProfileBO.Error = ex.Message;
        this._UserProfileBO.ExceptionMessage = ex.Source;
        this._UserProfileBO.StackTrace = ex.StackTrace;
      }
      catch (FormatException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._UserProfileBO.ReturnValue = -1000;
        this._UserProfileBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._UserProfileBO.Error = ex.Message;
        this._UserProfileBO.ExceptionMessage = ex.Source;
        this._UserProfileBO.StackTrace = ex.StackTrace;
      }
      catch (SystemException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._UserProfileBO.ReturnValue = -1000;
        this._UserProfileBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._UserProfileBO.Error = ex.Message;
        this._UserProfileBO.ExceptionMessage = ex.Source;
        this._UserProfileBO.StackTrace = ex.StackTrace;
      }
      return this._UserProfileBO;
    }

    public UserProfileBO IsValidUser(UserDetailsBO _UserDetailsBO)
    {
      string ValidationMessage = string.Empty;
      try
      {
        if (string.IsNullOrEmpty(_UserDetailsBO.P_APP_VERSION))
        {
          this._UserProfileBO.CustomMessage = "Please update to the latest version of iExpense app";
          this._UserProfileBO.ReturnValue = -1000;
          return this._UserProfileBO;
        }
        if (!string.IsNullOrEmpty(_UserDetailsBO.User_ID))
        {
          if (!ConstantsBO._regexLoginID.IsMatch(_UserDetailsBO.User_ID))
          {
            this._UserProfileBO.CustomMessage = ConstantsBO.UserIDIncorrectFormate;
            this._UserProfileBO.ReturnValue = -1000;
            return this._UserProfileBO;
          }
          _UserDetailsBO.User_ID = AntiXss.HtmlEncode(_UserDetailsBO.User_ID.ToLower());
          using (HostingEnvironment.Impersonate())
          {
            using (PrincipalContext context = new PrincipalContext(ContextType.Domain, "corp.exlservice.com", "DC=corp,DC=exlservice,DC=com"))
            {
              string ADConnectionString = ConfigurationManager.ConnectionStrings["ADConnectionString"].ToString();
              UserPrincipal byIdentity = UserPrincipal.FindByIdentity(context, _UserDetailsBO.User_ID);
              if (byIdentity != null && ValidateUserBAL.LogonValid(_UserDetailsBO.User_ID, _UserDetailsBO.Password, ADConnectionString))
              {
                string str1 = ConfigurationSettings.AppSettings[ConstantsBO.IsAlowVender].ToString();
                DateTime dateTime1 = Convert.ToDateTime("1/1/0001 12:00:00 AM");
                DateTime dateTime2 = Convert.ToDateTime((object) byIdentity.AccountExpirationDate);
                Convert.ToDateTime((object) byIdentity.AccountLockoutTime);
                bool flag = byIdentity.IsAccountLockedOut();
                if (Convert.ToBoolean((object) byIdentity.Enabled))
                {
                  if (!flag)
                  {
                    DirectoryEntry underlyingObject = byIdentity.GetUnderlyingObject() as DirectoryEntry;
                    DirectoryEntry searchRoot = new DirectoryEntry();
                    using (DirectorySearcher directorySearcher = new DirectorySearcher(searchRoot))
                    {
                      try
                      {
                        if ((dateTime1 == dateTime2 ? 1 : (dateTime2 > DateTime.Now ? 1 : 0)) != 0)
                        {
                          if (underlyingObject != null)
                          {
                            string columValue1 = CommonBAL.GetColumValue(underlyingObject.Properties["name"].Value);
                            string columValue2 = CommonBAL.GetColumValue(underlyingObject.Properties["mail"].Value);
                            string columValue3 = CommonBAL.GetColumValue(underlyingObject.Properties["mobile"].Value);
                            CommonBAL.GetColumValue(underlyingObject.Properties["streetAddress"].Value);
                            CommonBAL.GetColumValue(underlyingObject.Properties["l"].Value);
                            string columValue4 = CommonBAL.GetColumValue(underlyingObject.Properties["EmployeeType"].Value);
                            string str2 = "maxPwdAge=*";
                            directorySearcher.Filter = str2;
                            directorySearcher.PropertiesToLoad.Add("maxPwdAge");
                            long num1 = 0;
                            SearchResult one = directorySearcher.FindOne();
                            long num2 = 0;
                            if (one != null)
                              num2 = (long) one.Properties["maxPwdAge"][0] / -864000000000L;
                            string pattern = "^[a-zA-Z\\-\\.']$";
                            _UserDetailsBO.User_ID = _UserDetailsBO.User_ID.Trim();
                            if (!new Regex(pattern).IsMatch(_UserDetailsBO.User_ID))
                              directorySearcher.Filter = "(&(ObjectClass=user)(sAMAccountName=" + _UserDetailsBO.User_ID + "))";
                            directorySearcher.PropertiesToLoad.Add("pwdLastSet");
                            SearchResultCollection all = directorySearcher.FindAll();
                            if (all.Count >= 1)
                            {
                              DateTime dateTime3 = DateTime.FromFileTime((long) all[0].Properties["pwdLastSet"][0]);
                              long num3 = num2;
                              DateTime dateTime4 = DateTime.Today;
                              dateTime4 = dateTime4.Date;
                              long days = (long) dateTime4.Subtract(dateTime3.Date).Days;
                              num1 = num3 - days;
                            }
                            if (num1 > 0L)
                            {
                              if (ConstantsBO._regexLoginID.IsMatch(_UserDetailsBO.User_ID))
                              {
                                if (columValue4.ToLower() == "employee" || columValue4.ToLower() == "vendor" && str1.ToLower() == "yes")
                                {
                                  this._UserProfileBO.ReturnValue = 2000;
                                  this._UserProfileBO.EmployeeName = columValue1;
                                  this._UserProfileBO.User_ID = _UserDetailsBO.User_ID;
                                  this._UserProfileBO.Email = columValue2;
                                  this._UserProfileBO.Register_Mobile_No = columValue3;
                                  this._UserProfileBO.Is_UserValid = true;
                                  this._UserProfileBO.DeviceID = "fsdhgfdhgasfdh";
                                  this._UserProfileBO.Is_Notification = "Y";
                                  this._UserProfileBO.Is_Email = "Y";
                                  this._UserProfileBO.API_KEY = "55555555";
                                  this._UserProfileBO.Created_By = _UserDetailsBO.User_ID;
                                  this._UserProfileBO.Modified_By = _UserDetailsBO.User_ID;
                                  this._UserProfileDAL = new UserProfileDAL();
                                  int num4 = this._UserProfileDAL.RegisterUser(this._UserProfileBO, out ValidationMessage);
                                  this._UserProfileBO.ReturnValue = num4;
                                  if (num4 == 2000)
                                  {
                                    this._UserProfileBO.CustomMessage = ConstantsBO.UserRegisterSuccess;
                                    UserProfileBO userProfileBo = new UserProfileBO();
                                    UserProfileBO registerUser = this.GetRegisterUser(_UserDetailsBO);
                                    this._UserProfileBO.User_ID = registerUser.User_ID;
                                    this._UserProfileBO.First_Name = registerUser.First_Name;
                                    this._UserProfileBO.FULL_NAME = registerUser.FULL_NAME;
                                    this._UserProfileBO.Is_Notification = registerUser.Is_Notification;
                                    this._UserProfileBO.Is_Email = registerUser.Is_Email;
                                    this._UserProfileBO.Is_Register = registerUser.Is_Register;
                                    this._UserProfileBO.Is_PinSet = registerUser.Is_PinSet;
                                  }
                                  else
                                  {
                                    this._UserProfileBO.ReturnValue = -1007;
                                    this._UserProfileBO.CustomMessage = ValidationMessage;
                                    this._UserProfileBO.Is_UserValid = false;
                                    return this._UserProfileBO;
                                  }
                                }
                                else
                                {
                                  this._UserProfileBO.ReturnValue = -1007;
                                  this._UserProfileBO.CustomMessage = ConstantsBO.Access_Denied;
                                  this._UserProfileBO.Is_UserValid = false;
                                  return this._UserProfileBO;
                                }
                              }
                              else
                              {
                                this._UserProfileBO.ReturnValue = -1002;
                                this._UserProfileBO.CustomMessage = ConstantsBO.InvalidUserIdPassMess;
                                this._UserProfileBO.Is_UserValid = false;
                                return this._UserProfileBO;
                              }
                            }
                            else
                            {
                              this._UserProfileBO.ReturnValue = -1009;
                              this._UserProfileBO.CustomMessage = ConstantsBO.ExpiredPwd;
                              this._UserProfileBO.Is_UserValid = false;
                              return this._UserProfileBO;
                            }
                          }
                          else
                          {
                            this._UserProfileBO.Is_UserValid = false;
                            this._UserProfileBO.CustomMessage = ConstantsBO.BlankUserID;
                            this._UserProfileBO.ReturnValue = -1000;
                            return this._UserProfileBO;
                          }
                        }
                        else
                        {
                          this._UserProfileBO.ReturnValue = -1006;
                          this._UserProfileBO.CustomMessage = ConstantsBO.UserIDExpired;
                          this._UserProfileBO.Is_UserValid = false;
                          return this._UserProfileBO;
                        }
                      }
                      catch (IOException ex)
                      {
                        this._Logging.WriteLog(ex.Message.ToString());
                        this._UserProfileBO.Is_UserValid = false;
                        this._UserProfileBO.ReturnValue = -1000;
                        this._UserProfileBO.Error = ex.Message;
                        this._UserProfileBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
                        this._UserProfileBO.ExceptionMessage = ex.Source;
                        this._UserProfileBO.StackTrace = ex.StackTrace;
                      }
                      catch (FormatException ex)
                      {
                        this._Logging.WriteLog(ex.Message.ToString());
                        this._UserProfileBO.Is_UserValid = false;
                        this._UserProfileBO.ReturnValue = -1000;
                        this._UserProfileBO.Error = ex.Message;
                        this._UserProfileBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
                        this._UserProfileBO.ExceptionMessage = ex.Source;
                        this._UserProfileBO.StackTrace = ex.StackTrace;
                      }
                      catch (SystemException ex)
                      {
                        this._Logging.WriteLog(ex.Message.ToString());
                        this._UserProfileBO.Is_UserValid = false;
                        this._UserProfileBO.ReturnValue = -1000;
                        this._UserProfileBO.Error = ex.Message;
                        this._UserProfileBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
                        this._UserProfileBO.ExceptionMessage = ex.Source;
                        this._UserProfileBO.StackTrace = ex.StackTrace;
                      }
                      catch (Exception ex)
                      {
                        this._Logging.WriteLog(ex.Message.ToString());
                        this._UserProfileBO.Is_UserValid = false;
                        this._UserProfileBO.ReturnValue = -1000;
                        this._UserProfileBO.Error = ex.Message;
                        this._UserProfileBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
                        this._UserProfileBO.ExceptionMessage = ex.Source;
                        this._UserProfileBO.StackTrace = ex.StackTrace;
                      }
                      finally
                      {
                        if (underlyingObject != null)
                          ;
                        if (searchRoot != null)
                          ;
                        directorySearcher?.Dispose();
                      }
                    }
                  }
                  else
                  {
                    this._UserProfileBO.ReturnValue = -1005;
                    this._UserProfileBO.CustomMessage = ConstantsBO.UserIDLocked;
                    this._UserProfileBO.Is_UserValid = false;
                    return this._UserProfileBO;
                  }
                }
                else
                {
                  this._UserProfileBO.ReturnValue = -1005;
                  this._UserProfileBO.CustomMessage = ConstantsBO.UserIDDisabled;
                  this._UserProfileBO.Is_UserValid = false;
                  return this._UserProfileBO;
                }
              }
              else
              {
                this._UserProfileBO.CustomMessage = ConstantsBO.UserIDNotFound;
                this._UserProfileBO.ReturnValue = -1000;
                this._UserProfileBO.Is_UserValid = false;
                return this._UserProfileBO;
              }
            }
          }
        }
        else
        {
          this._UserProfileBO.CustomMessage = ConstantsBO.BlankUserID;
          this._UserProfileBO.ReturnValue = -1000;
          return this._UserProfileBO;
        }
      }
      catch (IOException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._UserProfileBO.ReturnValue = -1000;
        this._UserProfileBO.Error = ex.Message;
        this._UserProfileBO.ExceptionMessage = ex.Source;
        this._UserProfileBO.StackTrace = ex.StackTrace;
      }
      catch (FormatException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._UserProfileBO.ReturnValue = -1000;
        this._UserProfileBO.Error = ex.Message;
        this._UserProfileBO.ExceptionMessage = ex.Source;
        this._UserProfileBO.StackTrace = ex.StackTrace;
      }
      catch (SystemException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._UserProfileBO.ReturnValue = -1000;
        this._UserProfileBO.Error = ex.Message;
        this._UserProfileBO.ExceptionMessage = ex.Source;
        this._UserProfileBO.StackTrace = ex.StackTrace;
      }
      return this._UserProfileBO;
    }

    public UserProfileBO GetRegisterUser(UserDetailsBO _UserDetailsBO)
    {
      try
      {
        using (HostingEnvironment.Impersonate())
        {
          if (!string.IsNullOrEmpty(_UserDetailsBO.User_ID))
          {
            if (!ConstantsBO._regexLoginID.IsMatch(_UserDetailsBO.User_ID))
            {
              this._UserProfileBO.ReturnValue = -1000;
              this._UserProfileBO.CustomMessage = ConstantsBO.UserIDIncorrectFormate;
              return this._UserProfileBO;
            }
            _UserDetailsBO.User_ID = AntiXss.HtmlEncode(_UserDetailsBO.User_ID);
            string empty = string.Empty;
            this._UserProfileDAL = new UserProfileDAL();
            DataTable registerUser = this._UserProfileDAL.GetRegisterUser(_UserDetailsBO);
            if (registerUser.Rows.Count > 0)
            {
              this._UserProfileBO.User_ID = CommonBAL.GetColumValue(registerUser.Rows[0]["User_ID"]);
              this._UserProfileBO.First_Name = CommonBAL.GetColumValue(registerUser.Rows[0]["First_Name"]);
              this._UserProfileBO.Is_Notification = CommonBAL.GetColumValue(registerUser.Rows[0]["Is_Notification"]);
              this._UserProfileBO.Is_Email = CommonBAL.GetColumValue(registerUser.Rows[0]["Is_Email"]);
              this._UserProfileBO.FULL_NAME = CommonBAL.GetColumValue(registerUser.Rows[0]["FULL_NAME"]);
              this._UserProfileBO.Is_Register = true;
              if (!string.IsNullOrEmpty(CommonBAL.GetColumValue(registerUser.Rows[0]["MPIN"])))
                this._UserProfileBO.Is_PinSet = true;
              else
                this._UserProfileBO.Is_PinSet = false;
            }
            else
            {
              this._UserProfileBO.Is_PinSet = false;
              this._UserProfileBO.Is_Register = false;
            }
          }
          else
          {
            this._UserProfileBO.ReturnValue = -1000;
            this._UserProfileBO.CustomMessage = ConstantsBO.BlankUserID;
            return this._UserProfileBO;
          }
        }
      }
      catch (IOException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._UserProfileBO.Is_PinSet = false;
        this._UserProfileBO.Is_Register = false;
        this._UserProfileBO.ReturnValue = -1000;
        this._UserProfileBO.Error = ex.Message;
        this._UserProfileBO.ExceptionMessage = ex.Source;
        this._UserProfileBO.StackTrace = ex.StackTrace;
        StackFrame frame = new StackTrace((Exception) ex, true).GetFrame(0);
        int fileLineNumber = frame.GetFileLineNumber();
        CommonBAL.WriteErrorLog(new ErrorLogger()
        {
          ErrorReturnValue = -1000,
          ErrorMessage = ex.Message,
          ErrorSource = ex.Source,
          ErrorStackTrace = ex.StackTrace,
          ErrorFileName = frame.ToString(),
          ErrorLine = fileLineNumber,
          User_ID = _UserDetailsBO.User_ID
        });
      }
      catch (FormatException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._UserProfileBO.Is_PinSet = false;
        this._UserProfileBO.Is_Register = false;
        this._UserProfileBO.ReturnValue = -1000;
        this._UserProfileBO.Error = ex.Message;
        this._UserProfileBO.ExceptionMessage = ex.Source;
        this._UserProfileBO.StackTrace = ex.StackTrace;
        StackFrame frame = new StackTrace((Exception) ex, true).GetFrame(0);
        int fileLineNumber = frame.GetFileLineNumber();
        CommonBAL.WriteErrorLog(new ErrorLogger()
        {
          ErrorReturnValue = -1000,
          ErrorMessage = ex.Message,
          ErrorSource = ex.Source,
          ErrorStackTrace = ex.StackTrace,
          ErrorFileName = frame.ToString(),
          ErrorLine = fileLineNumber,
          User_ID = _UserDetailsBO.User_ID
        });
      }
      catch (SystemException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._UserProfileBO.Is_PinSet = false;
        this._UserProfileBO.Is_Register = false;
        this._UserProfileBO.ReturnValue = -1000;
        this._UserProfileBO.Error = ex.Message;
        this._UserProfileBO.ExceptionMessage = ex.Source;
        this._UserProfileBO.StackTrace = ex.StackTrace;
        StackFrame frame = new StackTrace((Exception) ex, true).GetFrame(0);
        int fileLineNumber = frame.GetFileLineNumber();
        CommonBAL.WriteErrorLog(new ErrorLogger()
        {
          ErrorReturnValue = -1000,
          ErrorMessage = ex.Message,
          ErrorSource = ex.Source,
          ErrorStackTrace = ex.StackTrace,
          ErrorFileName = frame.ToString(),
          ErrorLine = fileLineNumber,
          User_ID = _UserDetailsBO.User_ID
        });
      }
      return this._UserProfileBO;
    }

    public UserProfileBO GetiExpense(string User_ID)
    {
      string empty = string.Empty;
      try
      {
        using (HostingEnvironment.Impersonate())
        {
          if (!string.IsNullOrEmpty(User_ID))
          {
            if (!ConstantsBO._regexLoginID.IsMatch(User_ID))
            {
              this._UserProfileBO.CustomMessage = ConstantsBO.UserIDIncorrectFormate;
              this._UserProfileBO.ReturnValue = -1000;
              return this._UserProfileBO;
            }
            DataTable dataTable = new DataTable();
            this._UserProfileDAL = new UserProfileDAL();
            this._UserProfileBO = this._UserProfileDAL.GetiExpense(User_ID, this._UserProfileBO);
            if (Convert.ToInt32(this._UserProfileBO.AccountStatus) == 1000)
            {
              this._UserProfileBO.ReturnValue = -1005;
              this._UserProfileBO.CustomMessage = ConstantsBO.UserIDDisabled;
              this._UserProfileBO.Is_UserValid = false;
              return this._UserProfileBO;
            }
            if (Convert.ToInt32(this._UserProfileBO.AccountStatus) == 1001)
            {
              this._UserProfileBO.ReturnValue = 2000;
              this._UserProfileBO.CustomMessage = ConstantsBO.UserIDLocked;
              this._UserProfileBO.Is_UserValid = false;
              return this._UserProfileBO;
            }
            if (Convert.ToInt32(this._UserProfileBO.AccountStatus) == 1003)
            {
              this._UserProfileBO.ExceptionMessage = ConstantsBO.UserIDNotFound;
              this._UserProfileBO.CustomMessage = ConstantsBO.UserIDNotFound;
              this._UserProfileBO.Is_UserValid = false;
              return this._UserProfileBO;
            }
            if (Convert.ToInt32(this._UserProfileBO.AccountStatus) == 1004)
            {
              this._UserProfileBO.ReturnValue = -1006;
              this._UserProfileBO.CustomMessage = ConstantsBO.UserIDExpired;
              this._UserProfileBO.Is_UserValid = false;
              return this._UserProfileBO;
            }
            if (Convert.ToInt32(this._UserProfileBO.AccountStatus) == 1002)
            {
              this._UserProfileBO.CustomMessage = ConstantsBO.SuccessMessage;
              this._UserProfileBO.ReturnValue = 2000;
              this._UserProfileBO.Is_UserValid = true;
            }
          }
        }
      }
      catch (IOException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._UserProfileBO.ReturnValue = -1000;
        this._UserProfileBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._UserProfileBO.Error = ex.Message;
        this._UserProfileBO.ExceptionMessage = ex.Source;
        this._UserProfileBO.StackTrace = ex.StackTrace;
      }
      catch (FormatException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._UserProfileBO.ReturnValue = -1000;
        this._UserProfileBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._UserProfileBO.Error = ex.Message;
        this._UserProfileBO.ExceptionMessage = ex.Source;
        this._UserProfileBO.StackTrace = ex.StackTrace;
      }
      catch (SystemException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._UserProfileBO.ReturnValue = -1000;
        this._UserProfileBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._UserProfileBO.Error = ex.Message;
        this._UserProfileBO.ExceptionMessage = ex.Source;
        this._UserProfileBO.StackTrace = ex.StackTrace;
      }
      return this._UserProfileBO;
    }

    private static bool LogonValid(string UserName, string secureString, string ADConnectionString)
    {
      if ((ConfigurationManager.AppSettings["IsProduction"].ToString() == "Y" ? 1 : 0) == 0)
        return true;
      DirectoryEntry searchRoot = new DirectoryEntry("LDAP://" + ADConnectionString, UserName, secureString);
      try
      {
        string pattern = "^[a-zA-Z\\-\\.']$";
        UserName = UserName.Trim();
        Regex regex = new Regex(pattern);
        object nativeObject = searchRoot.NativeObject;
        DirectorySearcher directorySearcher = new DirectorySearcher(searchRoot);
        if (!regex.IsMatch(UserName))
          directorySearcher.Filter = "samaccountname=" + UserName;
        directorySearcher.PropertiesToLoad.Add("cn");
        if (directorySearcher.FindOne() == null)
          throw new Exception();
        return true;
      }
      catch (IOException ex)
      {
        return false;
      }
      catch (FormatException ex)
      {
        return false;
      }
      catch (SystemException ex)
      {
        return false;
      }
    }
  }
}
