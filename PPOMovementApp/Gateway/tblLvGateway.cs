using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using HRMApp.Models;
using HRMApp.Models.ViewModels;

namespace HRMApp.Gateway
{
    public class tblLvGateway:Gateway
    {
        public int Save(tblLv tblLv)
        {
            try
            {
                Query = "INSERT INTO tblLvApp VALUES(@empID,@lvDt,@apFrmDt,@apToDt,@apDay,@lType,@lRes,@issBy,@issFrmDt,@issToDt,@issday,@issRem,@inDt)";

                Command = new SqlCommand(Query, Connection);

                Command.Parameters.AddWithValue("@empID", tblLv.EmpID);
                Command.Parameters.AddWithValue("@lvDt", tblLv.LvDt);
                Command.Parameters.AddWithValue("@apFrmDt", tblLv.ApFrmDt);
                Command.Parameters.AddWithValue("@apToDt", tblLv.ApToDt);
                Command.Parameters.AddWithValue("@apDay", tblLv.ApDay);
                Command.Parameters.AddWithValue("@lType", tblLv.LType);
                Command.Parameters.AddWithValue("@lRes", tblLv.LRes);
                Command.Parameters.AddWithValue("@issBy", tblLv.IssBy);
                Command.Parameters.AddWithValue("@issFrmDt", tblLv.IssFrmDt);
                Command.Parameters.AddWithValue("@issToDt", tblLv.IssToDt);
                Command.Parameters.AddWithValue("@issday", tblLv.Issday);
                Command.Parameters.AddWithValue("@issRem", tblLv.IssRem);
                Command.Parameters.AddWithValue("@inDt", tblLv.InDt);

                ConnectionOpen();
                int rowAffected = Command.ExecuteNonQuery();
                ConnectionClose();
                return rowAffected;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Save tblLv");
            }
            finally
            {
                ConnectionClose();
            }
        }

        public int ProcLeaveBalance(string empID, DateTime fromDate, DateTime toDate,string description)
        {
            try
            {
                string logInId = System.Web.HttpContext.Current.Session["LogInId"].ToString();

                Query = "EXEC ProcLvTtl @empID,@fromDate,@toDate,@description,@UserID";

                Command = new SqlCommand(Query, Connection);

                Command.Parameters.AddWithValue("@empID", empID);
                Command.Parameters.AddWithValue("@fromDate", fromDate.ToString("dd-MMM-yyyy"));
                Command.Parameters.AddWithValue("@toDate", fromDate.ToString("dd-MMM-yyyy"));
                Command.Parameters.AddWithValue("@description", description);
                Command.Parameters.AddWithValue("@UserID", logInId);
                
                Command.CommandTimeout = 900;

                ConnectionOpen();
                int rowAffected = Command.ExecuteNonQuery();
                ConnectionClose();
                return rowAffected;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Proces");
            }
            finally
            {
                ConnectionClose();
            }
        }

        public int Edit(tblLv tblLv)
        {
            try
            {
                Query = "UPDATE tblLv SET EmpID=@empID, LvDt=@lvDt, ApFrmDt=@apFrmDt, ApToDt=@apToDt, ApDay=@apDay, LType=@lType, LRes=@lRes, IssBy=@issBy, IssFrmDt=@issFrmDt, IssToDt=@issToDt, Issday=@issday, IssRem=@issRem, InDt=@inDt WHERE ID=@iD";

                Command = new SqlCommand(Query, Connection);

                Command.Parameters.AddWithValue("@iD", tblLv.ID);
                Command.Parameters.AddWithValue("@empID", tblLv.EmpID);
                Command.Parameters.AddWithValue("@lvDt", tblLv.LvDt);
                Command.Parameters.AddWithValue("@apFrmDt", tblLv.ApFrmDt);
                Command.Parameters.AddWithValue("@apToDt", tblLv.ApToDt);
                Command.Parameters.AddWithValue("@apDay", tblLv.ApDay);
                Command.Parameters.AddWithValue("@lType", tblLv.LType);
                Command.Parameters.AddWithValue("@lRes", tblLv.LRes);
                Command.Parameters.AddWithValue("@issBy", tblLv.IssBy);
                Command.Parameters.AddWithValue("@issFrmDt", tblLv.IssFrmDt);
                Command.Parameters.AddWithValue("@issToDt", tblLv.IssToDt);
                Command.Parameters.AddWithValue("@issday", tblLv.Issday);
                Command.Parameters.AddWithValue("@issRem", tblLv.IssRem);
                Command.Parameters.AddWithValue("@inDt", tblLv.InDt);

                ConnectionOpen();
                int rowAffected = Command.ExecuteNonQuery();
                ConnectionClose();
                return rowAffected;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Edit tblLv");
            }
            finally
            {
                if (Connection.State == ConnectionState.Open)
                {
                    ConnectionClose();
                }
            }
        }

        public int Delete(int iD)
        {
            try
            {
                Query = "DELETE tblLv WHERE ID=@iD";

                Command = new SqlCommand(Query, Connection);

                Command.Parameters.AddWithValue("@iD", iD);

                ConnectionOpen();
                int rowAffected = Command.ExecuteNonQuery();
                ConnectionClose();
                return rowAffected;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Delete tblLv");
            }
            finally
            {
                if (Connection.State == ConnectionState.Open)
                {
                    ConnectionClose();
                }
            }
        }

        public tblLv GettblLvById(int iD)
        {
            try
            {
                Query = "SELECT * FROM tblLv WHERE ID=@iD";

                Command = new SqlCommand(Query, Connection);
                ConnectionOpen();
                Reader = Command.ExecuteReader();

                tblLv tblLv = new tblLv();

                while (Reader.Read())
                {
                    tblLv.ID = (decimal)Reader["ID"];
                    tblLv.EmpID = Reader["EmpID"].ToString();
                    tblLv.LvDt = (DateTime)Reader["LvDt"];
                    tblLv.ApFrmDt = (DateTime)Reader["ApFrmDt"];
                    tblLv.ApToDt = (DateTime)Reader["ApToDt"];
                    tblLv.ApDay = (decimal)Reader["ApDay"];
                    tblLv.LType = Reader["LType"].ToString();
                    tblLv.LRes = Reader["LRes"].ToString();
                    tblLv.IssBy = Reader["IssBy"].ToString();
                    tblLv.IssFrmDt = (DateTime)Reader["IssFrmDt"];
                    tblLv.IssToDt = (DateTime)Reader["IssToDt"];
                    tblLv.Issday = (decimal)Reader["Issday"];
                    tblLv.IssRem = Reader["IssRem"].ToString();
                    tblLv.InDt = (DateTime)Reader["InDt"];
                }

                Reader.Close();
                ConnectionClose();
                return tblLv;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get tblLv");
            }
            finally
            {
                if (Connection.State == ConnectionState.Open)
                {
                    ConnectionClose();
                }
            }
        }

        public List<tblLv> GetAllLeaveByEmpId(string empId)
        {
            try
            {
                Query = "SELECT * FROM tblLv WHERE Year('"+ DateTime.Today.ToString("dd-MMM-yyyy") + "')=Year(ApFrmDt) and EmpID=@empID ORDER BY ApFrmDt DESC";

                Command = new SqlCommand(Query, Connection);
                Command.Parameters.AddWithValue("@empID", empId);
                ConnectionOpen();
                Reader = Command.ExecuteReader();

                List<tblLv> tblLvList = new List<tblLv>();

                while (Reader.Read())
                {
                    tblLv tblLv = new tblLv();

                    tblLv.ID = (decimal)Reader["ID"];
                    tblLv.EmpID = Reader["EmpID"].ToString();
                    tblLv.LvDt = (DateTime)Reader["LvDt"];
                    tblLv.ApFrmDt = (DateTime)Reader["ApFrmDt"];
                    tblLv.ApToDt = (DateTime)Reader["ApToDt"];
                    tblLv.ApDay = (decimal)Reader["ApDay"];
                    tblLv.LType = Reader["LType"].ToString();
                    tblLv.LRes = Reader["LRes"].ToString();
                    tblLv.IssBy = Reader["IssBy"].ToString();
                    tblLv.IssFrmDt = (DateTime)Reader["IssFrmDt"];
                    tblLv.IssToDt = (DateTime)Reader["IssToDt"];
                    tblLv.Issday = (decimal)Reader["Issday"];
                    tblLv.IssRem = Reader["IssRem"].ToString();
                    tblLv.InDt = (DateTime)Reader["InDt"];

                    tblLvList.Add(tblLv);
                }
                Reader.Close();
                ConnectionClose();
                return tblLvList;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get tblLv List");
            }
            finally
            {
                if (Connection.State == ConnectionState.Open)
                {
                    ConnectionClose();
                }
            }
        }

        public LeaveBalance GetLeaveBalanceById(string empID)
        {
            string logInId = System.Web.HttpContext.Current.Session["LogInId"].ToString();

            try
            {

                Query = "SELECT * FROM tblLvTtl WHERE EmpID=@empID AND UserID=@UserID";

                Command = new SqlCommand(Query, Connection);
                Command.Parameters.AddWithValue("@empID", empID);
                Command.Parameters.AddWithValue("@UserID", logInId );
                Connection.Open();
                Reader = Command.ExecuteReader();

                LeaveBalance leaveBalance= new LeaveBalance();

                while (Reader.Read())
                {
                    leaveBalance.EmpID = Reader["EmpID"].ToString();
                    leaveBalance.CL = (decimal)Reader["CL"];
                    leaveBalance.SL = (decimal)Reader["SL"];
                    leaveBalance.EL = (decimal)Reader["EL"];
                    leaveBalance.ML = (decimal)Reader["ML"];
                    leaveBalance.LWP = (decimal)Reader["LWP"];
                    leaveBalance.OL = (decimal)Reader["OL"];
                    leaveBalance.CLE = (decimal)Reader["CLE"];
                    leaveBalance.SLE = (decimal)Reader["SLE"];
                    leaveBalance.ELE = (decimal)Reader["ELE"];
                    leaveBalance.MLE = (decimal)Reader["MLE"];
                    leaveBalance.LWPE = (decimal)Reader["LWPE"];
                    leaveBalance.OLE = (decimal)Reader["OLE"];
                    leaveBalance.CLB = (decimal)Reader["CLB"];
                    leaveBalance.SLB = (decimal)Reader["SLB"];
                    leaveBalance.ELB = (decimal)Reader["ELB"];
                    leaveBalance.MLB = (decimal)Reader["MLB"];
                    leaveBalance.LWPB = (decimal)Reader["LWPB"];
                    leaveBalance.OLB = (decimal)Reader["OLB"];
                }

                Reader.Close();
                Connection.Close();
                return leaveBalance;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get tblLvTtl");
            }
            finally
            {
                if (Connection.State == ConnectionState.Open)
                {
                    Connection.Close();
                }
            }
        }

        public List<VwLv> GetAllLeaveApp(string condition="")
        {
            try
            {
                Query = "SELECT * FROM VwLvApp " + condition + " ORDER BY Dept,Sect,SN";

                Command = new SqlCommand(Query, Connection);
                Connection.Open();
                Reader = Command.ExecuteReader();

                List<VwLv> vwLvList = new List<VwLv>();

                while (Reader.Read())
                {
                    VwLv vwLv = new VwLv();

                    vwLv.ID = (decimal)Reader["ID"];
                    vwLv.EmpID = Reader["EmpID"].ToString();
                    vwLv.LvDt = (DateTime)Reader["LvDt"];
                    vwLv.ApFrmDt = (DateTime)Reader["ApFrmDt"];
                    vwLv.ApToDt = (DateTime)Reader["ApToDt"];
                    vwLv.ApDay = (decimal)Reader["ApDay"];
                    vwLv.LType = Reader["LType"].ToString();
                    vwLv.LRes = Reader["LRes"].ToString();
                    vwLv.IssBy = Reader["IssBy"].ToString();
                    vwLv.IssFrmDt = (DateTime)Reader["IssFrmDt"];
                    vwLv.IssToDt = (DateTime)Reader["IssToDt"];
                    vwLv.Issday = (decimal)Reader["Issday"];
                    vwLv.IssRem = Reader["IssRem"].ToString();
                    vwLv.InDt = (DateTime)Reader["InDt"];
                    vwLv.EmpName = Reader["EmpName"].ToString();
                    vwLv.Desig = Reader["Desig"].ToString();
                    vwLv.CompName = Reader["CompName"].ToString();
                    vwLv.Dept = Reader["Dept"].ToString();
                    vwLv.Sect = Reader["Sect"].ToString();
                    vwLv.Flr = Reader["Flr"].ToString();
                    vwLv.SalSect = Reader["SalSect"].ToString();
                    vwLv.Line = Reader["Line"].ToString();
                    vwLv.SftName = Reader["SftName"].ToString();
                    vwLv.Sex = Reader["Sex"].ToString();
                    vwLv.Rlg = Reader["Rlg"].ToString();
                    vwLv.MobNo = Reader["MobNo"].ToString();
                    vwLv.EmgCont = Reader["EmgCont"].ToString();
                    vwLv.Mail = Reader["Mail"].ToString();
                    vwLv.BNa = (string)Reader["BNa"];
                    vwLv.PreAdd = (string)Reader["PreAdd"];
                    vwLv.ParAdd = (string)Reader["ParAdd"];
                    vwLv.ParAddB = (string)Reader["ParAddB"];
                    vwLv.PreAddB = (string)Reader["PreAddB"];
                    vwLv.MSts = Reader["MSts"].ToString();
                    vwLv.JoinDt = (DateTime)Reader["JoinDt"];
                    vwLv.RlsYN = Reader["RlsYN"].ToString();
                    vwLv.RlsDt = (DateTime)Reader["RlsDt"];
                    vwLv.Salary = (decimal)Reader["Salary"];
                    vwLv.Basic = (decimal)Reader["Basic"];
                    vwLv.OTYN = Reader["OTYN"].ToString();
                    vwLv.ConfYN = Reader["ConfYN"].ToString();
                    vwLv.ConfDt = (DateTime)Reader["ConfDt"];
                    vwLv.TransYN = Reader["TransYN"].ToString();
                    vwLv.PaySrc = Reader["PaySrc"].ToString();
                    vwLv.Act = Reader["Act"].ToString();
                    vwLv.CardID = Reader["CardID"].ToString();
                    vwLv.Grade = Reader["Grade"].ToString();
                    vwLv.SN = (decimal)Reader["SN"];
                    vwLv.EmpType = Reader["EmpType"].ToString();
                    vwLv.AppType = Reader["AppType"].ToString();
                    vwLv.SalB = (decimal)Reader["SalB"];
                    vwLv.JDB = (DateTime)Reader["JDB"];
                    vwLv.DesigB = Reader["DesigB"].ToString();
                    vwLv.BShow = Reader["BShow"].ToString();
                    vwLv.BGMEAID = Reader["BGMEAID"].ToString();
                    vwLv.DOB = (DateTime)Reader["DOB"];
                    vwLv.Blood = Reader["Blood"].ToString();
                    vwLv.NID = Reader["NID"].ToString();
                    vwLv.LunYN = Reader["LunYN"].ToString();
                    vwLv.PFYN = Reader["PFYN"].ToString();
                    vwLv.TaxYN = Reader["TaxYN"].ToString();
                    vwLv.BAccNo = Reader["BAccNo"].ToString();
                    vwLv.BankNa = Reader["BankNa"].ToString();
                    vwLv.IssuerName = Reader["IssuerName"].ToString();

                    vwLvList.Add(vwLv);
                }
                Reader.Close();
                Connection.Close();
                return vwLvList;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get VwLv List");
            }
            finally
            {
                if (Connection.State == ConnectionState.Open)
                {
                    Connection.Close();
                }
            }
        }

        public int ApproveLeave(string selected)
        {
            try
            {
                //'"+ Session["LogInId"].ToString() + "'
                Query = "INSERT INTO tblLv SELECT EmpID,LvDt,ApFrmDt,ApToDt,ApDay,LType,LRes,'" + (string)HttpContext.Current.Session["LogInId"].ToString() + "',IssFrmDt,IssToDt,ApDay,'Approved',InDt FROM tblLvApp WHERE ID IN (" + selected + ")";

                Command = new SqlCommand(Query, Connection);

                ConnectionOpen();
                int rowAffected = Command.ExecuteNonQuery();
                ConnectionClose();

                Query = "UPDATE tblLvApp Set IssRem='Approved' WHERE ID IN (" + selected + ")";
                Command = new SqlCommand(Query, Connection);

                ConnectionOpen();
                rowAffected = Command.ExecuteNonQuery();
                ConnectionClose();
                return rowAffected;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Save tblLv");
            }
            finally
            {
                ConnectionClose();
            }
        }

        public int GetNewAppCount()
        {
            try
            {
                Query = "SELECT ISNULL(COUNT(ID),0) AS Total FROM tblLvApp WHERE IssRem NOT LIKE '%Approve%'";

                Command = new SqlCommand(Query, Connection);

                ConnectionOpen();
                Reader = Command.ExecuteReader();

                int total = 0;

                while (Reader.Read())
                {
                    total = (int)Reader["Total"];
                }

                ReaderClose();
                ConnectionClose();
                return total;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Count New Application");
            }
            finally
            {
                ConnectionClose();
            }
        }

    }
}