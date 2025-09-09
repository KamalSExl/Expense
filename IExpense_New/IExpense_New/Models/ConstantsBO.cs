// Decompiled with JetBrains decompiler
// Type: iExpense.Models.ConstantsBO
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using System.Text.RegularExpressions;

namespace iExpense.Models
{
  public class ConstantsBO
  {
    public const string InvalidParams = " Something went wrong, invalid input params";
    public const string VersionUpgradeMsg = "Please update to the latest version of iExpense app";
    public static string ConnectioniExpnse = nameof (ConnectioniExpnse);
    public static string APIKey = nameof (APIKey);
    public static string IsAlowVender = nameof (IsAlowVender);
    public static string AllreadyExistMess = "Username already exist";
    public static string UpdateProfileSucs = "Profile has been updated successfully";
    public static string UserRegisterSuccess = "You have registered successfully";
    public static string UserIDIncorrectFormate = "Invalid User Id";
    public static string Incorrect_P_REPORT_NUMBER = "Invalid report number";
    public static string Blank_P_REPORT_NUMBER = "Report number can not be blank";
    public static string Incorrect_P_PROJECT_NUMBER = "Invalid project number";
    public static string Blank_P_PROJECT_NUMBER = "Project number can not be blank";
    public static string UserIDNotFound = "Invalid User Id/Password";
    public static string UserIDDisabled = "Your account is disabled";
    public static string UserIDLocked = "Your account is locked";
    public static string UserIDExpired = "Your account is expired";
    public static string ExpiredPwd = "Your Password is expired";
    public static string Access_Denied = "Access Denied";
    public static string InvalidUserIdPassMess = "Invalid Password";
    public static string NoItemsFound = "No Items found";
    public static string BlankUserID = "User ID can not be blank";
    public static string SuccessMessage = "Successfully";
    public static string MobileRegisterSuccess = "Your mobile number is successfully registered";
    public static string CustomExceptionMessage = "Some error has been occurred";
    public static string ExpenseReportSave = "Expense report saved successfully";
    public static string ReportNumberIncorrectFormate = "Invalid report number";
    public static string FeedbackAddedSuccess = "Feedback has been added successfully";
    public static Regex _regexLoginID = new Regex("^[a-zA-Z0-9_]*$");
    public static Regex _regexLatLog = new Regex("^[0-9_.\\-+]*$");
    public static Regex _regexiExpenseInput = new Regex("^[a-zA-Z0-9 \\-_+,./+&():]*$");
    public static string DeviceIDUpdateSuccess = "Device id has updated successfully";
    public static string InvalidUserIdPINMess = "Invalid mPIN";
    public static string BlankPINMess = "mPIN can not be blank";
    public static string SetPINSuccess = "mPIN set successfully";
    public static string ForgetPINSuccess = "Forget mPIN successfully";
    public static string SQLException = "Something went wrong";

    public enum ReturnSQLCode
    {
      SQLException = -1013, // 0xFFFFFC0B
      SQLError = -1006, // 0xFFFFFC12
      UpdateProfileSucs = -1004, // 0xFFFFFC14
      AllreadyExist = -1001, // 0xFFFFFC17
    }

    public enum SuccessCode
    {
      Success = 2000, // 0x000007D0
      PINLoginSuccess = 5000, // 0x00001388
      SQLSuccess = 5001, // 0x00001389
      SetPINSuccess = 5002, // 0x0000138A
    }

    public enum CustomErrorCode
    {
      NoItemsFound = -1011, // 0xFFFFFC0D
      InvalidUserIdPIN = -1010, // 0xFFFFFC0E
      ExpiredPwd = -1009, // 0xFFFFFC0F
      UserIDNotFound = -1008, // 0xFFFFFC10
      AccessDenied = -1007, // 0xFFFFFC11
      AccountExpired = -1006, // 0xFFFFFC12
      AccountLocked = -1005, // 0xFFFFFC13
      DisabledUserID = -1005, // 0xFFFFFC13
      UserIDIncorrectFormate = -1003, // 0xFFFFFC15
      InvalidUserIdPass = -1002, // 0xFFFFFC16
      Exception = -1000, // 0xFFFFFC18
    }
  }
}
