using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using HRMApp.Gateway;
using HRMApp.Manager;
using HRMApp.Models;
using HRMApp.Models.ViewModels;

namespace HRMApp.Controllers
{
    public class tblLvController : Controller
    {
        tblLvManager tblLvManager;
        TblLvAppGateway tblLvAppGateway;
        tblEmpManager tblEmpManager;
        public tblLvController()
        {
            tblLvManager = new tblLvManager();
            tblLvAppGateway = new TblLvAppGateway();
            tblEmpManager = new tblEmpManager();


            if (System.Web.HttpContext.Current.Session["UserType"].ToString() == "Management")
            {
                if (System.Web.HttpContext.Current.Session["Auth"].ToString() == "IssBy")
                {
                    System.Web.HttpContext.Current.Session["NewApp"] = tblLvAppGateway.GetNewAppCountIssBy(System.Web.HttpContext.Current.Session["LogInId"].ToString());
                }
                if (System.Web.HttpContext.Current.Session["Auth"].ToString() == "AppBy")
                {
                    System.Web.HttpContext.Current.Session["NewApp"] = tblLvAppGateway.GetNewAppCountAppBy(System.Web.HttpContext.Current.Session["LogInId"].ToString());
                }
            }
        }

        public ActionResult Index()
        {
            return View(tblLvAppGateway.GetTblLvAppList("EmpID='" + System.Web.HttpContext.Current.Session["LogInId"].ToString() + "' order by ApFrmDt Desc"));
        }

        [HttpGet]
        public ActionResult Save()
        {
            tblLvManager.ProcLeaveBalance(System.Web.HttpContext.Current.Session["LogInId"].ToString(), DateTime.Today, DateTime.Today, "");
            LeaveBalance leaveBalance = new LeaveBalance();
            leaveBalance = tblLvManager.GetLeaveBalanceById(System.Web.HttpContext.Current.Session["LogInId"].ToString());
            ViewBag.leaveBalance = leaveBalance;
            ViewBag.leaveDetails = tblLvManager.GetAllLeaveByEmpId(System.Web.HttpContext.Current.Session["LogInId"].ToString());
            ViewBag.types = GetLeaveTypes();
            return View(new tblLv());
        }

        [HttpPost]
        public ActionResult Save(TblLvApp tblLvApp)
        {

            tblLvManager.ProcLeaveBalance(System.Web.HttpContext.Current.Session["LogInId"].ToString(), DateTime.Today, DateTime.Today, "");
            LeaveBalance leaveBalance = new LeaveBalance();
            leaveBalance = tblLvManager.GetLeaveBalanceById(System.Web.HttpContext.Current.Session["LogInId"].ToString());

            if (tblLvApp.LType == "CL" && tblLvApp.ApDay > leaveBalance.CLB)
            {
                Alert alert = new Alert("warning", "You have no sufficient balance");
                ViewBag.alert = alert;

                ViewBag.types = GetLeaveTypes();
                //LeaveBalance leaveBalance = new LeaveBalance();
                //leaveBalance = tblLvManager.GetLeaveBalanceById(System.Web.HttpContext.Current.Session["LogInId"].ToString());
                ViewBag.leaveBalance = leaveBalance;
                ViewBag.leaveDetails = tblLvManager.GetAllLeaveByEmpId(System.Web.HttpContext.Current.Session["LogInId"].ToString());

                return View(new tblLv());
            }

            if (tblLvApp.LType == "SL" && tblLvApp.ApDay > leaveBalance.SLB)
            {
                Alert alert = new Alert("warning", "You have no sufficient balance");
                ViewBag.alert = alert;

                ViewBag.types = GetLeaveTypes();
                //LeaveBalance leaveBalance = new LeaveBalance();
                //leaveBalance = tblLvManager.GetLeaveBalanceById(System.Web.HttpContext.Current.Session["LogInId"].ToString());
                ViewBag.leaveBalance = leaveBalance;
                ViewBag.leaveDetails = tblLvManager.GetAllLeaveByEmpId(System.Web.HttpContext.Current.Session["LogInId"].ToString());

                return View(new tblLv());
            }

            if (tblLvApp.LType == "EL" && tblLvApp.ApDay > leaveBalance.ELB)
            {
                Alert alert = new Alert("warning", "You have no sufficient balance");
                ViewBag.alert = alert;

                ViewBag.types = GetLeaveTypes();
                //LeaveBalance leaveBalance = new LeaveBalance();
                //leaveBalance = tblLvManager.GetLeaveBalanceById(System.Web.HttpContext.Current.Session["LogInId"].ToString());
                ViewBag.leaveBalance = leaveBalance;
                ViewBag.leaveDetails = tblLvManager.GetAllLeaveByEmpId(System.Web.HttpContext.Current.Session["LogInId"].ToString());

                return View(new tblLv());
            }


            tblLvApp.EmpID = System.Web.HttpContext.Current.Session["LogInId"].ToString();
            tblLvApp.InDt = DateTime.Today;
            tblLvApp.IssBy = "";
            tblLvApp.IssFrmDt = tblLvApp.ApFrmDt;
            tblLvApp.IssToDt = tblLvApp.ApToDt;
            tblLvApp.Issday = tblLvApp.ApDay;
            tblLvApp.IssRem = "";
            tblLvApp.LvDt = tblLvApp.ApFrmDt;

            tblLvApp.IssYN = "N";
            tblLvApp.IssDate = Convert.ToDateTime("1-Jan-1900");
            tblLvApp.AppYN = "N";
            tblLvApp.AppBy = "";
            tblLvApp.AppDate = Convert.ToDateTime("1-Jan-1900");
            tblLvApp.AppRem = "";
            tblLvApp.InputYN = "N";
            tblLvApp.InputBy = "";
            tblLvApp.InputDate = Convert.ToDateTime("1-Jan-1900");
            tblLvApp.Status = "Applied";

            string role = tblLvAppGateway.GetApplicantAuthRole(tblLvApp.EmpID);

            if (role == "APP")            // authorizer applies: issued and approved automatically
            {
                tblLvApp.IssYN = "Y";
                tblLvApp.IssBy = tblLvApp.EmpID;
                tblLvApp.IssDate = DateTime.Today;
                tblLvApp.IssRem = "Auto issued";

                tblLvApp.AppYN = "Y";
                tblLvApp.AppBy = tblLvApp.EmpID;
                tblLvApp.AppDate = DateTime.Today;
                tblLvApp.AppRem = "Auto approved";

                tblLvApp.Status = "Approved";
            }
            else if (role == "ISS")       // issuer applies: issued automatically, goes to authorizer
            {
                tblLvApp.IssYN = "Y";
                tblLvApp.IssBy = tblLvApp.EmpID;
                tblLvApp.IssDate = DateTime.Today;
                tblLvApp.IssRem = "Auto issued";

                tblLvApp.Status = "Issued";
            }


            ViewBag.alert = tblLvAppGateway.Save(tblLvApp);

            ViewBag.types = GetLeaveTypes();
            //LeaveBalance leaveBalance = new LeaveBalance();
            //leaveBalance = tblLvManager.GetLeaveBalanceById(System.Web.HttpContext.Current.Session["LogInId"].ToString());
            ViewBag.leaveBalance = leaveBalance;
            ViewBag.leaveDetails = tblLvManager.GetAllLeaveByEmpId(System.Web.HttpContext.Current.Session["LogInId"].ToString());

            return View(new tblLv());
        }

        [HttpGet]
        public ActionResult Edit()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Edit(tblLv tblLv)
        {
            ViewBag.alert = tblLvManager.Edit(tblLv);
            return View();
        }

        [HttpGet]
        public ActionResult Delete()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Delete(int iD)
        {
            ViewBag.alert = tblLvManager.Delete(iD);
            return View();
        }

        public ActionResult GettblLvById(int iD)
        {
            return View(tblLvManager.GettblLvById(iD));
        }

        public List<LeaveType> GetLeaveTypes()
        {
            List<LeaveType> leaveTypeList = new List<LeaveType>
            {
                new LeaveType() {LvType = "CL"},
                new LeaveType() {LvType = "SL"},
                new LeaveType() {LvType = "EL"},
                //new LeaveType() {LvType = "ML"},
                //new LeaveType() {LvType = "OL"},
                //new LeaveType() {LvType = "LWP"},
            };

            return leaveTypeList;
        }

        [HttpGet]
        public ActionResult NewLeaveApp()
        {
            return View();
        }

        //[HttpPost]
        //public ActionResult NewLeaveApp(string selected)
        //{
        //    if (System.Web.HttpContext.Current.Session["Auth"].ToString() == "IssBy")
        //    {
        //        ViewBag.alert = tblLvAppGateway.IssueLeave(selected);
        //        System.Web.HttpContext.Current.Session["NewApp"] = tblLvAppGateway.GetNewAppCountIssBy(System.Web.HttpContext.Current.Session["LogInId"].ToString());
        //    }
        //    if (System.Web.HttpContext.Current.Session["Auth"].ToString() == "AppBy")
        //    {
        //        ViewBag.alert = tblLvAppGateway.ApproveLeave(selected);
        //        System.Web.HttpContext.Current.Session["NewApp"] = tblLvAppGateway.GetNewAppCountAppBy(System.Web.HttpContext.Current.Session["LogInId"].ToString());
        //    }
        //    return View();
        //}

        [HttpPost]
        public ActionResult NewLeaveApp(string selected, string submit)
        {
            string auth = System.Web.HttpContext.Current.Session["Auth"].ToString();
            string logInId = System.Web.HttpContext.Current.Session["LogInId"].ToString();

            if (string.IsNullOrWhiteSpace(selected))
            {
                ViewBag.alert = new Alert("warning", "Please select at least one application");
                return View();
            }

            bool reject = submit == "Reject Application";

            if (auth == "IssBy")
            {
                ViewBag.alert = reject ? tblLvAppGateway.RejectLeave(selected)
                                       : tblLvAppGateway.IssueLeave(selected);
                System.Web.HttpContext.Current.Session["NewApp"] = tblLvAppGateway.GetNewAppCountIssBy(logInId);
            }
            else if (auth == "AppBy")
            {
                //ViewBag.alert = reject ? tblLvAppGateway.RejectLeave(selected)
                //                       : tblLvAppGateway.ApproveLeave(selected);
                ViewBag.alert = tblLvAppGateway.ApproveLeave(selected);
                System.Web.HttpContext.Current.Session["NewApp"] = tblLvAppGateway.GetNewAppCountAppBy(logInId);
            }
            return View();
        }

        //########
        [HttpGet]
        public ActionResult NewLeaveAppRem()
        {
            if (System.Web.HttpContext.Current.Session["Auth"].ToString() == "IssBy")
            {
                ViewBag.lvAppList = tblLvAppGateway.GetVwLvAppListIssBy(System.Web.HttpContext.Current.Session["LogInId"].ToString());
            }
            if (System.Web.HttpContext.Current.Session["Auth"].ToString() == "AppBy")
            {
                ViewBag.lvAppList = tblLvAppGateway.GetVwLvAppListAppBy(System.Web.HttpContext.Current.Session["LogInId"].ToString());
            }

            //return View(new TblLvApp());
            return View();
        }

        [HttpPost]
        public ActionResult NewLeaveAppRem(TblLvApp tblLvApp, string submit)
        {
            if (System.Web.HttpContext.Current.Session["Auth"].ToString() == "IssBy")
            {
                ViewBag.alert = tblLvAppGateway.IssueLeaveRem(tblLvApp);
                ViewBag.lvAppList = tblLvAppGateway.GetVwLvAppListIssBy(System.Web.HttpContext.Current.Session["LogInId"].ToString());
                System.Web.HttpContext.Current.Session["NewApp"] = tblLvAppGateway.GetNewAppCountIssBy(System.Web.HttpContext.Current.Session["LogInId"].ToString());
            }
            if (System.Web.HttpContext.Current.Session["Auth"].ToString() == "AppBy")
            {
                ViewBag.alert = tblLvAppGateway.ApproveLeaveRem(tblLvApp);
                ViewBag.lvAppList = tblLvAppGateway.GetVwLvAppListAppBy(System.Web.HttpContext.Current.Session["LogInId"].ToString());
                System.Web.HttpContext.Current.Session["NewApp"] = tblLvAppGateway.GetNewAppCountAppBy(System.Web.HttpContext.Current.Session["LogInId"].ToString());
            }
            return View();
        }

        //########
        //[ValidateInput(false)]
        //public ActionResult NewLeaveAppGridView()
        //{
        //    //var model = tblLvManager.GetAllLeaveApp("WHERE IssRem NOT LIKE '%Approve%' AND EmpID<>'"+ Session["LogInId"].ToString() + "'");

        //    //var model;

        //    if (System.Web.HttpContext.Current.Session["Auth"].ToString() == "IssBy")
        //    {
        //        var model = tblLvAppGateway.GetVwLvAppListIssBy(System.Web.HttpContext.Current.Session["LogInId"].ToString());
        //        return PartialView("_NewLeaveAppGridView", model);
        //    }
        //    if (System.Web.HttpContext.Current.Session["Auth"].ToString() == "AppBy")
        //    {
        //        var model = tblLvAppGateway.GetVwLvAppListAppBy(System.Web.HttpContext.Current.Session["LogInId"].ToString());
        //        return PartialView("_NewLeaveAppGridView", model);
        //    }

        //    return PartialView("_NewLeaveAppGridView", null);
        //}


        [ValidateInput(false)]
        public ActionResult NewLeaveAppGridView()
        {
            string auth = System.Web.HttpContext.Current.Session["Auth"].ToString();
            string logInId = System.Web.HttpContext.Current.Session["LogInId"].ToString();

            List<VwLvApp> model = null;

            if (auth == "IssBy")
                model = tblLvAppGateway.GetVwLvAppListIssBy(logInId);
            else if (auth == "AppBy")
                model = tblLvAppGateway.GetVwLvAppListAppBy(logInId);

            //if (model != null) FillLeaveBalance(model);

            return PartialView("_NewLeaveAppGridView", model);
        }

        private void FillLeaveBalance(List<VwLvApp> list)
        {
            var balances = new Dictionary<string, LeaveBalance>();

            // Run the procedure once per employee, not once per leave row
            foreach (string empId in list.Select(x => x.EmpID).Distinct())
            {
                try
                {
                    tblLvManager.ProcLeaveBalance(empId, DateTime.Today, DateTime.Today, "");
                    balances[empId] = tblLvManager.GetLeaveBalanceById(empId);
                }
                catch
                {
                    // One bad employee shouldn't break the whole grid
                    balances[empId] = null;
                }
            }

            foreach (var item in list)
            {
                LeaveBalance b;
                if (!balances.TryGetValue(item.EmpID, out b) || b == null) continue;

                switch (item.LType)
                {
                    case "CL": item.Balance = b.CLB; break;
                    case "SL": item.Balance = b.SLB; break;
                    case "EL": item.Balance = b.ELB; break;
                    case "ML": item.Balance = b.MLB; break;
                    case "OL": item.Balance = b.OLB; break;
                    case "LWP": item.Balance = b.LWPB; break;
                }
                //item.BalanceAfter = item.Balance - item.ApDay;
            }
        }

        [HttpGet]
        public ActionResult LeaveBalance(string empId)
        {
            ViewBag.empDetails = tblEmpManager.GettblEmpById(empId);

            tblLvManager.ProcLeaveBalance(empId, DateTime.Today, DateTime.Today, "");
            LeaveBalance leaveBalance = new LeaveBalance();
            leaveBalance = tblLvManager.GetLeaveBalanceById(empId);
            ViewBag.leaveBalance = leaveBalance;
            ViewBag.leaveDetails = tblLvManager.GetAllLeaveByEmpId(empId);
            ViewBag.types = GetLeaveTypes();
            return View(new tblLv());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Cancel(decimal id)
        {
            string empId = System.Web.HttpContext.Current.Session["LogInId"].ToString();
            TempData["alert"] = tblLvAppGateway.CancelLeave(id, empId);
            return RedirectToAction("Index");
        }

    }
}