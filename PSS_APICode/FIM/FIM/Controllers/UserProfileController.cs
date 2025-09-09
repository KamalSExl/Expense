using FIM.APIServiceBAL;
using FIM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace FIM.Controllers
{
    public class UserProfileController : ApiController
    {
        private ValidateUserBAL _ValidateUser;
        public UserProfileController()
        {
            this._ValidateUser = new ValidateUserBAL();
        }

        //[HttpGet]
        [Route("api/{controller}/{action}/")]
        [HttpPost]
        [ActionName("UserLogin")]
        public UserProfileBO UserLogin(string userName, string Password)
        {
            return _ValidateUser.IsValidUser(userName, Password);
        }

        [HttpPost]
        public UserProfileBO UserDetials(string userName)
        {
            return _ValidateUser.UserDetials(userName);
        }

        //[HttpGet]
        [Route("api/{controller}/{action}/")]
        [HttpPost]
        [ActionName("GetAccountStatus")]
        public UserProfileBO GetAccountStatus(string User_ID)
        {
            return _ValidateUser.GetAccountStatus(User_ID);
        }

        [HttpGet]
        //[Route("api/{controller}/{action}/")]
        //[HttpPost]
        [ActionName("CheckOTPRegistration")]
        public UserProfileBO CheckOTPRegistration(string User_ID)
        {
            return _ValidateUser.CheckOTPRegistration(User_ID);
        }

        //[HttpGet]
        [Route("api/{controller}/{action}/")]
        [HttpPost]
        [ActionName("SetMobileNo")]
        public UserProfileBO SetMobileNo(string User_ID, string Password, string Register_Mobile_No)
        {
            return _ValidateUser.SetMobileNo(User_ID, Password, Register_Mobile_No);
        }
    }
}
