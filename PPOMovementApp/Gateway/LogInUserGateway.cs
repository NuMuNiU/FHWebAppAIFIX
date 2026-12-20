using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using HRMApp.Models;

namespace HRMApp.Gateway
{
    public class LogInUserGateway:Gateway
    {
        public int SaveUser(LogInUser logInUser)
        {
            Query = "INSERT INTO LogInUser VALUES(@LogInId,@LogInPassword,@UserName,@UserType)";
            Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@LogInId", logInUser.LogInId);
            Command.Parameters.AddWithValue("@LogInPassword", logInUser.LogInPassword);
            Command.Parameters.AddWithValue("@UserName", logInUser.UserName);
            Command.Parameters.AddWithValue("@UserType", logInUser.UserType);
            Connection.Open();
            int rowAffected = Command.ExecuteNonQuery();
            Connection.Close();
            return rowAffected;
        }
        public bool LogInIdCheck(string logInId)
        {
            Query = "SELECT * FROM LogInUser WHERE LogInId=@LogInId";
            Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@LogInId", logInId);

            Connection.Open();
            Reader = Command.ExecuteReader();
            bool exist = Reader.HasRows;
            Reader.Close();
            Connection.Close();
            return exist;
        }
        public bool IsExistLogInId(string logInId, int userId)
        {
            Query = "SELECT * FROM LogInUser WHERE LogInId=@LogInId AND @UserId<>@userId";
            Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@LogInId", logInId);
            Command.Parameters.AddWithValue("@userId", userId);

            Connection.Open();
            Reader = Command.ExecuteReader();
            bool exist = Reader.HasRows;
            Reader.Close();
            Connection.Close();
            return exist;
        }

        public bool IsExistLogInId(string logInId)
        {
            Query = "SELECT * FROM LogInUser WHERE LogInId=@LogInId";
            Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@LogInId", logInId);

            Connection.Open();
            Reader = Command.ExecuteReader();
            bool exist = Reader.HasRows;
            Reader.Close();
            Connection.Close();
            return exist;
        }
        public bool PasswordCheck(LogInUser logInUser)
        {
            Query = "SELECT * FROM LogInUser WHERE LogInId=@LogInId AND LogInPassword=@LogInPassword COLLATE Latin1_General_CS_AS";
            Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@LogInId", logInUser.LogInId);
            Command.Parameters.AddWithValue("@LogInPassword", logInUser.LogInPassword);
            Connection.Open();
            Reader = Command.ExecuteReader();
            bool exist = Reader.HasRows;
            Reader.Close();
            Connection.Close();
            return exist;
        }

        public bool PasswordCheckForChange(LogInUser logInUser)
        {
            Query = "SELECT * FROM LogInUser WHERE LogInId=@LogInId AND LogInPassword=@oldPassword COLLATE Latin1_General_CS_AS";
            Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@LogInId", logInUser.LogInId);
            Command.Parameters.AddWithValue("@oldPassword", logInUser.OldPassword);
            Connection.Open();
            Reader = Command.ExecuteReader();
            bool exist = Reader.HasRows;
            Reader.Close();
            Connection.Close();
            return exist;
        }

        public LogInUser UserInformation(LogInUser logInUser)
        {
            Query = "SELECT * FROM LogInUser WHERE LogInId=@LogInId AND LogInPassword=@LogInPassword COLLATE Latin1_General_CS_AS";
            Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@LogInId", logInUser.LogInId);
            Command.Parameters.AddWithValue("@LogInPassword", logInUser.LogInPassword);
            Connection.Open();
            Reader = Command.ExecuteReader();
            LogInUser aLogInUser = new LogInUser();
            while (Reader.Read())
            {
                aLogInUser.UserId = Convert.ToInt32(Reader["UserId"].ToString());
                aLogInUser.LogInId = Reader["LogInId"].ToString();
                aLogInUser.UserName = Reader["UserName"].ToString();
                aLogInUser.UserType = Reader["UserType"].ToString();
                aLogInUser.Email = Reader["Email"].ToString();
            }
            Reader.Close();
            Connection.Close();
            return aLogInUser;
        }

        public int Save(LogInUser logInUser)
        {
            Query = "INSERT INTO LogInUser VALUES(@logInId,@logInPassword,@userName,@userType,@email)";

            Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@logInId", logInUser.LogInId);
            Command.Parameters.AddWithValue("@logInPassword", logInUser.LogInPassword);
            Command.Parameters.AddWithValue("@userName", logInUser.UserName);
            Command.Parameters.AddWithValue("@userType", logInUser.UserType);
            Command.Parameters.AddWithValue("@email", logInUser.Email);

            Connection.Open();
            int rowAffected = Command.ExecuteNonQuery();
            Connection.Close();
            return rowAffected;
        }

        public int Edit(LogInUser logInUser)
        {
            Query = "UPDATE LogInUser SET LogInId=@logInId,UserName=@userName, UserType=@userType, Email=@email WHERE UserId=@userId";

            Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@userId", logInUser.UserId);
            Command.Parameters.AddWithValue("@logInId", logInUser.LogInId);
            Command.Parameters.AddWithValue("@userName", logInUser.UserName);
            Command.Parameters.AddWithValue("@userType", logInUser.UserType);
            Command.Parameters.AddWithValue("@email", logInUser.Email);

            Connection.Open();
            int rowAffected = Command.ExecuteNonQuery();
            Connection.Close();
            return rowAffected;
        }

        public int Delete(int userId)
        {
            Query = "DELETE LogInUser WHERE UserId=@userId";

            Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@userId", userId);

            Connection.Open();
            int rowAffected = Command.ExecuteNonQuery();
            Connection.Close();
            return rowAffected;
        }

        public int ChangePassword(LogInUser logInUser)
        {
            Query = "EXEC ProcChangePassword @logInId,@logInPassword";

            Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@logInId", logInUser.LogInId);
            Command.Parameters.AddWithValue("@logInPassword", logInUser.LogInPassword);

            Connection.Open();
            int rowAffected = Command.ExecuteNonQuery();
            Connection.Close();
            return 1;

            //Query = "UPDATE LogInUser SET LogInPassword=@logInPassword WHERE UserId=@userId";

            //Command = new SqlCommand(Query, Connection);
            //Command.Parameters.AddWithValue("@userId", logInUser.UserId);
            //Command.Parameters.AddWithValue("@logInPassword", logInUser.LogInPassword);

            //Connection.Open();
            //int rowAffected = Command.ExecuteNonQuery();
            //Connection.Close();
            //return rowAffected;
        }

        public int ResetPassword(string logInId)
        {
            Query = "EXEC ProcChangePassword @logInId,@logInPassword";

            Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@logInId", logInId);
            Command.Parameters.AddWithValue("@logInPassword", "123");

            Connection.Open();
            int rowAffected = Command.ExecuteNonQuery();
            Connection.Close();
            return 1;

            //Query = "UPDATE LogInUser SET LogInPassword=@logInPassword WHERE UserId=@id";

            //Command = new SqlCommand(Query, Connection);
            //Command.Parameters.AddWithValue("@id", id);
            //Command.Parameters.AddWithValue("@logInPassword", "123");

            //Connection.Open();
            //int rowAffected = Command.ExecuteNonQuery();
            //Connection.Close();
            //return rowAffected;
        }
        public List<LogInUser> GetAllLogInUser()
        {
            try
            {
                Query = "SELECT * FROM LogInUser";

                Command = new SqlCommand(Query, Connection);
                Connection.Open();
                Reader = Command.ExecuteReader();

                List<LogInUser> logInUserList = new List<LogInUser>();

                while (Reader.Read())
                {
                    LogInUser logInUser = new LogInUser();

                    logInUser.UserId = (int)Reader["UserId"];
                    logInUser.LogInId = Reader["LogInId"].ToString();
                    logInUser.LogInPassword = Reader["LogInPassword"].ToString();
                    logInUser.UserName = Reader["UserName"].ToString();
                    logInUser.UserType = Reader["UserType"].ToString();
                    logInUser.Email = Reader["Email"].ToString();

                    logInUserList.Add(logInUser);
                }
                Reader.Close();
                Connection.Close();
                return logInUserList;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get LogInUser List");
            }
            finally
            {
                if (Connection.State == ConnectionState.Open)
                {
                    Connection.Close();
                }
            }
        }
        public LogInUser GetLogInUserById(int userId)
        {
            try
            {
                Query = "SELECT * FROM LogInUser WHERE UserId=@userId";

                Command = new SqlCommand(Query, Connection);
                Connection.Open();
                Reader = Command.ExecuteReader();

                LogInUser logInUser = new LogInUser();

                while (Reader.Read())
                {
                    logInUser.UserId = (int)Reader["UserId"];
                    logInUser.LogInId = Reader["LogInId"].ToString();
                    logInUser.LogInPassword = Reader["LogInPassword"].ToString();
                    logInUser.UserName = Reader["UserName"].ToString();
                    logInUser.UserType = Reader["UserType"].ToString();
                    logInUser.Email = Reader["Email"].ToString();
                }

                Reader.Close();
                Connection.Close();
                return logInUser;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get LogInUser");
            }
            finally
            {
                if (Connection.State == ConnectionState.Open)
                {
                    Connection.Close();
                }
            }
        }


    }
}