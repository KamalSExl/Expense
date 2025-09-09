// Decompiled with JetBrains decompiler
// Type: iExpense.APIServiceBAL.LoginPINBAL
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using iExpense.APIServiceDAL;
using iExpense.Logging;
using iExpense.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Security.Application;
using System;
using System.Configuration;
using System.Diagnostics;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using System.IO;
using System.Text.RegularExpressions;
using System.Web.Hosting;

namespace iExpense.APIServiceBAL
{
  public class LoginPINBAL
  {
    private ILogging _Logging;
    private UserProfileBO _UserProfileBO = (UserProfileBO) null;
    private UserProfileDAL _UserProfileDAL = (UserProfileDAL) null;
    private LoginPINDAL _LoginPINDAL = (LoginPINDAL) null;
    private CommonBO _CommonBO = (CommonBO) null;

    public LoginPINBAL()
    {
      this._UserProfileBO = new UserProfileBO();
      this._UserProfileDAL = new UserProfileDAL();
      this._LoginPINDAL = new LoginPINDAL();
      this._CommonBO = new CommonBO();
      this._Logging = (ILogging) new Logger();
    }

    public CommonBO SetPIN(mPinBO _mPinBO)
    {
      int T_CNT = 0;
      try
      {
        if (!string.IsNullOrEmpty(_mPinBO.User_ID))
        {
          if (!ConstantsBO._regexLoginID.IsMatch(_mPinBO.User_ID))
          {
            this._CommonBO.CustomMessage = ConstantsBO.UserIDIncorrectFormate;
            this._CommonBO.ReturnValue = -1000;
            return this._CommonBO;
          }
          _mPinBO.User_ID = AntiXss.HtmlEncode(_mPinBO.User_ID.ToLower());
          if (string.IsNullOrEmpty(Convert.ToString(_mPinBO.Login_PIN)))
          {
            this._CommonBO.CustomMessage = ConstantsBO.BlankPINMess;
            this._CommonBO.ReturnValue = -1000;
            return this._CommonBO;
          }
          using (HostingEnvironment.Impersonate())
          {
            _mPinBO.Device_ID = "fsdhgfdhgasfdh";
            _mPinBO.API_KEY = "55555555";
            int num = this._LoginPINDAL.SetPIN(_mPinBO, out T_CNT);
            switch (num)
            {
              case -1013:
                this._CommonBO.Error = ConstantsBO.SQLException;
                this._CommonBO.ReturnValue = -1013;
                this._CommonBO.CustomMessage = ConstantsBO.SQLException;
                break;
              case 5002:
                this._CommonBO.CustomMessage = ConstantsBO.SetPINSuccess;
                this._CommonBO.ReturnValue = num;
                this._CommonBO.T_CNT = T_CNT;
                this._CommonBO.Is_PinSet = true;
                break;
              default:
                this._CommonBO.Error = ConstantsBO.CustomExceptionMessage;
                this._CommonBO.ReturnValue = -1000;
                this._CommonBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
                break;
            }
          }
        }
        else
        {
          this._CommonBO.CustomMessage = ConstantsBO.BlankUserID;
          this._CommonBO.ReturnValue = -1000;
          return this._CommonBO;
        }
      }
      catch (IOException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._CommonBO.Error = ex.Message;
        this._CommonBO.ReturnValue = -1000;
        this._CommonBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._CommonBO.ExceptionMessage = ex.Source;
        this._CommonBO.StackTrace = ex.StackTrace;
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
          User_ID = _mPinBO.User_ID
        });
      }
      catch (FormatException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._CommonBO.Error = ex.Message;
        this._CommonBO.ReturnValue = -1000;
        this._CommonBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._CommonBO.ExceptionMessage = ex.Source;
        this._CommonBO.StackTrace = ex.StackTrace;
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
          User_ID = _mPinBO.User_ID
        });
      }
      catch (TimeoutException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._CommonBO.Error = ex.Message;
        this._CommonBO.ReturnValue = -1000;
        this._CommonBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._CommonBO.ExceptionMessage = ex.Source;
        this._CommonBO.StackTrace = ex.StackTrace;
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
          User_ID = _mPinBO.User_ID
        });
      }
      catch (SystemException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._CommonBO.Error = ex.Message;
        this._CommonBO.ReturnValue = -1000;
        this._CommonBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._CommonBO.ExceptionMessage = ex.Source;
        this._CommonBO.StackTrace = ex.StackTrace;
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
          User_ID = _mPinBO.User_ID
        });
      }
      return this._CommonBO;
    }

    private bool IsValidPIN(string User_ID, int Login_PIN, out int T_CNT)
    {
      bool flag = false;
      string empty = string.Empty;
      T_CNT = 0;
      try
      {
        using (HostingEnvironment.Impersonate())
          flag = this._LoginPINDAL.IsValidPIN(User_ID, Login_PIN, out T_CNT) == 5000;
      }
      catch (IOException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._UserProfileBO.ReturnValue = -1000;
        this._UserProfileBO.ID = -1000;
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
          User_ID = User_ID
        });
      }
      catch (FormatException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._UserProfileBO.ReturnValue = -1000;
        this._UserProfileBO.ID = -1000;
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
          User_ID = User_ID
        });
      }
      catch (SystemException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._UserProfileBO.ReturnValue = -1000;
        this._UserProfileBO.ID = -1000;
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
          User_ID = User_ID
        });
      }
      return flag;
    }

    public UserProfileBO PINLogin(string User_ID, int Login_PIN, string P_APP_VERSION)
    {
      int T_CNT = 0;
      User_ID = User_ID.Trim();
      try
      {
        if (string.IsNullOrEmpty(P_APP_VERSION))
        {
          this._UserProfileBO.CustomMessage = "Please update to the latest version of iExpense app";
          this._UserProfileBO.ReturnValue = -1000;
          return this._UserProfileBO;
        }
        if (!string.IsNullOrEmpty(User_ID))
        {
          if (!ConstantsBO._regexLoginID.IsMatch(User_ID))
          {
            this._UserProfileBO.CustomMessage = ConstantsBO.UserIDIncorrectFormate;
            this._UserProfileBO.ReturnValue = -1000;
            return this._UserProfileBO;
          }
          User_ID = AntiXss.HtmlEncode(User_ID.ToLower());
          if (Login_PIN < 0)
          {
            this._UserProfileBO.CustomMessage = ConstantsBO.BlankPINMess;
            this._UserProfileBO.ReturnValue = -1000;
            return this._UserProfileBO;
          }
          using (HostingEnvironment.Impersonate())
          {
            using (PrincipalContext context = new PrincipalContext(ContextType.Domain, "corp.exlservice.com", "DC=corp,DC=exlservice,DC=com"))
            {
              if (ConstantsBO._regexLoginID.IsMatch(User_ID) && this.IsValidPIN(User_ID, Login_PIN, out T_CNT))
              {
                UserPrincipal byIdentity = UserPrincipal.FindByIdentity(context, User_ID);
                if (byIdentity != null)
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
                                            System.DirectoryServices.DirectoryEntry underlyingObject = byIdentity.GetUnderlyingObject() as System.DirectoryServices.DirectoryEntry;
                                            System.DirectoryServices.DirectoryEntry searchRoot = new System.DirectoryServices.DirectoryEntry();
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
                              User_ID = User_ID.Trim();
                              if (!new Regex(pattern).IsMatch(User_ID))
                                directorySearcher.Filter = "(&(ObjectClass=user)(sAMAccountName=" + User_ID + "))";
                              directorySearcher.PropertiesToLoad.Add("pwdLastSet");
                              SearchResultCollection all = directorySearcher.FindAll();
                              if (all.Count >= 1)
                              {
                                DateTime dateTime3 = DateTime.FromFileTime((long) all[0].Properties["pwdLastSet"][0]);
                                num1 = num2 - (long) DateTime.Today.Date.Subtract(dateTime3.Date).Days;
                              }
                              if (num1 > 0L)
                              {
                                if (columValue4.ToLower() == "employee" || columValue4.ToLower() == "vendor" && str1.ToLower() == "yes")
                                {
                                  this._UserProfileBO.ReturnValue = 2000;
                                  this._UserProfileBO.EmployeeName = columValue1;
                                  this._UserProfileBO.User_ID = User_ID;
                                  this._UserProfileBO.Email = columValue2;
                                  this._UserProfileBO.Register_Mobile_No = columValue3;
                                  this._UserProfileBO.Is_UserValid = true;
                                  this._UserProfileBO.Is_PinVerified = true;
                                  this._UserProfileBO.Is_PinSet = true;
                                  ValidateUserBAL validateUserBal = new ValidateUserBAL();
                                  UserDetailsBO _UserDetailsBO = new UserDetailsBO();
                                  _UserDetailsBO.User_ID = User_ID;
                                  UserProfileBO userProfileBo = new UserProfileBO();
                                  UserProfileBO registerUser = validateUserBal.GetRegisterUser(_UserDetailsBO);
                                  this._UserProfileBO.User_ID = registerUser.User_ID;
                                  this._UserProfileBO.First_Name = registerUser.First_Name;
                                  this._UserProfileBO.FULL_NAME = registerUser.FULL_NAME;
                                  this._UserProfileBO.Is_Notification = registerUser.Is_Notification;
                                  this._UserProfileBO.Is_Email = registerUser.Is_Email;
                                  this._UserProfileBO.Is_Register = registerUser.Is_Register;
                                  this._UserProfileBO.Is_PinSet = registerUser.Is_PinSet;
                                  this._UserProfileBO.CustomMessage = ConstantsBO.SuccessMessage;
                                  this._UserProfileBO.T_CNT = T_CNT;
                                }
                                else
                                {
                                  this._UserProfileBO.ReturnValue = -1007;
                                  this._UserProfileBO.CustomMessage = ConstantsBO.Access_Denied;
                                  this._UserProfileBO.Is_UserValid = false;
                                  this._UserProfileBO.Is_PinVerified = false;
                                  return this._UserProfileBO;
                                }
                              }
                              else
                              {
                                this._UserProfileBO.ReturnValue = -1009;
                                this._UserProfileBO.CustomMessage = ConstantsBO.ExpiredPwd;
                                this._UserProfileBO.Is_UserValid = false;
                                this._UserProfileBO.Is_PinVerified = false;
                                return this._UserProfileBO;
                              }
                            }
                            else
                            {
                              this._UserProfileBO.Is_UserValid = false;
                              this._UserProfileBO.Is_PinVerified = false;
                              this._UserProfileBO.CustomMessage = ConstantsBO.UserIDNotFound;
                              this._UserProfileBO.ReturnValue = -1000;
                              return this._UserProfileBO;
                            }
                          }
                          else
                          {
                            this._UserProfileBO.ReturnValue = -1006;
                            this._UserProfileBO.CustomMessage = ConstantsBO.UserIDExpired;
                            this._UserProfileBO.Is_UserValid = false;
                            this._UserProfileBO.Is_PinVerified = false;
                            return this._UserProfileBO;
                          }
                        }
                        catch (IOException ex)
                        {
                          this._Logging.WriteLog(ex.Message.ToString());
                          this._UserProfileBO.Is_UserValid = false;
                          this._UserProfileBO.Is_PinVerified = false;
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
                          this._UserProfileBO.Is_PinVerified = false;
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
                          this._UserProfileBO.Is_PinVerified = false;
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
                    this._UserProfileBO.Is_PinVerified = false;
                    return this._UserProfileBO;
                  }
                }
                else
                {
                  this._UserProfileBO.ReturnValue = -1008;
                  this._UserProfileBO.CustomMessage = ConstantsBO.UserIDNotFound;
                  this._UserProfileBO.Is_UserValid = false;
                  this._UserProfileBO.Is_PinVerified = false;
                }
              }
              else
              {
                this._UserProfileBO.ReturnValue = -1010;
                this._UserProfileBO.CustomMessage = ConstantsBO.InvalidUserIdPINMess;
                this._UserProfileBO.Is_UserValid = false;
                this._UserProfileBO.Is_PinVerified = false;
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
        this._UserProfileBO.Is_UserValid = false;
        this._UserProfileBO.Is_PinVerified = false;
        this._UserProfileBO.ReturnValue = -1000;
        this._UserProfileBO.ID = -1000;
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
          User_ID = User_ID
        });
      }
      catch (FormatException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._UserProfileBO.Is_UserValid = false;
        this._UserProfileBO.Is_PinVerified = false;
        this._UserProfileBO.ReturnValue = -1000;
        this._UserProfileBO.ID = -1000;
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
          User_ID = User_ID
        });
      }
      catch (SystemException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._UserProfileBO.Is_UserValid = false;
        this._UserProfileBO.Is_PinVerified = false;
        this._UserProfileBO.ReturnValue = -1000;
        this._UserProfileBO.ID = -1000;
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
          User_ID = User_ID
        });
      }
      return this._UserProfileBO;
    }

    public CommonBO UpdateDeviceID(DeviceIDBO _DeviceIDBO)
    {
      try
      {
        if (!string.IsNullOrEmpty(_DeviceIDBO.User_ID))
        {
          if (!ConstantsBO._regexLoginID.IsMatch(_DeviceIDBO.User_ID))
          {
            this._CommonBO.CustomMessage = "User id is not in correct format";
            this._CommonBO.ReturnValue = -1000;
            return this._CommonBO;
          }
          _DeviceIDBO.User_ID = AntiXss.HtmlEncode(_DeviceIDBO.User_ID);
          if (!string.IsNullOrEmpty(_DeviceIDBO.Device_ID))
          {
            if (!ConstantsBO._regexiExpenseInput.IsMatch(_DeviceIDBO.Device_ID))
            {
              this._CommonBO.CustomMessage = "Device id is not in correct format";
              this._CommonBO.ReturnValue = -1000;
              return this._CommonBO;
            }
            _DeviceIDBO.Device_ID = AntiXss.HtmlEncode(_DeviceIDBO.Device_ID);
            if (!string.IsNullOrEmpty(_DeviceIDBO.Token_ID))
            {
              if (!ConstantsBO._regexiExpenseInput.IsMatch(_DeviceIDBO.Token_ID))
              {
                this._CommonBO.CustomMessage = "Token id is not in correct format";
                this._CommonBO.ReturnValue = -1000;
                return this._CommonBO;
              }
              _DeviceIDBO.Token_ID = AntiXss.HtmlEncode(_DeviceIDBO.Token_ID);
              if (!string.IsNullOrEmpty(_DeviceIDBO.Service_Type))
              {
                if (!ConstantsBO._regexiExpenseInput.IsMatch(_DeviceIDBO.Service_Type))
                {
                  this._CommonBO.CustomMessage = "Service type is not in correct format";
                  this._CommonBO.ReturnValue = -1000;
                  return this._CommonBO;
                }
                _DeviceIDBO.Service_Type = AntiXss.HtmlEncode(_DeviceIDBO.Service_Type);
                int num = 0;
                using (HostingEnvironment.Impersonate())
                {
                  if (num > 0)
                  {
                    this._CommonBO.CustomMessage = ConstantsBO.DeviceIDUpdateSuccess;
                    this._CommonBO.ReturnValue = num;
                  }
                  else if (num == -1013)
                  {
                    this._CommonBO.Error = ConstantsBO.SQLException;
                    this._CommonBO.ReturnValue = -1013;
                    this._CommonBO.CustomMessage = ConstantsBO.SQLException;
                  }
                  else
                  {
                    this._CommonBO.Error = ConstantsBO.CustomExceptionMessage;
                    this._CommonBO.ReturnValue = -1000;
                    this._CommonBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
                  }
                }
              }
              else
              {
                this._CommonBO.CustomMessage = "Service type can not be blank";
                this._CommonBO.ReturnValue = -1000;
                return this._CommonBO;
              }
            }
            else
            {
              this._CommonBO.CustomMessage = "Token id can not be blank";
              this._CommonBO.ReturnValue = -1000;
              return this._CommonBO;
            }
          }
          else
          {
            this._CommonBO.CustomMessage = "Device id can not be blank";
            this._CommonBO.ReturnValue = -1000;
            return this._CommonBO;
          }
        }
        else
        {
          this._CommonBO.CustomMessage = "User id can not be blank";
          this._CommonBO.ReturnValue = -1000;
          return this._CommonBO;
        }
      }
      catch (IOException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._CommonBO.Error = ex.Message;
        this._CommonBO.ReturnValue = -1000;
        this._CommonBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._CommonBO.ExceptionMessage = ex.Source;
        this._CommonBO.StackTrace = ex.StackTrace;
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
          User_ID = _DeviceIDBO.User_ID
        });
      }
      catch (FormatException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._CommonBO.Error = ex.Message;
        this._CommonBO.ReturnValue = -1000;
        this._CommonBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._CommonBO.ExceptionMessage = ex.Source;
        this._CommonBO.StackTrace = ex.StackTrace;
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
          User_ID = _DeviceIDBO.User_ID
        });
      }
      catch (SystemException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._CommonBO.Error = ex.Message;
        this._CommonBO.ReturnValue = -1000;
        this._CommonBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._CommonBO.ExceptionMessage = ex.Source;
        this._CommonBO.StackTrace = ex.StackTrace;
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
          User_ID = _DeviceIDBO.User_ID
        });
      }
      return this._CommonBO;
    }

    public CommonBO ForgetPIN(string User_ID)
    {
      try
      {
        if (!string.IsNullOrEmpty(User_ID))
        {
          if (!ConstantsBO._regexLoginID.IsMatch(User_ID))
          {
            this._CommonBO.CustomMessage = ConstantsBO.UserIDIncorrectFormate;
            this._CommonBO.ReturnValue = -1000;
            return this._CommonBO;
          }
          User_ID = AntiXss.HtmlEncode(User_ID);
          using (HostingEnvironment.Impersonate())
          {
            int num = this._LoginPINDAL.ForgetPIN(User_ID);
            if (num > 0)
            {
              this._CommonBO.CustomMessage = ConstantsBO.ForgetPINSuccess;
              this._CommonBO.ReturnValue = num;
            }
            else if (num == -1013)
            {
              this._CommonBO.Error = ConstantsBO.SQLException;
              this._CommonBO.ReturnValue = -1013;
              this._CommonBO.CustomMessage = ConstantsBO.SQLException;
            }
            else
            {
              this._CommonBO.Error = ConstantsBO.CustomExceptionMessage;
              this._CommonBO.ReturnValue = -1000;
              this._CommonBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
            }
          }
        }
        else
        {
          this._CommonBO.CustomMessage = ConstantsBO.BlankUserID;
          this._CommonBO.ReturnValue = -1000;
          return this._CommonBO;
        }
      }
      catch (IOException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._CommonBO.Error = ex.Message;
        this._CommonBO.ReturnValue = -1000;
        this._CommonBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._CommonBO.ExceptionMessage = ex.Source;
        this._CommonBO.StackTrace = ex.StackTrace;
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
          User_ID = User_ID
        });
      }
      catch (FormatException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._CommonBO.Error = ex.Message;
        this._CommonBO.ReturnValue = -1000;
        this._CommonBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._CommonBO.ExceptionMessage = ex.Source;
        this._CommonBO.StackTrace = ex.StackTrace;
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
          User_ID = User_ID
        });
      }
      catch (SystemException ex)
      {
        this._Logging.WriteLog(ex.Message.ToString());
        this._CommonBO.Error = ex.Message;
        this._CommonBO.ReturnValue = -1000;
        this._CommonBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
        this._CommonBO.ExceptionMessage = ex.Source;
        this._CommonBO.StackTrace = ex.StackTrace;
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
          User_ID = User_ID
        });
      }
      return this._CommonBO;
    }
  }
}
