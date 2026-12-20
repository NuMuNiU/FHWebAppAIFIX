using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CrystalDecisions.CrystalReports.Engine;
using HRMApp.Manager;

namespace HRMApp.Reports
{
    public partial class ReportView : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //InvoiceDtSet rptSource = (InvoiceDtSet)System.Web.HttpContext.Current.Session["rptSource"];

            //tblEmpManager tblEmpManager = new tblEmpManager();

            //dynamic rptSource=tblEmpManager.GetAlltblEmp();

            dynamic rptSource = System.Web.HttpContext.Current.Session["rptSource"];
            string rptFile = System.Web.HttpContext.Current.Session["rptFile"].ToString();

            ReportDocument rptDoc = new ReportDocument();
            // Your .rpt file path will be below
            //rptDoc.Load(Server.MapPath("~/Reports/CrystalReport1.rpt"));

            rptDoc.Load(Server.MapPath(rptFile));

            //set dataset to the report viewer.
            rptDoc.SetDataSource(rptSource);
            CrystalReportViewer1.ReportSource = rptDoc;
        }

        protected void CrystalReportViewer1_Init(object sender, EventArgs e)
        {

        }
    }
}