using HRMApp.Models;
using HRMApp.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Mail;
using System.Web;

namespace HRMApp.Gateway
{
    public class TblLvAppGateway : Gateway
    {
        public Alert Save(TblLvApp tblLvApp, string existCondition = "")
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

                Query = "INSERT INTO TblLvApp (EmpID,LvDt,ApFrmDt,ApToDt,ApDay,LType,LRes,IssBy,IssFrmDt,IssToDt,Issday,IssRem,InDt,IssYN,IssDate,AppYN,AppBy,AppDate,AppRem,InputYN,InputBy,InputDate,Status) VALUES(@empID,@lvDt,@apFrmDt,@apToDt,@apDay,@lType,@lRes,@issBy,@issFrmDt,@issToDt,@issday,@issRem,@inDt,@issYN,@issDate,@appYN,@appBy,@appDate,@appRem,@inputYN,@inputBy,@inputDate,@status)";

                Command = new SqlCommand(Query, Connection);

                Command.Parameters.AddWithValue("@iD", tblLvApp.ID);
                Command.Parameters.AddWithValue("@empID", tblLvApp.EmpID);
                Command.Parameters.AddWithValue("@lvDt", tblLvApp.LvDt);
                Command.Parameters.AddWithValue("@apFrmDt", tblLvApp.ApFrmDt);
                Command.Parameters.AddWithValue("@apToDt", tblLvApp.ApToDt);
                Command.Parameters.AddWithValue("@apDay", tblLvApp.ApDay);
                Command.Parameters.AddWithValue("@lType", tblLvApp.LType);
                Command.Parameters.AddWithValue("@lRes", tblLvApp.LRes);
                Command.Parameters.AddWithValue("@issBy", tblLvApp.IssBy);
                Command.Parameters.AddWithValue("@issFrmDt", tblLvApp.IssFrmDt);
                Command.Parameters.AddWithValue("@issToDt", tblLvApp.IssToDt);
                Command.Parameters.AddWithValue("@issday", tblLvApp.Issday);
                Command.Parameters.AddWithValue("@issRem", tblLvApp.IssRem);
                Command.Parameters.AddWithValue("@inDt", tblLvApp.InDt);
                Command.Parameters.AddWithValue("@issYN", tblLvApp.IssYN);
                Command.Parameters.AddWithValue("@issDate", tblLvApp.IssDate);
                Command.Parameters.AddWithValue("@appYN", tblLvApp.AppYN);
                Command.Parameters.AddWithValue("@appBy", tblLvApp.AppBy);
                Command.Parameters.AddWithValue("@appDate", tblLvApp.AppDate);
                Command.Parameters.AddWithValue("@appRem", tblLvApp.AppRem);
                Command.Parameters.AddWithValue("@inputYN", tblLvApp.InputYN);
                Command.Parameters.AddWithValue("@inputBy", tblLvApp.InputBy);
                Command.Parameters.AddWithValue("@inputDate", tblLvApp.InputDate);
                Command.Parameters.AddWithValue("@status", tblLvApp.Status);

                ConnectionOpen();
                int rowAffected = Command.ExecuteNonQuery();
                ConnectionClose();

                if (rowAffected > 0)
                {
                    tblEmpGateway tblEmpGateway = new tblEmpGateway();
                    // Get employee details for email
                    //var empDetails = GetEmployeeDetails(tblLvApp.EmpID);
                    var empDetails = tblEmpGateway.GettblEmpById(tblLvApp.EmpID);
                    // Send email notification (don't fail the save if email fails)

                    try
                    {
                        if (tblLvApp.AppYN == "Y")
                        {
                            // Authorizer's own leave: already approved, no email needed
                        }
                        else if (tblLvApp.IssYN == "Y")
                        {
                            // Issuer's own leave: skip the issuer, notify the authorizer
                            var leaves = new List<EmailHelper.LeaveDetailsForEmail>
                            {
                                new EmailHelper.LeaveDetailsForEmail
                                {
                                    EmpID = tblLvApp.EmpID,
                                    EmpName = empDetails.EmpName,
                                    Dept = empDetails.Sect,
                                    ApFrmDt = tblLvApp.ApFrmDt,
                                    ApToDt = tblLvApp.ApToDt,
                                    ApDay = tblLvApp.ApDay,
                                    LType = tblLvApp.LType,
                                    LRes = tblLvApp.LRes,
                                    IssRem = tblLvApp.IssRem
                                }
                            };
                            EmailHelper.SendMultipleLeaveIssuedEmail(leaves, empDetails.EmpName);
                        }
                        else
                        {
                            EmailHelper.SendLeaveApplicationEmail(
                                tblLvApp.EmpID, empDetails.EmpName, empDetails.Sect,
                                tblLvApp.ApFrmDt, tblLvApp.ApToDt, tblLvApp.ApDay,
                                tblLvApp.LType, tblLvApp.LRes);
                        }
                    }
                    catch (Exception emailEx)
                    {
                        //System.Diagnostics.Debug.WriteLine("Email notification failed: " + emailEx.Message);
                        // Continue even if email fails
                    }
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


        public Alert Edit(TblLvApp tblLvApp, string condition = "")
        {
            try
            {
                if (condition == "")
                {
                    Query = "UPDATE TblLvApp SET EmpID=@empID,LvDt=@lvDt,ApFrmDt=@apFrmDt,ApToDt=@apToDt,ApDay=@apDay,LType=@lType,LRes=@lRes,IssBy=@issBy,IssFrmDt=@issFrmDt,IssToDt=@issToDt,Issday=@issday,IssRem=@issRem,InDt=@inDt,IssYN=@issYN,IssDate=@issDate,AppYN=@appYN,AppBy=@appBy,AppDate=@appDate,AppRem=@appRem,InputYN=@inputYN,InputBy=@inputBy,InputDate=@inputDate,Status=@status WHERE ID = @iD";
                }
                else
                {
                    Query = "UPDATE TblLvApp SET EmpID=@empID,LvDt=@lvDt,ApFrmDt=@apFrmDt,ApToDt=@apToDt,ApDay=@apDay,LType=@lType,LRes=@lRes,IssBy=@issBy,IssFrmDt=@issFrmDt,IssToDt=@issToDt,Issday=@issday,IssRem=@issRem,InDt=@inDt,IssYN=@issYN,IssDate=@issDate,AppYN=@appYN,AppBy=@appBy,AppDate=@appDate,AppRem=@appRem,InputYN=@inputYN,InputBy=@inputBy,InputDate=@inputDate,Status=@status WHERE " + condition;
                }

                Command = new SqlCommand(Query, Connection);

                Command.Parameters.AddWithValue("@iD", tblLvApp.ID);
                Command.Parameters.AddWithValue("@empID", tblLvApp.EmpID);
                Command.Parameters.AddWithValue("@lvDt", tblLvApp.LvDt);
                Command.Parameters.AddWithValue("@apFrmDt", tblLvApp.ApFrmDt);
                Command.Parameters.AddWithValue("@apToDt", tblLvApp.ApToDt);
                Command.Parameters.AddWithValue("@apDay", tblLvApp.ApDay);
                Command.Parameters.AddWithValue("@lType", tblLvApp.LType);
                Command.Parameters.AddWithValue("@lRes", tblLvApp.LRes);
                Command.Parameters.AddWithValue("@issBy", tblLvApp.IssBy);
                Command.Parameters.AddWithValue("@issFrmDt", tblLvApp.IssFrmDt);
                Command.Parameters.AddWithValue("@issToDt", tblLvApp.IssToDt);
                Command.Parameters.AddWithValue("@issday", tblLvApp.Issday);
                Command.Parameters.AddWithValue("@issRem", tblLvApp.IssRem);
                Command.Parameters.AddWithValue("@inDt", tblLvApp.InDt);
                Command.Parameters.AddWithValue("@issYN", tblLvApp.IssYN);
                Command.Parameters.AddWithValue("@issDate", tblLvApp.IssDate);
                Command.Parameters.AddWithValue("@appYN", tblLvApp.AppYN);
                Command.Parameters.AddWithValue("@appBy", tblLvApp.AppBy);
                Command.Parameters.AddWithValue("@appDate", tblLvApp.AppDate);
                Command.Parameters.AddWithValue("@appRem", tblLvApp.AppRem);
                Command.Parameters.AddWithValue("@inputYN", tblLvApp.InputYN);
                Command.Parameters.AddWithValue("@inputBy", tblLvApp.InputBy);
                Command.Parameters.AddWithValue("@inputDate", tblLvApp.InputDate);
                Command.Parameters.AddWithValue("@status", tblLvApp.Status);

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

        public Alert Delete(decimal iD, string condition = "")
        {
            try
            {
                if (condition == "")
                {
                    Query = "DELETE TblLvApp WHERE ID = @iD";
                }
                else
                {
                    Query = "DELETE TblLvApp WHERE " + condition;
                }

                Command = new SqlCommand(Query, Connection);

                Command.Parameters.AddWithValue("@iD", iD);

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
                    Query = "SELECT 1 FROM TblLvApp";
                }
                else
                {
                    Query = "SELECT 1 FROM TblLvApp WHERE " + condition;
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

        public TblLvApp GetTblLvApp(decimal iD, string condition = "")
        {
            try
            {
                if (condition == "")
                {
                    Query = "SELECT * FROM TblLvApp WHERE ID = @iD";
                }
                else
                {
                    Query = "SELECT * FROM TblLvApp WHERE " + condition;
                }

                Command = new SqlCommand(Query, Connection);
                Command.Parameters.AddWithValue("@iD", iD);
                ConnectionOpen();
                Reader = Command.ExecuteReader();

                TblLvApp tblLvApp = new TblLvApp();
                while (Reader.Read())
                {
                    tblLvApp.ID = (decimal)Reader["ID"];
                    tblLvApp.EmpID = Reader["EmpID"].ToString();
                    tblLvApp.LvDt = (DateTime)Reader["LvDt"];
                    tblLvApp.ApFrmDt = (DateTime)Reader["ApFrmDt"];
                    tblLvApp.ApToDt = (DateTime)Reader["ApToDt"];
                    tblLvApp.ApDay = (decimal)Reader["ApDay"];
                    tblLvApp.LType = Reader["LType"].ToString();
                    tblLvApp.LRes = Reader["LRes"].ToString();
                    tblLvApp.IssBy = Reader["IssBy"].ToString();
                    tblLvApp.IssFrmDt = (DateTime)Reader["IssFrmDt"];
                    tblLvApp.IssToDt = (DateTime)Reader["IssToDt"];
                    tblLvApp.Issday = (decimal)Reader["Issday"];
                    tblLvApp.IssRem = Reader["IssRem"].ToString();
                    tblLvApp.InDt = (DateTime)Reader["InDt"];
                    tblLvApp.IssYN = Reader["IssYN"].ToString();
                    tblLvApp.IssDate = (DateTime)Reader["IssDate"];
                    tblLvApp.AppYN = Reader["AppYN"].ToString();
                    tblLvApp.AppBy = Reader["AppBy"].ToString();
                    tblLvApp.AppDate = (DateTime)Reader["AppDate"];
                    tblLvApp.AppRem = Reader["AppRem"].ToString();
                    tblLvApp.InputYN = Reader["InputYN"].ToString();
                    tblLvApp.InputBy = Reader["InputBy"].ToString();
                    tblLvApp.InputDate = (DateTime)Reader["InputDate"];
                    tblLvApp.Status = Reader["Status"].ToString();
                }
                Reader.Close();
                ConnectionClose();
                return tblLvApp;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get TblLvApp\n" + exception.Message);
            }
            finally
            {
                ConnectionClose();
            }
        }

        public List<TblLvApp> GetTblLvAppList(string condition = "")
        {
            try
            {
                if (condition == "")
                {
                    Query = "SELECT * FROM TblLvApp";
                }
                else
                {
                    Query = "SELECT * FROM TblLvApp WHERE " + condition;
                }

                Command = new SqlCommand(Query, Connection);

                ConnectionOpen();
                Reader = Command.ExecuteReader();

                List<TblLvApp> tblLvAppList = new List<TblLvApp>();
                while (Reader.Read())
                {
                    TblLvApp tblLvApp = new TblLvApp();

                    tblLvApp.ID = (decimal)Reader["ID"];
                    tblLvApp.EmpID = Reader["EmpID"].ToString();
                    tblLvApp.LvDt = (DateTime)Reader["LvDt"];
                    tblLvApp.ApFrmDt = (DateTime)Reader["ApFrmDt"];
                    tblLvApp.ApToDt = (DateTime)Reader["ApToDt"];
                    tblLvApp.ApDay = (decimal)Reader["ApDay"];
                    tblLvApp.LType = Reader["LType"].ToString();
                    tblLvApp.LRes = Reader["LRes"].ToString();
                    tblLvApp.IssBy = Reader["IssBy"].ToString();
                    tblLvApp.IssFrmDt = (DateTime)Reader["IssFrmDt"];
                    tblLvApp.IssToDt = (DateTime)Reader["IssToDt"];
                    tblLvApp.Issday = (decimal)Reader["Issday"];
                    tblLvApp.IssRem = Reader["IssRem"].ToString();
                    tblLvApp.InDt = (DateTime)Reader["InDt"];
                    tblLvApp.IssYN = Reader["IssYN"].ToString();
                    tblLvApp.IssDate = (DateTime)Reader["IssDate"];
                    tblLvApp.AppYN = Reader["AppYN"].ToString();
                    tblLvApp.AppBy = Reader["AppBy"].ToString();
                    tblLvApp.AppDate = (DateTime)Reader["AppDate"];
                    tblLvApp.AppRem = Reader["AppRem"].ToString();
                    tblLvApp.InputYN = Reader["InputYN"].ToString();
                    tblLvApp.InputBy = Reader["InputBy"].ToString();
                    tblLvApp.InputDate = (DateTime)Reader["InputDate"];
                    tblLvApp.Status = Reader["Status"].ToString();

                    tblLvAppList.Add(tblLvApp);
                }
                Reader.Close();
                ConnectionClose();
                return tblLvAppList;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get TblLvApp List \n" + exception.Message);
            }
            finally
            {
                ConnectionClose();
            }
        }

        public List<TblLvApp> GetTblLvAppListMinCol(string columns, string condition = "")
        {
            try
            {
                if (condition == "")
                {
                    Query = "SELECT " + columns + " FROM TblLvApp";
                }
                else
                {
                    Query = "SELECT " + columns + " FROM TblLvApp WHERE " + condition;
                }

                Command = new SqlCommand(Query, Connection);

                ConnectionOpen();
                Reader = Command.ExecuteReader();

                List<TblLvApp> tblLvAppList = new List<TblLvApp>();
                while (Reader.Read())
                {
                    TblLvApp tblLvApp = new TblLvApp();

                    SkipOnError(() => tblLvApp.ID = (decimal)Reader["ID"]);
                    SkipOnError(() => tblLvApp.EmpID = Reader["EmpID"].ToString());
                    SkipOnError(() => tblLvApp.LvDt = (DateTime)Reader["LvDt"]);
                    SkipOnError(() => tblLvApp.ApFrmDt = (DateTime)Reader["ApFrmDt"]);
                    SkipOnError(() => tblLvApp.ApToDt = (DateTime)Reader["ApToDt"]);
                    SkipOnError(() => tblLvApp.ApDay = (decimal)Reader["ApDay"]);
                    SkipOnError(() => tblLvApp.LType = Reader["LType"].ToString());
                    SkipOnError(() => tblLvApp.LRes = Reader["LRes"].ToString());
                    SkipOnError(() => tblLvApp.IssBy = Reader["IssBy"].ToString());
                    SkipOnError(() => tblLvApp.IssFrmDt = (DateTime)Reader["IssFrmDt"]);
                    SkipOnError(() => tblLvApp.IssToDt = (DateTime)Reader["IssToDt"]);
                    SkipOnError(() => tblLvApp.Issday = (decimal)Reader["Issday"]);
                    SkipOnError(() => tblLvApp.IssRem = Reader["IssRem"].ToString());
                    SkipOnError(() => tblLvApp.InDt = (DateTime)Reader["InDt"]);
                    SkipOnError(() => tblLvApp.IssYN = Reader["IssYN"].ToString());
                    SkipOnError(() => tblLvApp.IssDate = (DateTime)Reader["IssDate"]);
                    SkipOnError(() => tblLvApp.AppYN = Reader["AppYN"].ToString());
                    SkipOnError(() => tblLvApp.AppBy = Reader["AppBy"].ToString());
                    SkipOnError(() => tblLvApp.AppDate = (DateTime)Reader["AppDate"]);
                    SkipOnError(() => tblLvApp.AppRem = Reader["AppRem"].ToString());
                    SkipOnError(() => tblLvApp.InputYN = Reader["InputYN"].ToString());
                    SkipOnError(() => tblLvApp.InputBy = Reader["InputBy"].ToString());
                    SkipOnError(() => tblLvApp.InputDate = (DateTime)Reader["InputDate"]);
                    SkipOnError(() => tblLvApp.Status = Reader["Status"].ToString());

                    tblLvAppList.Add(tblLvApp);
                }
                Reader.Close();
                ConnectionClose();
                return tblLvAppList;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get TblLvApp List \n" + exception.Message);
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
        ///#########################
        public VwLvApp GetVwLvApp(decimal iD, string condition = "")
        {
            try
            {
                if (condition == "")
                {
                    Query = "SELECT * FROM VwLvApp WHERE ID = @iD";
                }
                else
                {
                    Query = "SELECT * FROM VwLvApp WHERE " + condition;
                }

                Command = new SqlCommand(Query, Connection);
                Command.Parameters.AddWithValue("@iD", iD);
                ConnectionOpen();
                Reader = Command.ExecuteReader();

                VwLvApp vwLvApp = new VwLvApp();
                while (Reader.Read())
                {
                    vwLvApp.ID = (decimal)Reader["ID"];
                    vwLvApp.EmpID = Reader["EmpID"].ToString();
                    vwLvApp.LvDt = (DateTime)Reader["LvDt"];
                    vwLvApp.ApFrmDt = (DateTime)Reader["ApFrmDt"];
                    vwLvApp.ApToDt = (DateTime)Reader["ApToDt"];
                    vwLvApp.ApDay = (decimal)Reader["ApDay"];
                    vwLvApp.LType = Reader["LType"].ToString();
                    vwLvApp.LRes = Reader["LRes"].ToString();
                    vwLvApp.IssBy = Reader["IssBy"].ToString();
                    vwLvApp.IssFrmDt = (DateTime)Reader["IssFrmDt"];
                    vwLvApp.IssToDt = (DateTime)Reader["IssToDt"];
                    vwLvApp.Issday = (decimal)Reader["Issday"];
                    vwLvApp.IssRem = Reader["IssRem"].ToString();
                    vwLvApp.InDt = (DateTime)Reader["InDt"];
                    vwLvApp.IssYN = Reader["IssYN"].ToString();
                    vwLvApp.IssDate = (DateTime)Reader["IssDate"];
                    vwLvApp.AppYN = Reader["AppYN"].ToString();
                    vwLvApp.AppBy = Reader["AppBy"].ToString();
                    vwLvApp.AppDate = (DateTime)Reader["AppDate"];
                    vwLvApp.AppRem = Reader["AppRem"].ToString();
                    vwLvApp.InputYN = Reader["InputYN"].ToString();
                    vwLvApp.InputDate = (DateTime)Reader["InputDate"];
                    vwLvApp.InputBy = Reader["InputBy"].ToString();
                    vwLvApp.Status = Reader["Status"].ToString();
                    vwLvApp.EmpName = Reader["EmpName"].ToString();
                    vwLvApp.Desig = Reader["Desig"].ToString();
                    vwLvApp.CompName = Reader["CompName"].ToString();
                    vwLvApp.Dept = Reader["Dept"].ToString();
                    vwLvApp.Sect = Reader["Sect"].ToString();
                    vwLvApp.Flr = Reader["Flr"].ToString();
                    vwLvApp.SalSect = Reader["SalSect"].ToString();
                    vwLvApp.Line = Reader["Line"].ToString();
                    vwLvApp.SftName = Reader["SftName"].ToString();
                    vwLvApp.JoinDt = (DateTime)Reader["JoinDt"];
                    vwLvApp.RlsYN = Reader["RlsYN"].ToString();
                    vwLvApp.RlsDt = (DateTime)Reader["RlsDt"];
                    vwLvApp.OTYN = Reader["OTYN"].ToString();
                    vwLvApp.Act = Reader["Act"].ToString();
                    vwLvApp.CardID = Reader["CardID"].ToString();
                    vwLvApp.Grade = Reader["Grade"].ToString();
                    vwLvApp.SN = (decimal)Reader["SN"];
                    vwLvApp.EmpType = Reader["EmpType"].ToString();
                    vwLvApp.MobNo = Reader["MobNo"].ToString();
                    vwLvApp.Mail = Reader["Mail"].ToString();
                    vwLvApp.IssuerName = Reader["IssuerName"].ToString();

                }
                Reader.Close();
                ConnectionClose();
                return vwLvApp;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get VwLvApp\n" + exception.Message);
            }
            finally
            {
                ConnectionClose();
            }
        }

        public List<VwLvApp> GetVwLvAppList(string condition = "")
        {
            try
            {
                if (condition == "")
                {
                    Query = "SELECT * FROM VwLvApp";
                }
                else
                {
                    Query = "SELECT * FROM VwLvApp WHERE " + condition;
                }

                Command = new SqlCommand(Query, Connection);

                ConnectionOpen();
                Reader = Command.ExecuteReader();

                List<VwLvApp> vwLvAppList = new List<VwLvApp>();
                while (Reader.Read())
                {
                    VwLvApp vwLvApp = new VwLvApp();

                    vwLvApp.ID = (decimal)Reader["ID"];
                    vwLvApp.EmpID = Reader["EmpID"].ToString();
                    vwLvApp.LvDt = (DateTime)Reader["LvDt"];
                    vwLvApp.ApFrmDt = (DateTime)Reader["ApFrmDt"];
                    vwLvApp.ApToDt = (DateTime)Reader["ApToDt"];
                    vwLvApp.ApDay = (decimal)Reader["ApDay"];
                    vwLvApp.LType = Reader["LType"].ToString();
                    vwLvApp.LRes = Reader["LRes"].ToString();
                    vwLvApp.IssBy = Reader["IssBy"].ToString();
                    vwLvApp.IssFrmDt = (DateTime)Reader["IssFrmDt"];
                    vwLvApp.IssToDt = (DateTime)Reader["IssToDt"];
                    vwLvApp.Issday = (decimal)Reader["Issday"];
                    vwLvApp.IssRem = Reader["IssRem"].ToString();
                    vwLvApp.InDt = (DateTime)Reader["InDt"];
                    vwLvApp.IssYN = Reader["IssYN"].ToString();
                    vwLvApp.IssDate = (DateTime)Reader["IssDate"];
                    vwLvApp.AppYN = Reader["AppYN"].ToString();
                    vwLvApp.AppBy = Reader["AppBy"].ToString();
                    vwLvApp.AppDate = (DateTime)Reader["AppDate"];
                    vwLvApp.AppRem = Reader["AppRem"].ToString();
                    vwLvApp.InputYN = Reader["InputYN"].ToString();
                    vwLvApp.InputDate = (DateTime)Reader["InputDate"];
                    vwLvApp.InputBy = Reader["InputBy"].ToString();
                    vwLvApp.Status = Reader["Status"].ToString();
                    vwLvApp.EmpName = Reader["EmpName"].ToString();
                    vwLvApp.Desig = Reader["Desig"].ToString();
                    vwLvApp.CompName = Reader["CompName"].ToString();
                    vwLvApp.Dept = Reader["Dept"].ToString();
                    vwLvApp.Sect = Reader["Sect"].ToString();
                    vwLvApp.Flr = Reader["Flr"].ToString();
                    vwLvApp.SalSect = Reader["SalSect"].ToString();
                    vwLvApp.Line = Reader["Line"].ToString();
                    vwLvApp.SftName = Reader["SftName"].ToString();
                    vwLvApp.JoinDt = (DateTime)Reader["JoinDt"];
                    vwLvApp.RlsYN = Reader["RlsYN"].ToString();
                    vwLvApp.RlsDt = (DateTime)Reader["RlsDt"];
                    vwLvApp.OTYN = Reader["OTYN"].ToString();
                    vwLvApp.Act = Reader["Act"].ToString();
                    vwLvApp.CardID = Reader["CardID"].ToString();
                    vwLvApp.Grade = Reader["Grade"].ToString();
                    vwLvApp.SN = (decimal)Reader["SN"];
                    vwLvApp.EmpType = Reader["EmpType"].ToString();
                    vwLvApp.MobNo = Reader["MobNo"].ToString();
                    vwLvApp.Mail = Reader["Mail"].ToString();
                    vwLvApp.IssuerName = Reader["IssBy"].ToString();

                    vwLvAppList.Add(vwLvApp);
                }
                Reader.Close();
                ConnectionClose();
                return vwLvAppList;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get VwLvApp List \n" + exception.Message);
            }
            finally
            {
                ConnectionClose();
            }
        }

        public List<VwLvApp> GetVwLvAppListIssBy(string logInId)
        {
            try
            {
                Query = "SELECT * FROM VwLvApp where IssYN='N' AND Status='Applied' " +
                    "and (SECT in (select Dept from tblLvAppAuth where IssBy=@logInId) or Line in (select Line from TblLvAppAuthLine where IssBy = @logInId))";



                Command = new SqlCommand(Query, Connection);
                Command.Parameters.AddWithValue("@logInId", logInId);

                ConnectionOpen();
                Reader = Command.ExecuteReader();

                List<VwLvApp> vwLvAppList = new List<VwLvApp>();
                while (Reader.Read())
                {
                    VwLvApp vwLvApp = new VwLvApp();

                    vwLvApp.ID = (decimal)Reader["ID"];
                    vwLvApp.EmpID = Reader["EmpID"].ToString();
                    vwLvApp.LvDt = (DateTime)Reader["LvDt"];
                    vwLvApp.ApFrmDt = (DateTime)Reader["ApFrmDt"];
                    vwLvApp.ApToDt = (DateTime)Reader["ApToDt"];
                    vwLvApp.ApDay = (decimal)Reader["ApDay"];
                    vwLvApp.LType = Reader["LType"].ToString();
                    vwLvApp.LRes = Reader["LRes"].ToString();
                    vwLvApp.IssBy = Reader["IssBy"].ToString();
                    vwLvApp.IssFrmDt = (DateTime)Reader["IssFrmDt"];
                    vwLvApp.IssToDt = (DateTime)Reader["IssToDt"];
                    vwLvApp.Issday = (decimal)Reader["Issday"];
                    vwLvApp.IssRem = Reader["IssRem"].ToString();
                    vwLvApp.InDt = (DateTime)Reader["InDt"];
                    vwLvApp.IssYN = Reader["IssYN"].ToString();
                    vwLvApp.IssDate = (DateTime)Reader["IssDate"];
                    vwLvApp.AppYN = Reader["AppYN"].ToString();
                    vwLvApp.AppBy = Reader["AppBy"].ToString();
                    vwLvApp.AppDate = (DateTime)Reader["AppDate"];
                    vwLvApp.AppRem = Reader["AppRem"].ToString();
                    vwLvApp.InputYN = Reader["InputYN"].ToString();
                    vwLvApp.InputDate = (DateTime)Reader["InputDate"];
                    vwLvApp.InputBy = Reader["InputBy"].ToString();
                    vwLvApp.Status = Reader["Status"].ToString();
                    vwLvApp.EmpName = Reader["EmpName"].ToString();
                    vwLvApp.Desig = Reader["Desig"].ToString();
                    vwLvApp.CompName = Reader["CompName"].ToString();
                    vwLvApp.Dept = Reader["Dept"].ToString();
                    vwLvApp.Sect = Reader["Sect"].ToString();
                    vwLvApp.Flr = Reader["Flr"].ToString();
                    vwLvApp.SalSect = Reader["SalSect"].ToString();
                    vwLvApp.Line = Reader["Line"].ToString();
                    vwLvApp.SftName = Reader["SftName"].ToString();
                    vwLvApp.JoinDt = (DateTime)Reader["JoinDt"];
                    vwLvApp.RlsYN = Reader["RlsYN"].ToString();
                    vwLvApp.RlsDt = (DateTime)Reader["RlsDt"];
                    vwLvApp.OTYN = Reader["OTYN"].ToString();
                    vwLvApp.Act = Reader["Act"].ToString();
                    vwLvApp.CardID = Reader["CardID"].ToString();
                    vwLvApp.Grade = Reader["Grade"].ToString();
                    vwLvApp.SN = (decimal)Reader["SN"];
                    vwLvApp.EmpType = Reader["EmpType"].ToString();
                    vwLvApp.MobNo = Reader["MobNo"].ToString();
                    vwLvApp.Mail = Reader["Mail"].ToString();
                    vwLvApp.IssuerName = Reader["IssBy"].ToString();

                    vwLvAppList.Add(vwLvApp);
                }
                Reader.Close();
                ConnectionClose();
                return vwLvAppList;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get VwLvApp List \n" + exception.Message);
            }
            finally
            {
                ConnectionClose();
            }
        }

        public List<VwLvApp> GetVwLvAppListAppBy(string logInId)
        {
            try
            {
                Query = "SELECT * FROM VwLvApp where IssYN='Y' and AppYN='N' " +
                    "and (SECT in (select Dept from tblLvAppAuth where AppBy=@logInId) or Line in (select Line from TblLvAppAuthLine where AppBy = @logInId))";
                Command = new SqlCommand(Query, Connection);
                Command.Parameters.AddWithValue("@logInId", logInId);

                ConnectionOpen();
                Reader = Command.ExecuteReader();

                List<VwLvApp> vwLvAppList = new List<VwLvApp>();
                while (Reader.Read())
                {
                    VwLvApp vwLvApp = new VwLvApp();

                    vwLvApp.ID = (decimal)Reader["ID"];
                    vwLvApp.EmpID = Reader["EmpID"].ToString();
                    vwLvApp.LvDt = (DateTime)Reader["LvDt"];
                    vwLvApp.ApFrmDt = (DateTime)Reader["ApFrmDt"];
                    vwLvApp.ApToDt = (DateTime)Reader["ApToDt"];
                    vwLvApp.ApDay = (decimal)Reader["ApDay"];
                    vwLvApp.LType = Reader["LType"].ToString();
                    vwLvApp.LRes = Reader["LRes"].ToString();
                    vwLvApp.IssBy = Reader["IssBy"].ToString();
                    vwLvApp.IssFrmDt = (DateTime)Reader["IssFrmDt"];
                    vwLvApp.IssToDt = (DateTime)Reader["IssToDt"];
                    vwLvApp.Issday = (decimal)Reader["Issday"];
                    vwLvApp.IssRem = Reader["IssRem"].ToString();
                    vwLvApp.InDt = (DateTime)Reader["InDt"];
                    vwLvApp.IssYN = Reader["IssYN"].ToString();
                    vwLvApp.IssDate = (DateTime)Reader["IssDate"];
                    vwLvApp.AppYN = Reader["AppYN"].ToString();
                    vwLvApp.AppBy = Reader["AppBy"].ToString();
                    vwLvApp.AppDate = (DateTime)Reader["AppDate"];
                    vwLvApp.AppRem = Reader["AppRem"].ToString();
                    vwLvApp.InputYN = Reader["InputYN"].ToString();
                    vwLvApp.InputDate = (DateTime)Reader["InputDate"];
                    vwLvApp.InputBy = Reader["InputBy"].ToString();
                    vwLvApp.Status = Reader["Status"].ToString();
                    vwLvApp.EmpName = Reader["EmpName"].ToString();
                    vwLvApp.Desig = Reader["Desig"].ToString();
                    vwLvApp.CompName = Reader["CompName"].ToString();
                    vwLvApp.Dept = Reader["Dept"].ToString();
                    vwLvApp.Sect = Reader["Sect"].ToString();
                    vwLvApp.Flr = Reader["Flr"].ToString();
                    vwLvApp.SalSect = Reader["SalSect"].ToString();
                    vwLvApp.Line = Reader["Line"].ToString();
                    vwLvApp.SftName = Reader["SftName"].ToString();
                    vwLvApp.JoinDt = (DateTime)Reader["JoinDt"];
                    vwLvApp.RlsYN = Reader["RlsYN"].ToString();
                    vwLvApp.RlsDt = (DateTime)Reader["RlsDt"];
                    vwLvApp.OTYN = Reader["OTYN"].ToString();
                    vwLvApp.Act = Reader["Act"].ToString();
                    vwLvApp.CardID = Reader["CardID"].ToString();
                    vwLvApp.Grade = Reader["Grade"].ToString();
                    vwLvApp.SN = (decimal)Reader["SN"];
                    vwLvApp.EmpType = Reader["EmpType"].ToString();
                    vwLvApp.MobNo = Reader["MobNo"].ToString();
                    vwLvApp.Mail = Reader["Mail"].ToString();
                    vwLvApp.IssuerName = Reader["IssuerName"].ToString();
                    vwLvAppList.Add(vwLvApp);
                }
                Reader.Close();
                ConnectionClose();
                return vwLvAppList;
            }
            catch (Exception exception)
            {
                throw new Exception("Failed To Get VwLvApp List \n" + exception.Message);
            }
            finally
            {
                ConnectionClose();
            }
        }
        public int GetNewAppCountIssBy(string logInId)
        {
            try
            {
                Query = "select ISNULL(COUNT(ID),0) AS Total from vwLvApp where IssYN='N' AND Status = 'Applied' " +
                "and (SECT in (select Dept from tblLvAppAuth where IssBy=@logInId) or Line in (select Line from TblLvAppAuthLine where IssBy = @logInId))";

                Command = new SqlCommand(Query, Connection);
                Command.Parameters.AddWithValue("@logInId", logInId);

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

        public int GetNewAppCountAppBy(string logInId)
        {
            try
            {
                Query = "select ISNULL(COUNT(ID),0) AS Total from vwLvApp where IssYN='Y' and AppYN='N' " +
                "and (SECT in (select Dept from tblLvAppAuth where AppBy=@logInId) or Line in (select Line from TblLvAppAuthLine where AppBy= @logInId))";
                Command = new SqlCommand(Query, Connection);
                Command.Parameters.AddWithValue("@logInId", logInId);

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

        // Issues the leaves. If the logged-in user is also the authorizer of the
        // employee's section, the leave is approved in the same step.
        private int ApplyIssue(string idList, string remark)
        {
            string user = System.Web.HttpContext.Current.Session["LogInId"].ToString();

            Query = @"UPDATE L SET
                IssYN='Y', IssBy=@user, IssRem=@rem, IssDate=@today,
                AppYN   = CASE WHEN X.IsApp=1 THEN 'Y' ELSE L.AppYN END,
                AppBy   = CASE WHEN X.IsApp=1 THEN @user ELSE L.AppBy END,
                AppDate = CASE WHEN X.IsApp=1 THEN @today ELSE L.AppDate END,
                AppRem  = CASE WHEN X.IsApp=1 THEN 'Approved' ELSE L.AppRem END,
                Status  = CASE WHEN X.IsApp=1 THEN 'Approved' ELSE 'Issued' END
              FROM tblLvApp L
              OUTER APPLY (SELECT TOP 1 1 AS IsApp
             FROM tblEmp E
             WHERE E.EmpID = L.EmpID
               AND ( EXISTS (SELECT 1 FROM tblLvAppAuth A  WHERE A.Dept = E.Sect AND A.AppBy = @user)
                  OR EXISTS (SELECT 1 FROM TblLvAppAuthLine A2 WHERE A2.Line = E.Line AND A2.AppBy = @user) )) X
              WHERE L.ID IN (" + idList + ")";

            Command = new SqlCommand(Query, Connection);
            Command.Parameters.AddWithValue("@user", user);
            Command.Parameters.AddWithValue("@rem", remark ?? "");
            Command.Parameters.AddWithValue("@today", DateTime.Today);

            ConnectionOpen();
            int rows = Command.ExecuteNonQuery();
            ConnectionClose();
            return rows;
        }

        public Alert IssueLeave(string selected)
        {
            try
            {
                int rowAffected = ApplyIssue(selected, "");

                if (rowAffected > 0)
                {
                    try
                    {
                        tblEmpGateway tblEmpGw = new tblEmpGateway();
                        List<VwLvApp> issuedLeaves = GetIssuedLeaveDetails(selected);

                        string empID = System.Web.HttpContext.Current.Session["LogInId"].ToString();

                        var issuerName = tblEmpGw.GettblEmpById(empID);

                        // Convert to email-friendly format
                        List<EmailHelper.LeaveDetailsForEmail> emailLeaves = new List<EmailHelper.LeaveDetailsForEmail>();

                        //List<tblLv> tblLvs = new List<tblLv>();

                        //foreach (var item in issuedLeaves)
                        //{

                        //}
                        foreach (var leave in issuedLeaves.Where(l => l.AppYN != "Y"))
                        //foreach (var leave in issuedLeaves)
                        {
                            emailLeaves.Add(new EmailHelper.LeaveDetailsForEmail
                            {
                                EmpID = leave.EmpID,
                                EmpName = leave.EmpName,
                                Dept = leave.Dept,
                                Line = leave.Line,
                                ApFrmDt = leave.ApFrmDt,
                                ApToDt = leave.ApToDt,
                                ApDay = leave.ApDay,
                                LType = leave.LType,
                                LRes = leave.LRes
                            });
                        }

                        // Send one consolidated email per department
                        EmailHelper.SendMultipleLeaveIssuedEmail(emailLeaves, issuerName.EmpID);
                    }
                    catch (Exception emailEx)
                    {
                        //System.Diagnostics.Debug.WriteLine("Email notification failed: " + emailEx.Message);
                        // Continue even if email fails
                    }
                    return new Alert("success", "Approved");
                }
                return new Alert("warning", "Not Approved");
            }
            catch (Exception exception)
            {
                return new Alert("danger", "Approve Failed");
                throw;
            }
            finally
            {
                ConnectionClose();
            }
        }


        // Method for Reject Leave
        //public Alert RejectLeave(string selected)
        //{
        //    try
        //    {
        //        string user = System.Web.HttpContext.Current.Session["LogInId"].ToString();
        //        string today = DateTime.Today.ToString("dd-MMM-yyyy");

        //        Query = "UPDATE tblLvApp SET IssBy='" + user + "',IssDate='" + today + "',Status='Rejected' WHERE ID IN (" + selected + ")";
        //        Command = new SqlCommand(Query, Connection);

        //        ConnectionOpen();
        //        int rowAffected = Command.ExecuteNonQuery();
        //        ConnectionClose();


        //        if (rowAffected > 0)
        //        {
        //            try
        //            {
        //                tblEmpGateway tblEmpGw = new tblEmpGateway();
        //                var issuer = tblEmpGw.GettblEmpById(user);

        //                List<VwLvApp> rejected = GetIssuedLeaveDetails(selected);

        //                var emailLeaves = rejected.Select(l => new EmailHelper.LeaveDetailsForEmail
        //                {
        //                    EmpID = l.EmpID,
        //                    EmpName = l.EmpName,
        //                    Dept = l.Dept,
        //                    ApFrmDt = l.ApFrmDt,
        //                    ApToDt = l.ApToDt,
        //                    ApDay = l.ApDay,
        //                    LType = l.LType,
        //                    LRes = l.LRes,
        //                    Mail = l.Mail
        //                }).ToList();

        //                EmailHelper.SendLeaveRejectedEmail(emailLeaves, issuer.EmpName);
        //            }
        //            catch
        //            {
        //                // Email failure must not affect the reject result
        //            }
        //            return rowAffected > 0 ? new Alert("warning", "Rejected") : new Alert("warning", "Not Rejected");
        //        }
        //    catch (Exception)
        //    {
        //        return new Alert("danger", "Reject Failed");
        //    }
        //    finally
        //    {
        //        ConnectionClose();
        //    }
        //}

        public Alert RejectLeave(string selected)
        {
            string loginID = System.Web.HttpContext.Current.Session["LogInId"].ToString();

            try
            {
                Query = "UPDATE tblLvApp Set IssYN='N',IssBy='" + loginID + "',IssRem='',Status='Rejected',IssDate='" + DateTime.Today.ToString("dd-MMM-yyyy") + "' WHERE ID IN (" + selected + ")";
                Command = new SqlCommand(Query, Connection);

                ConnectionOpen();
                int rowAffected = Command.ExecuteNonQuery();
                ConnectionClose();

                if (rowAffected > 0)
                {
                    try
                    {
                        tblEmpGateway tblEmpGw = new tblEmpGateway();
                        var issuer = tblEmpGw.GettblEmpById(loginID);

                        List<VwLvApp> rejected = GetIssuedLeaveDetails(selected);

                        var emailLeaves = rejected.Select(l => new EmailHelper.LeaveDetailsForEmail
                        {
                            EmpID = l.EmpID,
                            EmpName = l.EmpName,
                            Dept = l.Dept,
                            ApFrmDt = l.ApFrmDt,
                            ApToDt = l.ApToDt,
                            ApDay = l.ApDay,
                            LType = l.LType,
                            LRes = l.LRes,
                            Mail = l.Mail,
                            Line = l.Line
                        }).ToList();

                        EmailHelper.SendLeaveRejectedEmail(emailLeaves, issuer.EmpName);
                    }
                    catch (Exception emailEx)
                    {
                        //System.Diagnostics.Debug.WriteLine("Email notification failed: " + emailEx.Message);
                        // Continue even if email fails
                    }
                    return new Alert("warning", "Rejected");
                }
                return new Alert("warning", "Not Approved");
            }
            catch (Exception exception)
            {
                return new Alert("danger", "Approve Failed");
                throw;
            }
            finally
            {
                ConnectionClose();
            }
        }

        // Helper method to get issued leave details
        private List<VwLvApp> GetIssuedLeaveDetails(string selected)
        {
            try
            {
                Query = "SELECT * FROM VwLvApp WHERE ID IN (" + selected + ")";
                Command = new SqlCommand(Query, Connection);

                ConnectionOpen();
                Reader = Command.ExecuteReader();

                List<VwLvApp> vwLvAppList = new List<VwLvApp>();
                while (Reader.Read())
                {
                    VwLvApp vwLvApp = new VwLvApp();
                    vwLvApp.ID = (decimal)Reader["ID"];
                    vwLvApp.EmpID = Reader["EmpID"].ToString();
                    vwLvApp.EmpName = Reader["EmpName"].ToString();
                    vwLvApp.Dept = Reader["Sect"].ToString();
                    vwLvApp.ApFrmDt = (DateTime)Reader["ApFrmDt"];
                    vwLvApp.ApToDt = (DateTime)Reader["ApToDt"];
                    vwLvApp.ApDay = (decimal)Reader["ApDay"];
                    vwLvApp.LType = Reader["LType"].ToString();
                    vwLvApp.LRes = Reader["LRes"].ToString();
                    vwLvApp.Mail = Reader["Mail"].ToString();
                    vwLvApp.AppYN = Reader["AppYN"].ToString();
                    vwLvApp.Line = Reader["Line"].ToString();
                    vwLvAppList.Add(vwLvApp);
                }
                Reader.Close();
                ConnectionClose();

                return vwLvAppList;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error getting issued leave details: " + ex.Message);
                return new List<VwLvApp>();
            }
            finally
            {
                ConnectionClose();
            }
        }

        public Alert IssueLeaveRem(TblLvApp tblLvApp)
        {
            try
            {
                int rowAffected = ApplyIssue(tblLvApp.ID.ToString(), tblLvApp.IssRem);

                if (rowAffected > 0)
                {
                    // Send email notification to authorizer
                    try
                    {
                        tblEmpGateway tblEmpGW = new tblEmpGateway();
                        List<VwLvApp> issuedLeaves = GetIssuedLeaveDetails(tblLvApp.ID.ToString());
                        var issuerName = tblEmpGW.GettblEmpById(System.Web.HttpContext.Current.Session["LogInId"].ToString());

                        // Convert to email-friendly format
                        List<EmailHelper.LeaveDetailsForEmail> emailLeaves = new List<EmailHelper.LeaveDetailsForEmail>();
                        foreach (var leave in issuedLeaves)
                        {
                            emailLeaves.Add(new EmailHelper.LeaveDetailsForEmail
                            {
                                EmpID = leave.EmpID,
                                EmpName = leave.EmpName,
                                Dept = leave.Sect,
                                ApFrmDt = leave.ApFrmDt,
                                ApToDt = leave.ApToDt,
                                ApDay = leave.ApDay,
                                LType = leave.LType,
                                LRes = leave.LRes,
                                IssRem = tblLvApp.IssRem,
                                Line = leave.Line
                            });
                        }

                        // Send consolidated email to authorizer
                        EmailHelper.SendMultipleLeaveIssuedEmail(emailLeaves, issuerName.EmpID);
                    }
                    catch (Exception emailEx)
                    {
                        System.Diagnostics.Debug.WriteLine("Email notification failed: " + emailEx.Message);
                        // Continue even if email fails
                    }

                    return new Alert("success", "Approved");
                }
                return new Alert("warning", "Not Approved");
            }
            catch (Exception exception)
            {
                return new Alert("danger", "Approve Failed");
                throw;
            }
            finally
            {
                ConnectionClose();
            }
        }

        public Alert ApproveLeave(string selected)
        {
            try
            {
                //'"+ Session["LogInId"].ToString() + "'
                //Query = "INSERT INTO tblLv SELECT EmpID,LvDt,ApFrmDt,ApToDt,ApDay,LType,LRes,IssBy,IssFrmDt,IssToDt,ApDay,'" + (string)HttpContext.Current.Session["LogInId"].ToString() + "',InDt FROM tblLvApp WHERE ID IN (" + selected + ")";

                //Command = new SqlCommand(Query, Connection);

                //ConnectionOpen();
                //int rowAffected = Command.ExecuteNonQuery();
                //ConnectionClose();

                //Query = "UPDATE tblLvApp Set AppYN='Y',AppBy='" + System.Web.HttpContext.Current.Session["LogInId"].ToString() + "',InputYN='Y',InputBy='" + System.Web.HttpContext.Current.Session["LogInId"].ToString() + "',IssRem='',Status='Approved',AppDate='" + DateTime.Today.ToString("dd-MMM-yyyy") + "',InputDate='" + DateTime.Today.ToString("dd-MMM-yyyy") + "' WHERE ID IN (" + selected + ")";

                Query = "UPDATE tblLvApp Set AppYN='Y',AppBy='" + System.Web.HttpContext.Current.Session["LogInId"].ToString() + "',Status='Approved',AppDate='" + DateTime.Today.ToString("dd-MMM-yyyy") + "' WHERE ID IN (" + selected + ")";
                Command = new SqlCommand(Query, Connection);

                ConnectionOpen();
                int rowAffected = Command.ExecuteNonQuery();
                ConnectionClose();

                if (rowAffected > 0)
                {
                    return new Alert("success", "Approved");
                }
                return new Alert("warning", "Not Approved");
            }
            catch (Exception exception)
            {
                return new Alert("danger", "Approve Failed");
                throw;
            }
            finally
            {
                ConnectionClose();
            }
        }

        public Alert ApproveLeaveRem(TblLvApp tblLvApp)
        {
            try
            {
                //'"+ Session["LogInId"].ToString() + "'
                //##########
                //Query = "INSERT INTO tblLv SELECT EmpID,LvDt,ApFrmDt,ApToDt,ApDay,LType,LRes,IssBy,IssFrmDt,IssToDt,ApDay,'" + (string)HttpContext.Current.Session["LogInId"].ToString() + "',InDt FROM tblLvApp WHERE ID IN (" + selected + ")";

                //Command = new SqlCommand(Query, Connection);

                //ConnectionOpen();
                //int rowAffected = Command.ExecuteNonQuery();
                //ConnectionClose();
                //########

                //Query = "UPDATE tblLvApp Set AppYN='Y',AppBy='" + System.Web.HttpContext.Current.Session["LogInId"].ToString() + "',InputYN='Y',InputBy='" + System.Web.HttpContext.Current.Session["LogInId"].ToString() + "',IssRem='',Status='Approved',AppDate='" + DateTime.Today.ToString("dd-MMM-yyyy") + "',AppRem='"+ tblLvApp.AppRem +"',InputDate='" + DateTime.Today.ToString("dd-MMM-yyyy") + "' WHERE ID IN (" + tblLvApp.ID + ")";

                Query = "UPDATE tblLvApp Set AppYN='Y',AppBy='" + System.Web.HttpContext.Current.Session["LogInId"].ToString() + "',Status='Approved',AppDate='" + DateTime.Today.ToString("dd-MMM-yyyy") + "',AppRem='" + tblLvApp.AppRem + "' WHERE ID IN (" + tblLvApp.ID + ")";
                Command = new SqlCommand(Query, Connection);

                ConnectionOpen();
                int rowAffected = Command.ExecuteNonQuery();
                ConnectionClose();

                if (rowAffected > 0)
                {
                    return new Alert("success", "Approved");
                }
                return new Alert("warning", "Not Approved");
            }
            catch (Exception exception)
            {
                return new Alert("danger", "Approve Failed");
                throw;
            }
            finally
            {
                ConnectionClose();
            }
        }

        public class EmailHelper
        {
            public static bool SendMultipleLeaveIssuedEmail(List<LeaveDetailsForEmail> leaveList, string issuerName)
            {
                try
                {
                    if (leaveList == null || leaveList.Count == 0)
                    {
                        return false;
                    }

                    // Group leaves by department to send separate emails to different authorizers
                    //var leavesByDept = leaveList.GroupBy(l => l.Dept).ToList();
                    var leavesByAuthorizer = leaveList.GroupBy(l => GetAuthorizerEmail(l.Dept, l.Line)).ToList();


                    foreach (var deptGroup in leavesByAuthorizer)
                    {
                        string dept = deptGroup.Key;
                        string authorizerEmail = deptGroup.Key;

                        if (string.IsNullOrEmpty(authorizerEmail))
                        {
                            //System.Diagnostics.Debug.WriteLine("No authorizer email found for department: " + dept);
                            continue;
                        }

                        // Build table rows for all leaves in this department
                        string tableRows = "";
                        int counter = 1;

                        foreach (var leave in deptGroup)
                        {
                            string rowColor = counter % 2 == 0 ? "#f9f9f9" : "#ffffff";
                            tableRows += $@"
                    <tr style='background-color: {rowColor};'>
                        <td style='text-align: center;'>{counter}</td>
                        <td>{leave.EmpID}</td>
                        <td>{leave.EmpName}</td>
                        <td>{leave.Dept}</td>
                        <td style='text-align: center;'>{leave.ApFrmDt.ToString("dd-MMM-yyyy")}</td>
                        <td style='text-align: center;'>{leave.ApToDt.ToString("dd-MMM-yyyy")}</td>
                        <td style='text-align: center;'>{leave.ApDay}</td>
                        <td style='text-align: center;'>{leave.LType}</td>
                        <td>{leave.LRes}</td>
                        <td>{leave.IssRem}</td>
                    </tr>";
                            counter++;
                        }

                        using (MailMessage mail = new MailMessage())
                        {
                            mail.From = new MailAddress("atlbd.atlbd@gmail.com", "ATL-HR");
                            mail.To.Add(authorizerEmail);
                            mail.Subject = $"Leave Applications Issued - Pending Your Approval ({deptGroup.Count()} Application{(deptGroup.Count() > 1 ? "s" : "")})";

                            mail.Body = $@"
                    <html>
                    <body style='font-family: Calibri;'>
                        <h3 style='color: #2c3e50;'>Leave Applications - Pending Your Approval</h3>
                        <p>Dear Concern,</p>
                        <p><b>{deptGroup.Count()}</b> leave application{(deptGroup.Count() > 1 ? "s have" : " has")} been <b style='color: green;'>ISSUED</b> by <b>{issuerName}</b> and {(deptGroup.Count() > 1 ? "are" : "is")} now pending your approval.</p>
                        
                        <table border='1' cellspacing='0' cellpadding='5' style='border-collapse: collapse; font-family: Calibri; text-align: left;'>

                            <thead>
                                <tr style='background-color: #4CAF50; color: white;'>
                                    <th style='text-align: center;'>#</th>
                                    <th>Employee ID</th>
                                    <th>Employee Name</th>
                                    <th>Department</th>
                                    <th style='text-align: center;'>From Date</th>
                                    <th style='text-align: center;'>To Date</th>
                                    <th style='text-align: center;'>Days</th>
                                    <th style='text-align: center;'>Type</th>
                                    <th>Reason</th>
                                    <th>Remarks</th>
                                </tr>
                            </thead>
                            <tbody>
                                {tableRows}
                            </tbody>
                        </table>
                        
                        <div style='background-color: #fff3e0; padding: 15px; border-left: 4px solid #ff9800; margin: 20px 0;'>
                            <p style='margin: 0;'><b>Issued By:</b> {issuerName} </p>
                            <p style='margin: 5px 0 0 0;'><b>Status:</b> <span style='color: #ff9800; font-weight: bold;'>Pending Your Approval</span></p>
                        </div>
                        
                        <p>Please login to the system to review and approve/reject these leave applications.</p>

                        <div style='text-align: center; margin: 30px 0;'>
                            <a href='http://hr.fourhgroup.com:8088/LogInUser/LogIn' 
                               style='background-color: #4CAF50; 
                                      color: white; 
                                      padding: 12px 30px; 
                                      text-decoration: none; 
                                      border-radius: 5px; 
                                      font-size: 16px; 
                                      font-weight: bold;
                                      display: inline-block;'>
                                Review & Approve Leave Applications
                            </a>
                        </div>

                        <br/>
                        <p style='color: #7f8c8d;'>
                            Best Regards,<br/>
                            HR Management System<br/>
                            <i>..:: Software Generated Mail by Asian Technologies Ltd. ::..</i>
                        </p>
                    </body>
                    </html>";

                            mail.IsBodyHtml = true;

                            using (SmtpClient smtp = new SmtpClient())
                            {
                                smtp.Send(mail);
                            }
                        }
                    }

                    return true;
                }
                catch (Exception ex)
                {
                    //System.Diagnostics.Debug.WriteLine("Email Error: " + ex.Message);
                    return false;
                }
            }


            public static bool SendLeaveRejectedEmail(List<LeaveDetailsForEmail> leaveList, string issuerName)
            {
                try
                {
                    if (leaveList == null || leaveList.Count == 0) return false;

                    foreach (var empGroup in leaveList.GroupBy(l => l.EmpID))
                    {
                        string empEmail = empGroup.First().Mail;
                        if (string.IsNullOrWhiteSpace(empEmail)) continue;

                        string empName = empGroup.First().EmpName;
                        string tableRows = "";
                        int counter = 1;

                        foreach (var leave in empGroup)
                        {
                            string rowColor = counter % 2 == 0 ? "#f9f9f9" : "#ffffff";
                            tableRows += $@"
                    <tr style='background-color: {rowColor};'>
                        <td style='text-align: center;'>{counter}</td>
                        <td style='text-align: center;'>{leave.ApFrmDt.ToString("dd-MMM-yyyy")}</td>
                        <td style='text-align: center;'>{leave.ApToDt.ToString("dd-MMM-yyyy")}</td>
                        <td style='text-align: center;'>{leave.ApDay}</td>
                        <td style='text-align: center;'>{leave.LType}</td>
                        <td>{leave.LRes}</td>
                    </tr>";
                            counter++;
                        }

                        using (MailMessage mail = new MailMessage())
                        {
                            mail.From = new MailAddress("atlbd.atlbd@gmail.com", "ATL-HR");
                            mail.To.Add(empEmail);
                            mail.Subject = $"Leave Application Rejected - {empName} ({empGroup.Key})";

                            mail.Body = $@"
                <html>
                <body style='font-family: Calibri;'>
                    <h3 style='color: #c0392b;'>Leave Application Rejected</h3>
                    <p>Dear {empName},</p>
                    <p>Your leave application{(empGroup.Count() > 1 ? "s have" : " has")} been <b style='color: red;'>REJECTED</b> by <b>{issuerName}</b>.</p>

                    <table border='1' cellspacing='0' cellpadding='5' style='border-collapse: collapse; font-family: Calibri; text-align: left;'>
                        <thead>
                            <tr style='background-color: #e74c3c; color: white;'>
                                <th style='text-align: center;'>#</th>
                                <th style='text-align: center;'>From Date</th>
                                <th style='text-align: center;'>To Date</th>
                                <th style='text-align: center;'>Days</th>
                                <th style='text-align: center;'>Type</th>
                                <th>Reason</th>
                            </tr>
                        </thead>
                        <tbody>
                            {tableRows}
                        </tbody>
                    </table>

                    <p>Please contact your supervisor or HR if you have any questions.</p>
                    <br/>
                    <p style='color: #7f8c8d;'>
                        Best Regards,<br/>
                        HR Management System<br/>
                        <i>..:: Software Generated Mail by Asian Technologies Ltd. ::..</i>
                    </p>
                </body>
                </html>";

                            mail.IsBodyHtml = true;

                            using (SmtpClient smtp = new SmtpClient())
                            {
                                smtp.Send(mail);
                            }
                        }
                    }
                    return true;
                }
                catch
                {
                    return false;
                }
            }
            private static string GetAuthorizerEmail(string dept, string line)
            {
                Gateway gateway = new Gateway();
                string email = "";

                try
                {
                    string query = @"SELECT Mail FROM tblEmp WHERE EmpID IN (
                        SELECT AppBy FROM TblLvAppAuthLine WHERE Line = @line
                        UNION
                        SELECT AppBy FROM TblLvAppAuth WHERE Dept = @dept)";


                    gateway.Command = new System.Data.SqlClient.SqlCommand(query, gateway.Connection);

                    gateway.Command.Parameters.AddWithValue("@dept", dept ?? "");
                    gateway.Command.Parameters.AddWithValue("@line", line ?? "");


                    gateway.ConnectionOpen();
                    gateway.Reader = gateway.Command.ExecuteReader();

                    if (gateway.Reader.Read())
                    {
                        email = gateway.Reader["Mail"].ToString();
                    }

                    gateway.ReaderClose();
                    gateway.ConnectionClose();
                }
                catch (Exception ex)
                {
                    //System.Diagnostics.Debug.WriteLine("Error getting authorizer email: " + ex.Message);
                }
                finally
                {
                    gateway.ConnectionClose();
                }

                return email;
            }

            // Helper class for leave details
            public class LeaveDetailsForEmail
            {
                public string EmpID { get; set; }
                public string EmpName { get; set; }
                public string Dept { get; set; }
                public string Line { get; set; }
                public DateTime ApFrmDt { get; set; }
                public DateTime ApToDt { get; set; }
                public decimal ApDay { get; set; }
                public string LType { get; set; }
                public string LRes { get; set; }
                public string IssRem { get; set; }
                public string Mail { get; set; }   // new: employee's email


            }
            public static bool SendLeaveApplicationEmail(string empID, string empName, string dept, DateTime apFrmDt, DateTime apToDt, decimal apDay, string lType, string lRes)
            {
                try
                {
                    // Get issuer email from database
                    string issuerEmail = GetIssuerEmail(empID, dept);

                    if (string.IsNullOrEmpty(issuerEmail))
                    {
                        //System.Diagnostics.Debug.WriteLine("No issuer email found for department: " + dept);
                        return false;
                    }

                    using (MailMessage mail = new MailMessage())
                    {

                        mail.From = new MailAddress("atlbd.atlbd@gmail.com", "ATL-HR");

                        mail.To.Add(issuerEmail);
                        mail.Subject = $"New Leave Application - {empName} ({empID})";

                        mail.Body = $@"
                        <html>
                        <body style='font-family: Calibri;'>
                            <h3 style='color: #2c3e50;'>New Leave Application</h3>
                            <p>Dear Concern,</p>
                            <p><b>{empName}</b> (ID: {empID}) from <b>{dept}</b> department has applied for leave.</p>
                            
                            <table border='1' cellspacing='0' cellpadding='5' style='border-collapse: collapse; font-family: Calibri; text-align: left;'>
                                <tr style='background-color: #f2f2f2;'>
                                    <th>Details</th>
                                    <th>Information</th>
                                </tr>
                                <tr>
                                    <td><b>Employee ID:</b></td>
                                    <td>{empID}</td>
                                </tr>
                                <tr>
                                    <td><b>Employee Name:</b></td>
                                    <td>{empName}</td>
                                </tr>
                                <tr>
                                    <td><b>Department:</b></td>
                                    <td>{dept}</td>
                                </tr>
                                <tr>
                                    <td><b>From Date:</b></td>
                                    <td>{apFrmDt.ToString("dd-MMM-yyyy")}</td>
                                </tr>
                                <tr>
                                    <td><b>To Date:</b></td>
                                    <td>{apToDt.ToString("dd-MMM-yyyy")}</td>
                                </tr>
                                <tr>
                                    <td><b>Days:</b></td>
                                    <td>{apDay}</td>
                                </tr>
                                <tr>
                                    <td><b>Leave Type:</b></td>
                                    <td>{lType}</td>
                                </tr>
                                <tr>
                                    <td><b>Reason:</b></td>
                                    <td>{lRes}</td>
                                </tr>
                            </table>
                            
                            <p>Please login to the system to review and process this leave application.</p>
                            <br/>
                            <div style='text-align: center; margin: 30px 0;'>
                                <a href='http://hr.fourhgroup.com:8088/LogInUser/LogIn' 
                                   style='background-color: #4CAF50; 
                                          color: white; 
                                          padding: 12px 30px; 
                                          text-decoration: none; 
                                          border-radius: 5px; 
                                          font-size: 16px; 
                                          font-weight: bold;
                                          display: inline-block;'>
                                    Review & Approve Leave Applications
                                </a>
                            </div>

                            <p style='color: #7f8c8d;'>
                                Best Regards,<br/>
                                HR Management System<br/>
                                <i>..:: Software Generated Mail by Asian Technologies Ltd. ::..</i>
                            </p>
                        </body>
                        </html>
                    ";

                        mail.IsBodyHtml = true;

                        using (SmtpClient smtp = new SmtpClient())
                        {
                            // SMTP settings are configured in Web.config
                            smtp.Send(mail);
                        }
                    }

                    return true;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Email Error: " + ex.Message);
                    return false;
                }
            }
            private static string GetIssuerEmail(string empID, string dept)
            {
                Gateway gateway = new Gateway();
                string email = "";

                try
                {
                    // Query to get issuer email based on employee's department
                    //string query = @"SELECT Mail FROM tblEmp WHERE EmpID IN (SELECT A.IssBy FROM tblEmp E, TblLvAppAuth A WHERE EmpID = @empID AND E.Sect = A.Dept)";

                    string query = @"SELECT Mail FROM tblEmp WHERE EmpID IN (
                    SELECT IssBy FROM TblLvAppAuthLine
                     WHERE Line = (SELECT Line FROM tblEmp WHERE EmpID=@empID)
                    UNION
                    SELECT A.IssBy FROM tblEmp E INNER JOIN TblLvAppAuth A ON E.Sect = A.Dept
                     WHERE E.EmpID=@empID)";

                    gateway.Command = new System.Data.SqlClient.SqlCommand(query, gateway.Connection);
                    gateway.Command.Parameters.AddWithValue("@empID", empID);

                    gateway.ConnectionOpen();
                    gateway.Reader = gateway.Command.ExecuteReader();

                    if (gateway.Reader.Read())
                    {
                        email = gateway.Reader["Mail"].ToString();
                    }

                    gateway.ReaderClose();
                    gateway.ConnectionClose();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Error getting issuer email: " + ex.Message);
                }
                finally
                {
                    gateway.ConnectionClose();
                }

                return email;
            }
        }
        public Alert CancelLeave(decimal id, string empId)
        {
            try
            {
                // Only the applier's own leave, and only while still Applied and not yet issued
                Query = "UPDATE tblLvApp SET Status='Cancelled' WHERE ID=@id AND EmpID=@empId AND Status='Applied' AND IssYN='N'";

                Command = new SqlCommand(Query, Connection);
                Command.Parameters.AddWithValue("@id", id);
                Command.Parameters.AddWithValue("@empId", empId);

                ConnectionOpen();
                int rowAffected = Command.ExecuteNonQuery();
                ConnectionClose();

                return rowAffected > 0
                    ? new Alert("success", "Application cancelled")
                    : new Alert("warning", "Cannot cancel: it may already be issued, or it is not your application");
            }
            catch (Exception)
            {
                return new Alert("danger", "Cancel failed");
            }
            finally
            {
                ConnectionClose();
            }
        }

        // Returns "APP" (authorizer), "ISS" (issuer) or "" (normal employee)
        public string GetApplicantAuthRole(string empId)
        {
            try
            {
                //Query = @"SELECT MAX(CASE WHEN A.AppBy=@empId THEN 1 ELSE 0 END) AS IsApp,MAX(CASE WHEN A.IssBy=@empId THEN 1 ELSE 0 END) AS IsIss 
                //            FROM tblEmp E INNER JOIN tblLvAppAuth A ON E.Sect = A.Dept WHERE E.EmpID=@empId";

                Query = @"SELECT MAX(CASE WHEN X.AppBy=@empId THEN 1 ELSE 0 END) AS IsApp,MAX(CASE WHEN X.IssBy=@empId THEN 1 ELSE 0 END) AS IsIss FROM tblEmp E 
                INNER JOIN (SELECT 'S' AS Kind, Dept AS Unit, IssBy, AppBy FROM tblLvAppAuth UNION ALL SELECT 'L', Line, IssBy, AppBy FROM TblLvAppAuthLine) X 
                ON (X.Kind='S' AND E.Sect = X.Unit) OR (X.Kind='L' AND E.Line = X.Unit) WHERE E.EmpID=@empId";

                Command = new SqlCommand(Query, Connection);
                Command.Parameters.AddWithValue("@empId", empId);

                ConnectionOpen();
                Reader = Command.ExecuteReader();

                string role = "";
                if (Reader.Read())
                {
                    int isApp = Reader["IsApp"] == DBNull.Value ? 0 : Convert.ToInt32(Reader["IsApp"]);
                    int isIss = Reader["IsIss"] == DBNull.Value ? 0 : Convert.ToInt32(Reader["IsIss"]);
                    role = isApp == 1 ? "APP" : (isIss == 1 ? "ISS" : "");
                }

                Reader.Close();
                ConnectionClose();
                return role;
            }
            catch (Exception)
            {
                return "";   // on any error, fall back to the normal flow
            }
            finally
            {
                ConnectionClose();
            }
        }

        public bool IsAuthority(string logInId, string role)   // role: "IssBy" or "AppBy"
        {
            try
            {
                // column name comes from this code only, never from the user
                string col = role == "AppBy" ? "AppBy" : "IssBy";

                Query = "SELECT 1 WHERE EXISTS (SELECT 1 FROM TblLvAppAuth WHERE " + col + "=@id) " +
                        "OR EXISTS (SELECT 1 FROM TblLvAppAuthLine WHERE " + col + "=@id)";

                Command = new SqlCommand(Query, Connection);
                Command.Parameters.AddWithValue("@id", logInId);

                ConnectionOpen();
                Reader = Command.ExecuteReader();
                bool exist = Reader.HasRows;
                Reader.Close();
                ConnectionClose();
                return exist;
            }
            finally
            {
                ConnectionClose();
            }
        }

    }
}