// Decompiled with JetBrains decompiler
// Type: iExpense.Models.UserProfileBO
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

namespace iExpense.Models
{
  public class UserProfileBO : CommonBO
  {
    public int ID { get; set; }

    public string User_ID { get; set; }

    public string EmployeeName { get; set; }

    public string First_Name { get; set; }

    public string Designation { get; set; }

    public string Email { get; set; }

    public string Gender { get; set; }

    public string Register_Mobile_No { get; set; }

    public string AccountStatus { get; set; }

    public string Is_Notification { get; set; }

    public string Is_Email { get; set; }

    public bool Is_UserValid { get; set; }

    public bool Is_User_Expired { get; set; }

    public bool Is_Register { get; set; }

    public bool Is_PinVerified { get; set; }

    public bool Is_UserExist { get; set; }

    public string DeviceID { get; set; }

    public string API_KEY { get; set; }

    public int P_EMP_NUMBER { get; set; }

    public string P_EMP_NAME { get; set; }

    public string P_MANAGER_NAME { get; set; }

    public string P_JOB_NAME { get; set; }

    public string P_STATUS { get; set; }

    public string P_ERROR_MSG { get; set; }

    public string P_EMPLOYEE_ID { get; set; }

    public string FirstName { get; set; }

    public string MiddleName { get; set; }

    public string LastName { get; set; }

    public string FULL_NAME { get; set; }
  }
}
