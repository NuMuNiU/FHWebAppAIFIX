using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using HRMApp.Models.ViewModels;

namespace HRMApp.Gateway
{
    public class TblAttGateway:Gateway
    {
        public List<VwTempJobMin> GetJobCard(string empId,string fromDate, string toDate)
        {
            try
            {
                Query = "Truncate table tblTempStr";
                Command = new SqlCommand(Query, Connection);
                ConnectionOpen();
                Command.ExecuteNonQuery();
                ConnectionClose();

                Query = "insert into tblTempStr(EmpID) Select EmpID from tblEmp Where EmpID=@empId";
                Command = new SqlCommand(Query, Connection);
                Command.Parameters.AddWithValue("@empId", empId);
                ConnectionOpen();
                Command.ExecuteNonQuery();
                ConnectionClose();

                Query = "Exec ProcTempJob @fromDate,@toDate,@rptStr,'IND'";
                Command = new SqlCommand(Query, Connection);
                Command.Parameters.AddWithValue("@fromDate", fromDate);
                Command.Parameters.AddWithValue("@toDate", toDate);
                Command.Parameters.AddWithValue("@rptStr", "Job Card Report From : " + fromDate + " To : " + toDate);
                //Job Card Report From : 01-Jun-2017 To : 30-Jun-2017
                ConnectionOpen();
                Command.ExecuteNonQuery();
                ConnectionClose();

                Query = "SELECT * FROM VwTempJobMin WHERE EmpID=@empId AND AttDt BETWEEN @fromDate AND @toDate ORDER BY AttDt";

                Command = new SqlCommand(Query, Connection);
                Command.Parameters.AddWithValue("@empId", empId);
                Command.Parameters.AddWithValue("@fromDate", fromDate);
                Command.Parameters.AddWithValue("@toDate", toDate);

                Connection.Open();
                Reader = Command.ExecuteReader();

                List<VwTempJobMin> vwTempJobMinList = new List<VwTempJobMin>();

                while (Reader.Read())
                {
                    VwTempJobMin vwTempJobMin = new VwTempJobMin();

                    vwTempJobMin.EmpID = Reader["EmpID"].ToString();
                    vwTempJobMin.Dept = Reader["Dept"].ToString();
                    vwTempJobMin.Sect = Reader["Sect"].ToString();
                    vwTempJobMin.Desig = Reader["Desig"].ToString();
                    vwTempJobMin.AttDt = (DateTime)Reader["AttDt"];
                    vwTempJobMin.TimeIn = (DateTime)Reader["TimeIn"];
                    vwTempJobMin.TimeOut = (DateTime)Reader["TimeOut"];
                    vwTempJobMin.Late = (DateTime)Reader["Late"];
                    vwTempJobMin.SftName = Reader["SftName"].ToString();
                    vwTempJobMin.SftType = Reader["SftType"].ToString();
                    vwTempJobMin.DutyHr = (DateTime) Reader["DutyHr"];
                    vwTempJobMin.WHr = (decimal)Reader["WHr"];
                    vwTempJobMin.LHr = (decimal)Reader["LHr"];
                    vwTempJobMin.OT = (DateTime)Reader["OT"];
                    vwTempJobMin.OTHr = (decimal)Reader["OTHr"];
                    vwTempJobMin.STS = Reader["STS"].ToString();
                    vwTempJobMin.Remark = Reader["Remark"].ToString();
                    vwTempJobMin.CompName = Reader["CompName"].ToString();
                    vwTempJobMin.Line = Reader["Line"].ToString();
                    vwTempJobMin.SalSect = Reader["SalSect"].ToString();
                    //vwTempJobMin.GS = (decimal)Reader["GS"];
                    vwTempJobMin.Grade = Reader["Grade"].ToString();
                    vwTempJobMin.EmpName = Reader["EmpName"].ToString();
                    vwTempJobMin.DesigEmp = Reader["DesigEmp"].ToString();
                    vwTempJobMin.CompNameEmp = Reader["CompNameEmp"].ToString();
                    vwTempJobMin.DeptEmp = Reader["DeptEmp"].ToString();
                    vwTempJobMin.SectEmp = Reader["SectEmp"].ToString();
                    vwTempJobMin.LineEmp = Reader["LineEmp"].ToString();
                    vwTempJobMin.SalSectEmp = Reader["SalSectEmp"].ToString();
                    vwTempJobMin.SftNameEmp = Reader["SftNameEmp"].ToString();
                    vwTempJobMin.JoinDt = (DateTime)Reader["JoinDt"];
                    vwTempJobMin.RlsYN = Reader["RlsYN"].ToString();
                    vwTempJobMin.RlsDt = (DateTime)Reader["RlsDt"];
                    vwTempJobMin.Salary = (decimal)Reader["Salary"];
                    vwTempJobMin.OTYN = Reader["OTYN"].ToString();
                    vwTempJobMin.PaySrc = Reader["PaySrc"].ToString();
                    vwTempJobMin.Act = Reader["Act"].ToString();
                    vwTempJobMin.CardIDEmp = Reader["CardIDEmp"].ToString();
                    vwTempJobMin.GradeEmp = Reader["GradeEmp"].ToString();
                    vwTempJobMin.SNEmp = (decimal)Reader["SNEmp"];
                    vwTempJobMin.EmpType = Reader["EmpType"].ToString();
                    vwTempJobMin.FrmDt = (DateTime)Reader["FrmDt"];
                    vwTempJobMin.ToDt = (DateTime)Reader["ToDt"];
                    vwTempJobMin.SN = (decimal)Reader["SN"];
                    vwTempJobMin.JobStr = Reader["JobStr"].ToString();
                    vwTempJobMin.TempComp = Reader["TempComp"].ToString();
                    vwTempJobMin.TempCompAdd = Reader["TempCompAdd"].ToString();
                    vwTempJobMin.TempDept = Reader["TempDept"].ToString();
                    vwTempJobMin.TempSect = Reader["TempSect"].ToString();
                    vwTempJobMin.TempSalSect = Reader["TempSalSect"].ToString();
                    vwTempJobMin.TempDesig = Reader["TempDesig"].ToString();
                    vwTempJobMin.TempGrade = Reader["TempGrade"].ToString();
                    vwTempJobMin.TempLine = Reader["TempLine"].ToString();
                    vwTempJobMin.TempSftName = Reader["TempSftName"].ToString();
                    vwTempJobMin.ActYN = Reader["ActYN"].ToString();
                    vwTempJobMin.TempGS = (decimal)Reader["TempGS"];
                    vwTempJobMin.MD = (decimal)Reader["MD"];
                    vwTempJobMin.WHD = (decimal)Reader["WHD"];
                    vwTempJobMin.HD = (decimal)Reader["HD"];
                    vwTempJobMin.WD = (decimal)Reader["WD"];
                    vwTempJobMin.P = (decimal)Reader["P"];
                    vwTempJobMin.A = (decimal)Reader["A"];
                    vwTempJobMin.ANJ = (decimal)Reader["ANJ"];
                    vwTempJobMin.ARls = (decimal)Reader["ARls"];
                    vwTempJobMin.ATtl = (decimal)Reader["ATtl"];
                    vwTempJobMin.L = (decimal)Reader["L"];
                    vwTempJobMin.WHDPL = (decimal)Reader["WHDPL"];
                    vwTempJobMin.HDPL = (decimal)Reader["HDPL"];
                    vwTempJobMin.TtlP = (decimal)Reader["TtlP"];
                    vwTempJobMin.GTtlP = (decimal)Reader["GTtlP"];
                    vwTempJobMin.TtlLHr = (decimal)Reader["TtlLHr"];
                    vwTempJobMin.TtlLHrStr = Reader["TtlLHrStr"].ToString();
                    vwTempJobMin.TtlWHr = (decimal)Reader["TtlWHr"];
                    vwTempJobMin.TtlWHrStr = Reader["TtlWHrStr"].ToString();
                    vwTempJobMin.CL = (decimal)Reader["CL"];
                    vwTempJobMin.SL = (decimal)Reader["SL"];
                    vwTempJobMin.EL = (decimal)Reader["EL"];
                    vwTempJobMin.ML = (decimal)Reader["ML"];
                    vwTempJobMin.LWP = (decimal)Reader["LWP"];
                    vwTempJobMin.OL = (decimal)Reader["OL"];
                    vwTempJobMin.TtlLv = (decimal)Reader["TtlLv"];
                    vwTempJobMin.TempOT = (decimal)Reader["TempOT"];
                    vwTempJobMin.TempOTStr = Reader["TempOTStr"].ToString();
                    vwTempJobMin.TempTtlOTStr = Reader["TempTtlOTStr"].ToString();
                    vwTempJobMin.Rem = Reader["Rem"].ToString();
                    vwTempJobMin.TempTtlOT = (decimal)Reader["TempTtlOT"];
                    //vwTempJobMin.LunHr = (DateTime)Reader["LunHr"];

                    vwTempJobMinList.Add(vwTempJobMin);
                }
                Reader.Close();
                Connection.Close();
                return vwTempJobMinList;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get VwTempJobMin List");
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