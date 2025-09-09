using FIM.Models;
//using Microsoft.Security.Application;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Hosting;
using System.Web.Http;

namespace FIM.APIServiceBAL
{
    public class ValidateUserBAL
    {
        private UserProfileBO _UserProfileBO;
        Regex _regexLoginID = new Regex("^[a-zA-Z0-9_]*$");
        Regex _regexText = new Regex("^[a-zA-Z0-9 \\-!@#$%()_+{}:|?,\r\n.'\"/+]*$"); //a-zA-Z0-9 \\\-~!@#$%^*()_+{}:|""?`;',./[\]]+
        string Token = ConfigurationSettings.AppSettings["Token"].ToString();
        public ValidateUserBAL()
        {
            this._UserProfileBO = new UserProfileBO();
        }

        public UserProfileBO UserDetials(string User)
        {
            User = User.Trim();
            try
            {
                if (!string.IsNullOrEmpty(User))
                {
                    if (!_regexLoginID.IsMatch(User))
                    {
                        _UserProfileBO.CustomMessage = "Username is not in correct format";
                        _UserProfileBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.Exception;
                        return _UserProfileBO;
                    }
                }
                else
                {
                    _UserProfileBO.CustomMessage = "Username can not be blank";
                    _UserProfileBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.Exception;
                    return _UserProfileBO;
                }


                using (HostingEnvironment.Impersonate())
                {
                    using (var context = new PrincipalContext(ContextType.Domain, "corp.exlservice.com", "DC=corp,DC=exlservice,DC=com"))
                    {

                        UserPrincipal user = UserPrincipal.FindByIdentity(context, User);
                        if (user != null)
                        {
                            DirectoryEntry directoryEntry = user.GetUnderlyingObject() as DirectoryEntry;
                            try
                            {
                                if (directoryEntry != null)
                                {
                                    _UserProfileBO.Is_UserValid = true;
                                    string sUserDisplayName = CommonBAL.GetColumValue(directoryEntry.Properties["name"].Value);
                                    string sMail = CommonBAL.GetColumValue(directoryEntry.Properties["mail"].Value);
                                    string sMobile = CommonBAL.GetColumValue(directoryEntry.Properties["mobile"].Value);
                                    string sStreetAddress = CommonBAL.GetColumValue(directoryEntry.Properties["streetAddress"].Value);
                                    string sLocation = CommonBAL.GetColumValue(directoryEntry.Properties["l"].Value);

                                    _UserProfileBO.EmployeeName = sUserDisplayName;
                                    _UserProfileBO.User_ID = User;
                                    _UserProfileBO.Email = sMail;
                                    _UserProfileBO.Register_Mobile_No = sMobile;
                                }
                                else
                                {
                                    _UserProfileBO.CustomMessage = "Username is not found";
                                    _UserProfileBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.Exception;
                                    return _UserProfileBO;
                                }

                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.Message);
                            }
                            finally
                            {
                                if (directoryEntry != null)
                                    directoryEntry.Dispose();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _UserProfileBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.Exception;
                _UserProfileBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
                _UserProfileBO.Error = ex.Message;
                _UserProfileBO.ExceptionMessage = ex.Source;
                _UserProfileBO.StackTrace = ex.StackTrace;
            }
            return _UserProfileBO;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="User"></param>
        /// <param name="Password"></param>
        /// <returns></returns>
        public UserProfileBO IsValidUser(string User, string Password)
        {
            User = User.Trim();
            try
            {
                if (!string.IsNullOrEmpty(User))
                {
                    if (!_regexLoginID.IsMatch(User))
                    {
                        _UserProfileBO.CustomMessage = "Username is not in correct format";
                        _UserProfileBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.Exception;
                        return _UserProfileBO;
                    }
                }
                else
                {
                    _UserProfileBO.CustomMessage = "Username can not be blank";
                    _UserProfileBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.Exception;
                    return _UserProfileBO;
                }
                using (HostingEnvironment.Impersonate())
                {
                    using (var context = new PrincipalContext(ContextType.Domain, "corp.exlservice.com", "DC=corp,DC=exlservice,DC=com"))
                    {
                        //  _UserProfileBO.DeviceID = DeviceID;
                        UserPrincipal user = UserPrincipal.FindByIdentity(context, User);
                        if (user != null)
                        {
                            string IsAllowVender = ConfigurationSettings.AppSettings[ConstantsBO.IsAlowVender].ToString();
                            DateTime AdAcountExpireTime = Convert.ToDateTime("1/1/0001 12:00:00 AM");
                            DateTime AccountExpirationDate = Convert.ToDateTime(user.AccountExpirationDate);
                            DateTime AccountLockoutTime = Convert.ToDateTime(user.AccountLockoutTime);
                            bool IsAccountLockedOut = user.IsAccountLockedOut();

                            bool IsEnabled = Convert.ToBoolean(user.Enabled);
                            if (IsEnabled)
                            {
                                if (!IsAccountLockedOut)
                                {
                                    DirectoryEntry directoryEntry = user.GetUnderlyingObject() as DirectoryEntry;
                                    DirectoryEntry directoryEntry1 = new DirectoryEntry();
                                    DirectorySearcher adSearch = new DirectorySearcher(directoryEntry1);
                                    try
                                    {
                                        if (AdAcountExpireTime == AccountExpirationDate ? true : AccountExpirationDate > DateTime.Now)
                                        {
                                            if (directoryEntry != null)
                                            {
                                                string sUserDisplayName = CommonBAL.GetColumValue(directoryEntry.Properties["name"].Value);
                                                string sMail = CommonBAL.GetColumValue(directoryEntry.Properties["mail"].Value);
                                                string sMobile = CommonBAL.GetColumValue(directoryEntry.Properties["mobile"].Value);
                                                string sStreetAddress = CommonBAL.GetColumValue(directoryEntry.Properties["streetAddress"].Value);
                                                string sLocation = CommonBAL.GetColumValue(directoryEntry.Properties["l"].Value);
                                                string EmployeeType = CommonBAL.GetColumValue(directoryEntry.Properties["EmployeeType"].Value);

                                                //SearchResultCollection results1;
                                                SearchResult results;
                                                string filter = "maxPwdAge=*";
                                                adSearch.Filter = filter;
                                                adSearch.PropertiesToLoad.Add("maxPwdAge");
                                                long daysLeft = 0;
                                                results = adSearch.FindOne();
                                                long maxDays = 0;
                                                if (results != null)
                                                {
                                                    Int64 maxPwdAge = (Int64)results.Properties["maxPwdAge"][0];
                                                    maxDays = maxPwdAge / -864000000000;
                                                }
                                                adSearch.Filter = "(&(ObjectClass=user)(sAMAccountName=" + User + "))";
                                                adSearch.PropertiesToLoad.Add("pwdLastSet");
                                                SearchResultCollection sResult = adSearch.FindAll();
                                                if (sResult.Count >= 1)
                                                {
                                                    var lastChanged = sResult[0].Properties["pwdLastSet"][0];
                                                    DateTime lstchng = DateTime.FromFileTime((long)lastChanged);
                                                    daysLeft = maxDays - DateTime.Today.Date.Subtract(lstchng.Date).Days;
                                                }
                                                if (daysLeft > 0)
                                                {
                                                    if ((_regexLoginID.IsMatch(User)) && context.ValidateCredentials(User, Password))
                                                    {
                                                        if (EmployeeType.ToLower() == "employee" || (EmployeeType.ToLower() == "vendor" && IsAllowVender.ToLower() == "yes"))
                                                        {
                                                            _UserProfileBO.ReturnValue = (int)ConstantsBO.SuccessCode.Success;
                                                            _UserProfileBO.EmployeeName = sUserDisplayName;
                                                            _UserProfileBO.User_ID = User;
                                                            _UserProfileBO.Email = sMail;
                                                            _UserProfileBO.Register_Mobile_No = sMobile;
                                                            _UserProfileBO.Is_UserValid = true;
                                                        }
                                                        else
                                                        {
                                                            _UserProfileBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.AccessDenied;
                                                            _UserProfileBO.CustomMessage = ConstantsBO.Access_Denied;
                                                            _UserProfileBO.Is_UserValid = false;
                                                            return _UserProfileBO;
                                                        }
                                                    }
                                                    else
                                                    {
                                                        _UserProfileBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.InvalidUserIdPass;
                                                        _UserProfileBO.CustomMessage = ConstantsBO.InvalidUserIdPassMess;
                                                        _UserProfileBO.Is_UserValid = false;
                                                        return _UserProfileBO;
                                                    }
                                                }
                                                else
                                                {
                                                    _UserProfileBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.PasswordExpired;
                                                    _UserProfileBO.CustomMessage = ConstantsBO.PasswordExpired;
                                                    _UserProfileBO.Is_UserValid = false;
                                                    return _UserProfileBO;
                                                }
                                            }
                                            else
                                            {
                                                _UserProfileBO.CustomMessage = "Username can not be blank";
                                                _UserProfileBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.Exception;
                                                return _UserProfileBO;
                                            }
                                        }
                                        else
                                        {
                                            _UserProfileBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.AccountExpired;
                                            _UserProfileBO.CustomMessage = ConstantsBO.UserIDExpired;
                                            _UserProfileBO.Is_UserValid = false;
                                            return _UserProfileBO;
                                        }
                                        //  bool IsAccountLockedOut = user.;


                                    }
                                    catch (Exception ex)
                                    {
                                        _UserProfileBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.Exception;
                                        _UserProfileBO.Error = ex.Message;
                                        _UserProfileBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
                                        _UserProfileBO.ExceptionMessage = ex.Source;
                                        _UserProfileBO.StackTrace = ex.StackTrace;
                                    }
                                    finally
                                    {
                                        if (directoryEntry != null)
                                            directoryEntry = null;
                                        if (directoryEntry1 != null)
                                            directoryEntry1 = null;
                                        if (adSearch != null)
                                            adSearch = null;
                                    }
                                }
                                else
                                {
                                    _UserProfileBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.AccountLocked;
                                    _UserProfileBO.CustomMessage = ConstantsBO.UserIDLocked;
                                    _UserProfileBO.Is_UserValid = false;
                                    return _UserProfileBO;
                                }

                            }
                            else
                            {
                                _UserProfileBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.DisabledUserID;
                                _UserProfileBO.CustomMessage = ConstantsBO.UserIDDisabled;
                                _UserProfileBO.Is_UserValid = false;
                                return _UserProfileBO;
                            }
                        }
                        else
                        {
                            _UserProfileBO.CustomMessage = ConstantsBO.InvalidUserIdPassMess;
                            _UserProfileBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.Exception;
                            _UserProfileBO.Is_UserValid = false;
                            return _UserProfileBO;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _UserProfileBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.Exception;
                _UserProfileBO.Error = ex.Message;
                _UserProfileBO.ExceptionMessage = ex.Source;
                _UserProfileBO.StackTrace = ex.StackTrace;
            }
            return _UserProfileBO;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="User_ID"></param>
        /// <returns></returns>
        public UserProfileBO GetAccountStatus(string User_ID)
        {
            // IncidentBO _IncidentBO = new IncidentBO();
            string sAccountStatus = string.Empty;
            try
            {
                using (HostingEnvironment.Impersonate())
                {
                    PSS_Service.Service1SoapClient _PSS_Service = new PSS_Service.Service1SoapClient();


                    if (!string.IsNullOrEmpty(User_ID))
                    {
                        if (!_regexText.IsMatch(User_ID))
                        {
                            _UserProfileBO.CustomMessage = ConstantsBO.UserIDIncorrectFormate;//"Invalid Username(LAN ID)";
                            _UserProfileBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.Exception;
                            return _UserProfileBO;
                            //var resp = new HttpResponseMessage(HttpStatusCode.BadRequest)
                            //{
                            //    Content = new StringContent(string.Format("No record found")),
                            //    ReasonPhrase = "No record found"
                            //};
                            //resp.CreateResponse(HttpStatusCode.Forbidden, "Bad API Key");
                            // throw new HttpResponseException(resp);
                        }
                        else
                        {
                            //Disabled - 1000
                            //Locked   - 1001

                            //UserNotFound -1003
                            //Expired  - 1004

                            //Active – 1002
                            //UnLocked - 1002

                            _UserProfileBO.AccountStatus = _PSS_Service.getAccountStatus(User_ID, Token);
                            if (Convert.ToInt32(_UserProfileBO.AccountStatus) == 1000)
                            {
                                _UserProfileBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.DisabledUserID;
                                _UserProfileBO.CustomMessage = ConstantsBO.UserIDDisabled;
                                _UserProfileBO.Is_UserValid = false;
                                return _UserProfileBO;
                            }
                            else if (Convert.ToInt32(_UserProfileBO.AccountStatus) == 1001)
                            {
                                //_UserProfileBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.AccountLocked;
                                _UserProfileBO.ReturnValue = (int)ConstantsBO.SuccessCode.Success;
                                _UserProfileBO.CustomMessage = ConstantsBO.UserIDLocked;
                                _UserProfileBO.Is_UserValid = false;
                                return _UserProfileBO;
                            }
                            else if (Convert.ToInt32(_UserProfileBO.AccountStatus) == 1003)
                            {
                                _UserProfileBO.ExceptionMessage = ConstantsBO.UserIDNotFound;
                                _UserProfileBO.CustomMessage = ConstantsBO.UserIDNotFound;
                                //_UserProfileBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.UserIDNotFound;
                                _UserProfileBO.Is_UserValid = false;
                                return _UserProfileBO;
                            }
                            else if (Convert.ToInt32(_UserProfileBO.AccountStatus) == 1004)
                            {
                                _UserProfileBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.AccountExpired;
                                _UserProfileBO.CustomMessage = ConstantsBO.UserIDExpired;
                                _UserProfileBO.Is_UserValid = false;
                                return _UserProfileBO;

                            }
                            else if (Convert.ToInt32(_UserProfileBO.AccountStatus) == 1002)
                            {
                                _UserProfileBO.CustomMessage = ConstantsBO.SuccessMessage;
                                _UserProfileBO.ReturnValue = (int)ConstantsBO.SuccessCode.Success;
                                _UserProfileBO.Is_UserValid = true;
                            }
                            //objIncidentBO.Requested_For_Login_ID = AntiXss.HtmlEncode(objIncidentBO.Requested_For_Login_ID);
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                _UserProfileBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.Exception;
                _UserProfileBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
                _UserProfileBO.Error = ex.Message;
                _UserProfileBO.ExceptionMessage = ex.Source;
                _UserProfileBO.StackTrace = ex.StackTrace;
            }
            return _UserProfileBO;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="User_ID"></param>
        /// <returns></returns>
        public UserProfileBO CheckOTPRegistration(string User_ID)
        {
            // IncidentBO _IncidentBO = new IncidentBO();
            string sAccountStatus = string.Empty;
            try
            {
                using (HostingEnvironment.Impersonate())
                {
                    PSS_Service.Service1SoapClient _PSS_Service = new PSS_Service.Service1SoapClient();


                    if (!string.IsNullOrEmpty(User_ID))
                    {
                        if (!_regexText.IsMatch(User_ID))
                        {
                            _UserProfileBO.CustomMessage = "Username is not in correct format";
                            _UserProfileBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.Exception;
                            return _UserProfileBO;
                            //var resp = new HttpResponseMessage(HttpStatusCode.BadRequest)
                            //{
                            //    Content = new StringContent(string.Format("No record found")),
                            //    ReasonPhrase = "No record found"
                            //};
                            //resp.CreateResponse(HttpStatusCode.Forbidden, "Bad API Key");
                            // throw new HttpResponseException(resp);
                        }
                        else
                        {

                            PSS_Service.ArrayOfString arrMobile = new PSS_Service.ArrayOfString();
                            arrMobile = _PSS_Service.checkOTPRegistration(User_ID, Token);
                            _UserProfileBO.EmployeeName = arrMobile[0];
                            _UserProfileBO.Register_Mobile_No = arrMobile[1];
                            _UserProfileBO.CustomMessage = ConstantsBO.SuccessMessage;
                            _UserProfileBO.ReturnValue = (int)ConstantsBO.SuccessCode.Success;
                            //objIncidentBO.Requested_For_Login_ID = AntiXss.HtmlEncode(objIncidentBO.Requested_For_Login_ID);
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                _UserProfileBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.Exception;
                _UserProfileBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
                _UserProfileBO.Error = ex.Message;
                _UserProfileBO.ExceptionMessage = ex.Source;
                _UserProfileBO.StackTrace = ex.StackTrace;
            }
            return _UserProfileBO;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="User_ID"></param>
        /// <returns></returns>
        public UserProfileBO SetMobileNo(string User_ID, string Password, string Register_Mobile_No)
        {
            // IncidentBO _IncidentBO = new IncidentBO();
            string sAccountStatus = string.Empty;
            try
            {
                using (HostingEnvironment.Impersonate())
                {
                    PSS_Service.Service1SoapClient _PSS_Service = new PSS_Service.Service1SoapClient();


                    if (!string.IsNullOrEmpty(User_ID))
                    {
                        if (!_regexText.IsMatch(User_ID))
                        {
                            _UserProfileBO.CustomMessage = "Username is not in correct format";
                            _UserProfileBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.Exception;
                            return _UserProfileBO;
                            //var resp = new HttpResponseMessage(HttpStatusCode.BadRequest)
                            //{
                            //    Content = new StringContent(string.Format("No record found")),
                            //    ReasonPhrase = "No record found"
                            //};
                            //resp.CreateResponse(HttpStatusCode.Forbidden, "Bad API Key");
                            // throw new HttpResponseException(resp);
                        }
                        else
                        {
                            _UserProfileBO.Register_Mobile_No = _PSS_Service.setMobileNo(User_ID, Password, Register_Mobile_No, Token);
                            if (Register_Mobile_No == Register_Mobile_No)
                            {
                                _UserProfileBO.CustomMessage = ConstantsBO.MobileRegisterSuccess;
                                _UserProfileBO.ReturnValue = (int)ConstantsBO.SuccessCode.Success;
                            }
                            else
                            {
                                _UserProfileBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.Exception;
                                _UserProfileBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
                            }

                            //objIncidentBO.Requested_For_Login_ID = AntiXss.HtmlEncode(objIncidentBO.Requested_For_Login_ID);
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                _UserProfileBO.ReturnValue = (int)ConstantsBO.CustomErrorCode.Exception;
                _UserProfileBO.CustomMessage = ConstantsBO.CustomExceptionMessage;
                _UserProfileBO.Error = ex.Message;
                _UserProfileBO.ExceptionMessage = ex.Source;
                _UserProfileBO.StackTrace = ex.StackTrace;
            }
            return _UserProfileBO;
        }
    }
}