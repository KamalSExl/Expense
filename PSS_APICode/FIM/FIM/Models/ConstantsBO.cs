using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace FIM.Models
{
    public class ConstantsBO
    {
        public static string IsAlowVender = "IsAlowVender";
        // Register User
        public static string AllreadyExistMess = "Username already exist";
        //public static string UpdateProfileSucs = "Profile updated successfully";
        //public static string UserRegisterSuccess = "User registered successfully.";
        public static string UserIDIncorrectFormate = "Invalid Login ID";
        public static string UserIDNotFound = "Invalid Login ID";
        public static string UserIDDisabled = "Your account is disabled";
        public static string UserIDLocked = "Your account is locked";
        public static string UserIDExpired = "Your account is expired";
        public static string PasswordExpired = "Your Password is expired";
        public static string Access_Denied = "Access Denied";
        public static string InvalidUserIdPassMess = "Invalid Password";
        //invite
        public static string SuccessMessage = "Successfully";
        public static string MobileRegisterSuccess = "Your mobile number is successfully registered";
        public static string CustomExceptionMessage = "Some error has been occurred";

        public static string FeedbackAddedSuccess = "Feedback has been added successfully";

        //public static Regex _regexText = new Regex("^[a-zA-Z0-9_@.-!%+={}|';<>*/]*$");
        //Regex objAlphaPattern = new Regex(@"^[a-zA-Z0-9_@.-]*$");


        public enum SuccessCode
        {

            Success = 2000
        }

        public enum CustomErrorCode
        {
            Exception = -1000,
            AllreadyExist = -1001,
            InvalidUserIdPass = -1002,
            UserIDIncorrectFormate = -1003,
            UpdateProfileSucs = -1004,
            DisabledUserID = -1005,
            AccountLocked = -1005,
            AccountExpired = -1006,
            AccessDenied = -1007,
            UserIDNotFound = -1008,
            PasswordExpired = -1009,
            //  SQLError = 1002
        }
    }
}