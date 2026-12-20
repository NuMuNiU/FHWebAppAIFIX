using HRMApp.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace HRMApp.Gateway
{
    public class CompanyGateway:Gateway 
    {
        public Alert Save(Company company, string existCondition = "")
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

                Query = "INSERT INTO Company (GroupId,CompName,RegName,Address,Alias,CompCode,DBN,Server,UserCode,Password,Mail,Remarks) VALUES(@groupId,@compName,@regName,@address,@alias,@compCode,@dBN,@server,@userCode,@password,@mail,@remarks)";

                Command = new SqlCommand(Query, Connection);

                Command.Parameters.AddWithValue("@compId", company.CompId);
                Command.Parameters.AddWithValue("@groupId", company.GroupId);
                Command.Parameters.AddWithValue("@compName", company.CompName);
                Command.Parameters.AddWithValue("@regName", company.RegName);
                Command.Parameters.AddWithValue("@address", company.Address);
                Command.Parameters.AddWithValue("@alias", company.Alias);
                Command.Parameters.AddWithValue("@compCode", company.CompCode);
                Command.Parameters.AddWithValue("@dBN", company.DBN);
                Command.Parameters.AddWithValue("@server", company.Server);
                Command.Parameters.AddWithValue("@userCode", company.UserCode);
                Command.Parameters.AddWithValue("@password", company.Password);
                Command.Parameters.AddWithValue("@mail", company.Mail);
                Command.Parameters.AddWithValue("@remarks", company.Remarks);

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

        public Alert Edit(Company company, string condition = "")
        {
            try
            {
                if (condition == "")
                {
                    Query = "UPDATE Company SET GroupId=@groupId,CompName=@compName,RegName=@regName,Address=@address,Alias=@alias,CompCode=@compCode,DBN=@dBN,Server=@server,UserCode=@userCode,Password=@password,Mail=@mail,Remarks=@remarks WHERE CompId = @compId";
                }
                else
                {
                    Query = "UPDATE Company SET GroupId=@groupId,CompName=@compName,RegName=@regName,Address=@address,Alias=@alias,CompCode=@compCode,DBN=@dBN,Server=@server,UserCode=@userCode,Password=@password,Mail=@mail,Remarks=@remarks WHERE " + condition;
                }

                Command = new SqlCommand(Query, Connection);

                Command.Parameters.AddWithValue("@compId", company.CompId);
                Command.Parameters.AddWithValue("@groupId", company.GroupId);
                Command.Parameters.AddWithValue("@compName", company.CompName);
                Command.Parameters.AddWithValue("@regName", company.RegName);
                Command.Parameters.AddWithValue("@address", company.Address);
                Command.Parameters.AddWithValue("@alias", company.Alias);
                Command.Parameters.AddWithValue("@compCode", company.CompCode);
                Command.Parameters.AddWithValue("@dBN", company.DBN);
                Command.Parameters.AddWithValue("@server", company.Server);
                Command.Parameters.AddWithValue("@userCode", company.UserCode);
                Command.Parameters.AddWithValue("@password", company.Password);
                Command.Parameters.AddWithValue("@mail", company.Mail);
                Command.Parameters.AddWithValue("@remarks", company.Remarks);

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

        public Alert Delete(int compId, string condition = "")
        {
            try
            {
                if (condition == "")
                {
                    Query = "DELETE Company WHERE CompId = @compId";
                }
                else
                {
                    Query = "DELETE Company WHERE " + condition;
                }

                Command = new SqlCommand(Query, Connection);

                Command.Parameters.AddWithValue("@compId", compId);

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
                    Query = "SELECT 1 FROM Company";
                }
                else
                {
                    Query = "SELECT 1 FROM Company WHERE " + condition;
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

        public Company GetCompany(int compId, string condition = "")
        {
            try
            {
                if (condition == "")
                {
                    Query = "SELECT * FROM Company WHERE CompId = @compId";
                }
                else
                {
                    Query = "SELECT * FROM Company WHERE " + condition;
                }

                Command = new SqlCommand(Query, Connection);
                Command.Parameters.AddWithValue("@compId", compId);
                ConnectionOpen();
                Reader = Command.ExecuteReader();

                Company company = new Company();
                while (Reader.Read())
                {
                    company.CompId = (int)Reader["CompId"];
                    company.GroupId = (int)Reader["GroupId"];
                    company.CompName = Reader["CompName"].ToString();
                    company.RegName = Reader["RegName"].ToString();
                    company.Address = Reader["Address"].ToString();
                    company.Alias = Reader["Alias"].ToString();
                    company.CompCode = Reader["CompCode"].ToString();
                    company.DBN = Reader["DBN"].ToString();
                    company.Server = Reader["Server"].ToString();
                    company.UserCode = Reader["UserCode"].ToString();
                    company.Password = Reader["Password"].ToString();
                    company.Mail = Reader["Mail"].ToString();
                    company.Remarks = Reader["Remarks"].ToString();
                }
                Reader.Close();
                ConnectionClose();
                return company;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get Company\n" + exception.Message);
            }
            finally
            {
                ConnectionClose();
            }
        }

        public List<Company> GetCompanyList(string condition = "")
        {
            try
            {
                if (condition == "")
                {
                    Query = "SELECT * FROM Company WHERE DBN IN ('KBIL_HO','KSPL_HO','KSL_CORPORATE')";
                }
                else
                {
                    Query = "SELECT * FROM Company WHERE " + condition;
                }

                Command = new SqlCommand(Query, Connection);

                ConnectionOpen();
                Reader = Command.ExecuteReader();

                List<Company> companyList = new List<Company>();
                while (Reader.Read())
                {
                    Company company = new Company();

                    company.CompId = (int)Reader["CompId"];
                    company.GroupId = (int)Reader["GroupId"];
                    company.CompName = Reader["CompName"].ToString();
                    company.RegName = Reader["RegName"].ToString();
                    company.Address = Reader["Address"].ToString();
                    company.Alias = Reader["Alias"].ToString();
                    company.CompCode = Reader["CompCode"].ToString();
                    company.DBN = Reader["DBN"].ToString();
                    company.Server = Reader["Server"].ToString();
                    company.UserCode = Reader["UserCode"].ToString();
                    company.Password = Reader["Password"].ToString();
                    company.Mail = Reader["Mail"].ToString();
                    company.Remarks = Reader["Remarks"].ToString();

                    companyList.Add(company);
                }
                Reader.Close();
                ConnectionClose();
                return companyList;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get Company List \n" + exception.Message);
            }
            finally
            {
                ConnectionClose();
            }
        }

        public List<Company> GetCompanyListMinCol(string columns, string condition = "")
        {
            try
            {
                if (condition == "")
                {
                    Query = "SELECT " + columns + " FROM Company";
                }
                else
                {
                    Query = "SELECT " + columns + " FROM Company WHERE " + condition;
                }

                Command = new SqlCommand(Query, Connection);

                ConnectionOpen();
                Reader = Command.ExecuteReader();

                List<Company> companyList = new List<Company>();
                while (Reader.Read())
                {
                    Company company = new Company();

                    SkipOnError(() => company.CompId = (int)Reader["CompId"]);
                    SkipOnError(() => company.GroupId = (int)Reader["GroupId"]);
                    SkipOnError(() => company.CompName = Reader["CompName"].ToString());
                    SkipOnError(() => company.RegName = Reader["RegName"].ToString());
                    SkipOnError(() => company.Address = Reader["Address"].ToString());
                    SkipOnError(() => company.Alias = Reader["Alias"].ToString());
                    SkipOnError(() => company.CompCode = Reader["CompCode"].ToString());
                    SkipOnError(() => company.DBN = Reader["DBN"].ToString());
                    SkipOnError(() => company.Server = Reader["Server"].ToString());
                    SkipOnError(() => company.UserCode = Reader["UserCode"].ToString());
                    SkipOnError(() => company.Password = Reader["Password"].ToString());
                    SkipOnError(() => company.Mail = Reader["Mail"].ToString());
                    SkipOnError(() => company.Remarks = Reader["Remarks"].ToString());

                    companyList.Add(company);
                }
                Reader.Close();
                ConnectionClose();
                return companyList;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get Company List \n" + exception.Message);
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