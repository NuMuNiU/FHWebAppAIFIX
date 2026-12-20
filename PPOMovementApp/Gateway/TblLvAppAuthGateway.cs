using DevExpress.Xpo.DB.Helpers;
using DevExpress.XtraRichEdit.Model;
using HRMApp.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace HRMApp.Gateway
{
    public class TblLvAppAuthGateway:Gateway
    {
        public Alert Save(TblLvAppAuth tblLvAppAuth, string existCondition = "")
        {
            try
            {
                if (existCondition != "")
                {
                    if (IsExist(existCondition) == true)
                    {
                        return new Alert("warning", "The record is already exist");
                    }
                }

                Query = "INSERT INTO TblLvAppAuth (Dept,IssBy,AppBy,Rem) VALUES(@dept,@issBy,@appBy,@rem)";

                Command = new SqlCommand(Query, Connection);

                Command.Parameters.AddWithValue("@id", tblLvAppAuth.Id);
                Command.Parameters.AddWithValue("@dept", tblLvAppAuth.Dept);
                Command.Parameters.AddWithValue("@issBy", tblLvAppAuth.IssBy);
                Command.Parameters.AddWithValue("@appBy", tblLvAppAuth.AppBy);
                Command.Parameters.AddWithValue("@rem", tblLvAppAuth.Rem);

                ConnectionOpen();
                int rowAffected = Command.ExecuteNonQuery();
                ConnectionClose();

                if (rowAffected > 0)
                {
                    return new Alert("success", "Saved");
                }
                return new Alert("warning", "Not Saved");
            }
            catch (Exception exception)
            {
                return new Alert("danger", "Failed To Save\n" + exception.Message);
            }
            finally
            {
                ConnectionClose();
            }
        }

        public Alert Edit(TblLvAppAuth tblLvAppAuth, string condition = "")
        {
            try
            {
                if (condition == "")
                {
                    Query = "UPDATE TblLvAppAuth SET Dept=@dept,IssBy=@issBy,AppBy=@appBy,Rem=@rem WHERE Id = @id";
                }
                else
                {
                    Query = "UPDATE TblLvAppAuth SET Dept=@dept,IssBy=@issBy,AppBy=@appBy,Rem=@rem WHERE " + condition;
                }

                Command = new SqlCommand(Query, Connection);

                Command.Parameters.AddWithValue("@id", tblLvAppAuth.Id);
                Command.Parameters.AddWithValue("@dept", tblLvAppAuth.Dept);
                Command.Parameters.AddWithValue("@issBy", tblLvAppAuth.IssBy);
                Command.Parameters.AddWithValue("@appBy", tblLvAppAuth.AppBy);
                Command.Parameters.AddWithValue("@rem", tblLvAppAuth.Rem);

                ConnectionOpen();
                int rowAffected = Command.ExecuteNonQuery();
                ConnectionClose();

                if (rowAffected > 0)
                {
                    return new Alert("success", "Updated");
                }
                return new Alert("warning", "Not Updated");
            }
            catch (Exception exception)
            {
                return new Alert("danger", "Failed To Updated\n" + exception.Message);
            }
            finally
            {
                ConnectionClose();
            }
        }

        public Alert Delete(decimal id, string condition = "")
        {
            try
            {
                if (condition == "")
                {
                    Query = "DELETE TblLvAppAuth WHERE Id = @id";
                }
                else
                {
                    Query = "DELETE TblLvAppAuth WHERE " + condition;
                }

                Command = new SqlCommand(Query, Connection);

                Command.Parameters.AddWithValue("@id", id);

                ConnectionOpen();
                int rowAffected = Command.ExecuteNonQuery();
                ConnectionClose();

                if (rowAffected > 0)
                {
                    return new Alert("success", "Deleted");
                }
                return new Alert("warning", "Not Deleted");
            }
            catch (Exception exception)
            {
                return new Alert("danger", "Failed To Delete\n" + exception.Message);
            }
            finally
            {
                ConnectionClose();
            }
        }

        public bool IsExist(string condition = "")
        {
            try
            {
                if (condition == "")
                {
                    Query = "SELECT 1 FROM TblLvAppAuth";
                }
                else
                {
                    Query = "SELECT 1 FROM TblLvAppAuth WHERE " + condition;
                }

                Command = new SqlCommand(Query, Connection);

                ConnectionOpen();
                Reader = Command.ExecuteReader();
                bool exist = Reader.HasRows;
                Reader.Close();
                ConnectionClose();
                return exist;
            }
            catch (Exception exception)
            {
                throw new Exception(exception.Message);
            }
            finally
            {
                ConnectionClose();
            }
        }

        public TblLvAppAuth GetTblLvAppAuth(decimal id, string condition = "")
        {
            try
            {
                if (condition == "")
                {
                    Query = "SELECT * FROM TblLvAppAuth WHERE Id = @id";
                }
                else
                {
                    Query = "SELECT * FROM TblLvAppAuth WHERE " + condition;
                }

                Command = new SqlCommand(Query, Connection);
                Command.Parameters.AddWithValue("@id", id);
                ConnectionOpen();
                Reader = Command.ExecuteReader();

                TblLvAppAuth tblLvAppAuth = new TblLvAppAuth();
                while (Reader.Read())
                {
                    tblLvAppAuth.Id = (decimal)Reader["Id"];
                    tblLvAppAuth.Dept = Reader["Dept"].ToString();
                    tblLvAppAuth.IssBy = Reader["IssBy"].ToString();
                    tblLvAppAuth.AppBy = Reader["AppBy"].ToString();
                    tblLvAppAuth.Rem = Reader["Rem"].ToString();
                }
                Reader.Close();
                ConnectionClose();
                return tblLvAppAuth;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get TblLvAppAuth\n" + exception.Message);
            }
            finally
            {
                ConnectionClose();
            }
        }

        public List<TblLvAppAuth> GetTblLvAppAuthList(string condition = "")
        {
            try
            {
                if (condition == "")
                {
                    Query = "SELECT * FROM TblLvAppAuth";
                }
                else
                {
                    Query = "SELECT * FROM TblLvAppAuth WHERE " + condition;
                }

                Command = new SqlCommand(Query, Connection);

                ConnectionOpen();
                Reader = Command.ExecuteReader();

                List<TblLvAppAuth> tblLvAppAuthList = new List<TblLvAppAuth>();
                while (Reader.Read())
                {
                    TblLvAppAuth tblLvAppAuth = new TblLvAppAuth();

                    tblLvAppAuth.Id = (decimal)Reader["Id"];
                    tblLvAppAuth.Dept = Reader["Dept"].ToString();
                    tblLvAppAuth.IssBy = Reader["IssBy"].ToString();
                    tblLvAppAuth.AppBy = Reader["AppBy"].ToString();
                    tblLvAppAuth.Rem = Reader["Rem"].ToString();

                    tblLvAppAuthList.Add(tblLvAppAuth);
                }
                Reader.Close();
                ConnectionClose();
                return tblLvAppAuthList;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get TblLvAppAuth List \n" + exception.Message);
            }
            finally
            {
                ConnectionClose();
            }
        }

        public List<TblLvAppAuth> GetTblLvAppAuthListMinCol(string columns, string condition = "")
        {
            try
            {
                if (condition == "")
                {
                    Query = "SELECT " + columns + " FROM TblLvAppAuth";
                }
                else
                {
                    Query = "SELECT " + columns + " FROM TblLvAppAuth WHERE " + condition;
                }

                Command = new SqlCommand(Query, Connection);

                ConnectionOpen();
                Reader = Command.ExecuteReader();

                List<TblLvAppAuth> tblLvAppAuthList = new List<TblLvAppAuth>();
                while (Reader.Read())
                {
                    TblLvAppAuth tblLvAppAuth = new TblLvAppAuth();

                    SkipOnError(() => tblLvAppAuth.Id = (decimal)Reader["Id"]);
                    SkipOnError(() => tblLvAppAuth.Dept = Reader["Dept"].ToString());
                    SkipOnError(() => tblLvAppAuth.IssBy = Reader["IssBy"].ToString());
                    SkipOnError(() => tblLvAppAuth.AppBy = Reader["AppBy"].ToString());
                    SkipOnError(() => tblLvAppAuth.Rem = Reader["Rem"].ToString());

                    tblLvAppAuthList.Add(tblLvAppAuth);
                }
                Reader.Close();
                ConnectionClose();
                return tblLvAppAuthList;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get TblLvAppAuth List \n" + exception.Message);
            }
            finally
            {
                ConnectionClose();
            }
        }

        private void SkipOnError(Action action)
        {
            try
            {
                action();
            }
            catch
            {
            }
        }
    }
}