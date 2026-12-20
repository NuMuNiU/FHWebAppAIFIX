using System;
using System.Collections.Generic;
using HRMApp.Gateway;
using HRMApp.Models;

namespace HRMApp.Manager
{
    public class LogInUserManager
    {
        LogInUserGateway logInUserGateway;

        public LogInUserManager()
        {
            logInUserGateway = new LogInUserGateway();
        }

        public Alert SaveUser(LogInUser logInUser)
        {
            logInUser.LogInPassword = "123";

            int rowAffected = logInUserGateway.SaveUser(logInUser);

            if (rowAffected > 0)
            {
                return new Alert("success", "Saved");
            }
            return new Alert("warning", "Not Saved");
        }

        public Alert LogIn(LogInUser logInUser)
        {
            if (logInUserGateway.LogInIdCheck(logInUser.LogInId) == false)
            {
                return new Alert("warning", "User Not Found");

            }

            if (logInUserGateway.PasswordCheck(logInUser) == false)
            {
                return new Alert("warning", "Wrong Password");
            }
            return new Alert("success", "Log In Success");
        }

        public LogInUser UserInformation(LogInUser logInUser)
        {
            return logInUserGateway.UserInformation(logInUser);
        }

        public Alert Save(LogInUser logInUser)
        {
            try
            {
                if(logInUserGateway.IsExistLogInId(logInUser.LogInId))
                {
                    return new Alert("warning", "Login Id already exist");
                }

                logInUser.LogInPassword = "123";
                logInUser.Email = "";
                int rowAffected = logInUserGateway.Save(logInUser);
                if (rowAffected > 0)
                {
                    return new Alert("success", "Saved");
                }
                return new Alert("warning", "Not Saved");
            }
            catch (Exception exception)
            {
                return new Alert("danger", "Save Failed");
                throw;
            }
        }

        public Alert ChangePassword(LogInUser logInUser)
        {
            try
            {
                if (logInUserGateway.PasswordCheckForChange(logInUser) == false)
                {
                    return new Alert("warning", "Old Password Is Wrong");
                }

                int rowAffected = logInUserGateway.ChangePassword(logInUser);
                if (rowAffected > 0)
                {
                    return new Alert("success", "Password Changed");
                }
                return new Alert("warning", "Password Not Changed");
            }
            catch (Exception exception)
            {
                return new Alert("danger", "Password Changed Failed");
                throw;
            }
        }

        public Alert ResetPassword(string logInId)
        {
            try
            {
                int rowAffected = logInUserGateway.ResetPassword(logInId);
                if (rowAffected > 0)
                {
                    return new Alert("success", "Password Reseted");
                }
                return new Alert("warning", "Password Not Reseted");
            }
            catch (Exception exception)
            {
                return new Alert("danger", "Password Reset Failed");
                throw;
            }
        }
        public Alert Edit(LogInUser logInUser)
        {
            try
            {
                logInUser.Email = "";
                int rowAffected = logInUserGateway.Edit(logInUser);
                if (rowAffected > 0)
                {
                    return new Alert("success", "Updated");
                }
                return new Alert("warning", "Not Updated");
            }
            catch (Exception exception)
            {
                return new Alert("danger", "Update Failed");
                throw;
            }
        }

        public Alert Delete(int userId)
        {
            try
            {
                int rowAffected = logInUserGateway.Delete(userId);
                if (rowAffected > 0)
                {
                    return new Alert("success", "Deleted");
                }
                return new Alert("warning", "Not Deleted");
            }
            catch (Exception exception)
            {
                return new Alert("danger", "Delete Failed");
                throw;
            }
        }

        public List<LogInUser> GetAllLogInUser()
        {
            return logInUserGateway.GetAllLogInUser();
        }

        public LogInUser GetLogInUserById(int userId)
        {
            return logInUserGateway.GetLogInUserById(userId);
        }

    }
}