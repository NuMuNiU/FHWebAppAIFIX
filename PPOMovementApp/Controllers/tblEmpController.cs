using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CrystalDecisions.CrystalReports.Engine;
using HRMApp.Gateway;
using HRMApp.Manager;
using HRMApp.Models;

namespace HRMApp.Controllers
{
    public class tblEmpController : Controller
    {
        // GET: tblEmp
        private tblEmpManager empManager;
        private tblLvManager tblLvManager;
        private TblAttManager tblAttManager;
        tblEmpGateway empGateway;
        public tblEmpController()
        {
            empManager = new tblEmpManager();
            tblLvManager= new tblLvManager();
            tblAttManager= new TblAttManager();
            empGateway = new tblEmpGateway();
            //System.Web.HttpContext.Current.Session["NewApp"] = tblLvManager.GetNewAppCount();
        }

        public ActionResult Index()
        {
            return View(empManager.GettblEmpById(Session["LogInId"].ToString()));
        }

        public ActionResult EmpList()
        {
            return View();
        }

        [HttpGet]
        public ActionResult EmpToUser()
        {
            return View();
        }

        [HttpPost]
        public ActionResult EmpToUser(string selected)
        {
            ViewBag.alert = empManager.EmpToUser(selected);
            return View();
        }

        [ValidateInput(false)]
        public ActionResult GridViewEmpList()
        {
            var model = empManager.GetAlltblEmp("WHERE Act='Y'");
            return PartialView("_GridViewEmpList", model);
        }

        [ValidateInput(false)]
        public ActionResult EmpToUserGridView()
        {
            var model = empManager.GetAlltblEmp("WHERE Act='Y' AND EmpID NOT IN (SELECT LogInId FROM LogInUser)");
            return PartialView("_EmpToUserGridView", model);
        }

        //[HttpGet]
        //public ActionResult JobCard()
        //{
        //    return View(new tblLv());
        //}
        //[HttpGet]
        //public ActionResult JobCard(bool showEmpDropdown = false)
        //{
        //    ViewBag.EmpList = from p in empGateway.GetAlltblEmp("WHERE Act='Y'").ToList()
        //                      select new
        //                      {
        //                          EmpID = p.EmpID,
        //                          EmpName = p.EmpID + " -- " + p.EmpName + " -- " + p.Sect
        //                      };

        //    ViewBag.ShowEmpDropdown = showEmpDropdown;
        //    return View();
        //}


        [HttpGet]
        public ActionResult JobCard(bool showEmpDropdown = false)
        {
            ViewBag.ShowEmpDropdown = showEmpDropdown;

            if (showEmpDropdown)
            {
                // the logged-in user's own section
                var me = empGateway.GettblEmpById(Session["LogInId"].ToString());

                ViewBag.EmpList = empGateway.GetEmpListBySect(me.Sect)
                    .Select(p => new
                    {
                        EmpID = p.EmpID,
                        EmpName = p.EmpID + " -- " + p.EmpName + " -- " + p.Sect
                    }).ToList();
            }

            return View();
        }

        //[HttpPost]
        //public ActionResult JobCard(string ApFrmDt, string ApToDt)
        //{
        //    //System.Web.HttpContext.Current.Session["rptSource"] = tblAttManager.GetJobCard(Session["LogInId"].ToString(), ApFrmDt, ApToDt);

        //    //System.Web.HttpContext.Current.Session["rptFile"] = ("~/Reports/CrptJobCard.rpt");

        //    ////VirtualPathUtility.ToAbsolute("~/Reports/ReportView.aspx");

        //    //return Redirect("~/Reports/ReportView.aspx");
        //    ////return Redirect("~/Reports/WebForm1.aspx");

        //    //List<Customer> allCustomer = new List<Customer>();
        //    //allCustomer = context.Customers.ToList();

        //    ReportDocument rd = new ReportDocument();
        //    //rd.Load(Path.Combine(Server.MapPath("~/CrystalReports"), "ReportCustomer.rpt"));
        //    rd.Load(Path.Combine(Server.MapPath("~/Reports"), "CrptJobCard.rpt"));

        //    rd.SetDataSource(tblAttManager.GetJobCard(Session["LogInId"].ToString(), ApFrmDt, ApToDt));

        //    Response.Buffer = false;
        //    Response.ClearContent();
        //    Response.ClearHeaders();

        //    Stream stream = rd.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
        //    stream.Seek(0, SeekOrigin.Begin);
        //    //return File(stream, "application/pdf", "JobCard.pdf");
        //    return File(stream, "application/pdf");
        //}

        [HttpPost]
        public ActionResult JobCard(string empID = null, string ApFrmDt = null, string ApToDt = null)
        {
            string loginId = Session["LogInId"].ToString();
            string employeeId = string.IsNullOrEmpty(empID) ? loginId : empID;

            if (employeeId != loginId)
            {
                // plain users may only see their own card
                if ((string)Session["UserType"] == "User")
                    return new HttpStatusCodeResult(403);

                // others only for employees of their own section
                var me = empGateway.GettblEmpById(loginId);
                var chosen = empGateway.GettblEmpById(employeeId);
                if (string.IsNullOrEmpty(me.Sect) || me.Sect != chosen.Sect)
                    return new HttpStatusCodeResult(403);
            }

            ReportDocument rd = new ReportDocument();
            try
            {
                rd.Load(Path.Combine(Server.MapPath("~/Reports"), "CrptJobCard.rpt"));
                rd.SetDataSource(tblAttManager.GetJobCard(employeeId, ApFrmDt, ApToDt));

                Response.Buffer = false;
                Response.ClearContent();
                Response.ClearHeaders();

                Stream stream = rd.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
                stream.Seek(0, SeekOrigin.Begin);
                return File(stream, "application/pdf");//, "JobCard-" + employeeId + ".pdf");
            }
            finally
            {
                rd.Close();
                rd.Dispose();
            }
        }
    }
}