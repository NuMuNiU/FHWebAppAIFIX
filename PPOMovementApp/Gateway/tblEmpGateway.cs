using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using HRMApp.Models;

namespace HRMApp.Gateway
{
    public class tblEmpGateway : Gateway
    {

        public tblEmp GettblEmpById(string empID)
        {
            try
            {
                Query = "SELECT * FROM tblEmp WHERE EmpID=@empID";

                Command = new SqlCommand(Query, Connection);
                Command.Parameters.AddWithValue("@empID", empID);
                Connection.Open();
                Reader = Command.ExecuteReader();

                tblEmp tblEmp = new tblEmp();

                while (Reader.Read())
                {
                    tblEmp.EmpID = Reader["EmpID"].ToString();
                    tblEmp.EmpName = Reader["EmpName"].ToString();
                    tblEmp.Desig = Reader["Desig"].ToString();
                    tblEmp.CompName = Reader["CompName"].ToString();
                    tblEmp.Dept = Reader["Sect"].ToString();
                    tblEmp.Sect = Reader["Sect"].ToString();
                    tblEmp.Flr = Reader["Flr"].ToString();
                    tblEmp.Line = Reader["Line"].ToString();
                    tblEmp.SalSect = Reader["SalSect"].ToString();
                    tblEmp.SftName = Reader["SftName"].ToString();
                    tblEmp.Sex = Reader["Sex"].ToString();
                    tblEmp.DOB = (DateTime)Reader["DOB"];
                    tblEmp.Rlg = Reader["Rlg"].ToString();
                    tblEmp.Blood = Reader["Blood"].ToString();
                    tblEmp.MobNo = Reader["MobNo"].ToString();
                    tblEmp.EmgCont = Reader["EmgCont"].ToString();
                    tblEmp.Mail = Reader["Mail"].ToString();
                    tblEmp.BNa = (string)Reader["BNa"];
                    tblEmp.FNa = (string)Reader["FNa"];
                    tblEmp.MNa = (string)Reader["MNa"];
                    tblEmp.SNa = (string)Reader["SNa"];
                    tblEmp.FNaB = (string)Reader["FNaB"];
                    tblEmp.MNaB = (string)Reader["MNaB"];
                    tblEmp.SNaB = (string)Reader["SNaB"];
                    tblEmp.ParAdd = (string)Reader["ParAdd"];
                    tblEmp.PreAdd = (string)Reader["PreAdd"];
                    tblEmp.ParAddB = (string)Reader["ParAddB"];
                    tblEmp.PreAddB = (string)Reader["PreAddB"];
                    tblEmp.MSts = Reader["MSts"].ToString();
                    tblEmp.NID = Reader["NID"].ToString();
                    tblEmp.BCNo = Reader["BCNo"].ToString();
                    tblEmp.PPNo = Reader["PPNo"].ToString();
                    tblEmp.DLNo = Reader["DLNo"].ToString();
                    tblEmp.BodySign = Reader["BodySign"].ToString();
                    tblEmp.JoinDt = (DateTime)Reader["JoinDt"];
                    tblEmp.RlsYN = Reader["RlsYN"].ToString();
                    tblEmp.RlsDt = (DateTime)Reader["RlsDt"];
                    tblEmp.Salary = (decimal)Reader["Salary"];
                    tblEmp.Basic = (decimal)Reader["Basic"];
                    tblEmp.OTYN = Reader["OTYN"].ToString();
                    tblEmp.LunYN = Reader["LunYN"].ToString();
                    tblEmp.ConfYN = Reader["ConfYN"].ToString();
                    tblEmp.ConfDt = (DateTime)Reader["ConfDt"];
                    tblEmp.TransYN = Reader["TransYN"].ToString();
                    tblEmp.PaySrc = Reader["PaySrc"].ToString();
                    tblEmp.Act = Reader["Act"].ToString();
                    tblEmp.CardID = Reader["CardID"].ToString();
                    tblEmp.Grade = Reader["Grade"].ToString();
                    tblEmp.SN = (decimal)Reader["SN"];
                    tblEmp.EmpType = Reader["EmpType"].ToString();
                    tblEmp.AppType = Reader["AppType"].ToString();
                    tblEmp.HEdu = Reader["HEdu"].ToString();
                    tblEmp.PFYN = Reader["PFYN"].ToString();
                    tblEmp.TaxYN = Reader["TaxYN"].ToString();
                    tblEmp.SalB = (decimal)Reader["SalB"];
                    tblEmp.JDB = (DateTime)Reader["JDB"];
                    tblEmp.DesigB = Reader["DesigB"].ToString();
                    tblEmp.BShow = Reader["BShow"].ToString();
                    tblEmp.BankNa = Reader["BankNa"].ToString();
                    tblEmp.BAccNo = Reader["BAccNo"].ToString();
                    tblEmp.BGMEAID = Reader["BGMEAID"].ToString();
                }

                Reader.Close();
                Connection.Close();
                return tblEmp;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get tblEmp");
            }
            finally
            {
                if (Connection.State == ConnectionState.Open)
                {
                    Connection.Close();
                }
            }
        }

        public List<tblEmp> GetAlltblEmp(string condition="")
        {
            try
            {
                Query = "SELECT * FROM tblEmp "+ condition +" ORDER BY Dept,Sect,SN";

                Command = new SqlCommand(Query, Connection);
                Connection.Open();
                Reader = Command.ExecuteReader();

                List<tblEmp> tblEmpList = new List<tblEmp>();

                while (Reader.Read())
                {
                    tblEmp tblEmp = new tblEmp();

                    tblEmp.EmpID = Reader["EmpID"].ToString();
                    tblEmp.EmpName = Reader["EmpName"].ToString();
                    tblEmp.Desig = Reader["Desig"].ToString();
                    tblEmp.CompName = Reader["CompName"].ToString();
                    tblEmp.Dept = Reader["Dept"].ToString();
                    tblEmp.Sect = Reader["Sect"].ToString();
                    tblEmp.Flr = Reader["Flr"].ToString();
                    tblEmp.Line = Reader["Line"].ToString();
                    tblEmp.SalSect = Reader["SalSect"].ToString();
                    tblEmp.SftName = Reader["SftName"].ToString();
                    tblEmp.Sex = Reader["Sex"].ToString();
                    tblEmp.DOB = (DateTime)Reader["DOB"];
                    tblEmp.Rlg = Reader["Rlg"].ToString();
                    tblEmp.Blood = Reader["Blood"].ToString();
                    tblEmp.MobNo = Reader["MobNo"].ToString();
                    tblEmp.EmgCont = Reader["EmgCont"].ToString();
                    tblEmp.Mail = Reader["Mail"].ToString();
                    tblEmp.BNa = (string)Reader["BNa"];
                    tblEmp.FNa = (string)Reader["FNa"];
                    tblEmp.MNa = (string)Reader["MNa"];
                    tblEmp.SNa = (string)Reader["SNa"];
                    tblEmp.FNaB = (string)Reader["FNaB"];
                    tblEmp.MNaB = (string)Reader["MNaB"];
                    tblEmp.SNaB = (string)Reader["SNaB"];
                    tblEmp.ParAdd = (string)Reader["ParAdd"];
                    tblEmp.PreAdd = (string)Reader["PreAdd"];
                    tblEmp.ParAddB = (string)Reader["ParAddB"];
                    tblEmp.PreAddB = (string)Reader["PreAddB"];
                    tblEmp.MSts = Reader["MSts"].ToString();
                    tblEmp.NID = Reader["NID"].ToString();
                    tblEmp.BCNo = Reader["BCNo"].ToString();
                    tblEmp.PPNo = Reader["PPNo"].ToString();
                    tblEmp.DLNo = Reader["DLNo"].ToString();
                    tblEmp.BodySign = Reader["BodySign"].ToString();
                    tblEmp.JoinDt = (DateTime)Reader["JoinDt"];
                    tblEmp.RlsYN = Reader["RlsYN"].ToString();
                    tblEmp.RlsDt = (DateTime)Reader["RlsDt"];
                    tblEmp.Salary = (decimal)Reader["Salary"];
                    tblEmp.Basic = (decimal)Reader["Basic"];
                    tblEmp.OTYN = Reader["OTYN"].ToString();
                    tblEmp.LunYN = Reader["LunYN"].ToString();
                    tblEmp.ConfYN = Reader["ConfYN"].ToString();
                    tblEmp.ConfDt = (DateTime)Reader["ConfDt"];
                    tblEmp.TransYN = Reader["TransYN"].ToString();
                    tblEmp.PaySrc = Reader["PaySrc"].ToString();
                    tblEmp.Act = Reader["Act"].ToString();
                    tblEmp.CardID = Reader["CardID"].ToString();
                    tblEmp.Grade = Reader["Grade"].ToString();
                    tblEmp.SN = (decimal)Reader["SN"];
                    tblEmp.EmpType = Reader["EmpType"].ToString();
                    tblEmp.AppType = Reader["AppType"].ToString();
                    tblEmp.HEdu = Reader["HEdu"].ToString();
                    tblEmp.PFYN = Reader["PFYN"].ToString();
                    tblEmp.TaxYN = Reader["TaxYN"].ToString();
                    tblEmp.SalB = (decimal)Reader["SalB"];
                    tblEmp.JDB = (DateTime)Reader["JDB"];
                    tblEmp.DesigB = Reader["DesigB"].ToString();
                    tblEmp.BShow = Reader["BShow"].ToString();
                    tblEmp.BankNa = Reader["BankNa"].ToString();
                    tblEmp.BAccNo = Reader["BAccNo"].ToString();
                    tblEmp.BGMEAID = Reader["BGMEAID"].ToString();

                    tblEmpList.Add(tblEmp);
                }
                Reader.Close();
                Connection.Close();
                return tblEmpList;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get tblEmp List");
            }
            finally
            {
                if (Connection.State == ConnectionState.Open)
                {
                    Connection.Close();
                }
            }
        }

        public int EmpToUser(string selected)
        {
            Query = "INSERT INTO LogInUser SELECT EmpID,'123',EmpName,'User',Mail from tblEmp WHERE EmpID IN ("+ selected +")";
            Command = new SqlCommand(Query, Connection);
            Connection.Open();
            int rowAffected = Command.ExecuteNonQuery();
            Connection.Close();
            return rowAffected;
        }

        public List<tblEmp> GetEmpListBySect(string sect)
        {
            try
            {
                Query = "SELECT EmpID, EmpName, Sect FROM tblEmp WHERE Act='Y' AND Sect=@sect ORDER BY SN";

                Command = new SqlCommand(Query, Connection);
                Command.Parameters.AddWithValue("@sect", sect ?? "");
                Connection.Open();
                Reader = Command.ExecuteReader();

                List<tblEmp> list = new List<tblEmp>();
                while (Reader.Read())
                {
                    list.Add(new tblEmp
                    {
                        EmpID = Reader["EmpID"].ToString(),
                        EmpName = Reader["EmpName"].ToString(),
                        Sect = Reader["Sect"].ToString()
                    });
                }

                Reader.Close();
                Connection.Close();
                return list;
            }
            catch (Exception)
            {
                throw new Exception("Failed To Get tblEmp List By Section");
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