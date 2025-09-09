using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FIM.Models
{
    public class UserProfileBO : CommonBO
    {
        public int ID { get; set; }
        public string User_ID { get; set; }
        public string EmployeeName { get; set; }
        public string Designation { get; set; }
        public string Email { get; set; }
        public string Gender { get; set; }
        public string Register_Mobile_No { get; set; }
        public string AccountStatus { get; set; }

        public bool Is_Notification { get; set; }
        public bool Is_Email { get; set; }
        public bool Is_UserValid { get; set; }
        public bool Is_User_Expired { get; set; }

        public string DeviceID { get; set; }



    }
}
