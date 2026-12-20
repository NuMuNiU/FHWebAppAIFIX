using HRMApp.Gateway;
using HRMApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;

namespace HRMApp.Controllers
{
    public class CompanyController : Controller
    {
        CompanyGateway companyGateway;

        public CompanyController()
        {
            System.Web.HttpContext.Current.Session.Clear();
            System.Web.HttpContext.Current.Session["dbn"] = WebConfigurationManager.AppSettings["db"]; ;

            companyGateway = new CompanyGateway();
        }

        public ActionResult Index(string condition = "")
        {
            //if ((string)Session["logged"] != "Y")
            //{
            //    return RedirectToAction("AccessDenied", "LogInUser");
            //}
            List<Company> companyList = companyGateway.GetCompanyList(condition);
            return View(companyList);
        }

        [HttpGet]
        public ActionResult Select(string condition = "")
        {
            //if ((string)Session["logged"] != "Y")
            //{
            //    return RedirectToAction("AccessDenied", "LogInUser");
            //}
            List<Company> companyList = companyGateway.GetCompanyList(condition);
            ViewBag.companyList = companyList;
            return View(new Company());
        }

        [HttpPost]
        public ActionResult Select(Company company, string submit, string condition = "")
        {
            if (submit == "Select")
            {
                Company newCompany = new Company();
                newCompany = companyGateway.GetCompany(company.CompId);

                if (newCompany != null)
                {
                    System.Web.HttpContext.Current.Session.Clear();
                    System.Web.HttpContext.Current.Session["dbn"] = newCompany.DBN;
                    return RedirectToAction("LogIn", "LogInUser");
                }
                else
                {
                    Alert alert = new Alert("warning", "Compcern Not Selected");
                    ViewBag.alert = alert;
                }
            }
            List<Company> companyList = companyGateway.GetCompanyList(condition);
            ViewBag.companyList = companyList;
            return View(new Company());
        }

        [HttpGet]
        public ActionResult Save(string condition = "")
        {
            if ((string)Session["logged"] != "Y")
            {
                return RedirectToAction("AccessDenied", "LogInUser");
            }
            ViewBag.companyList = companyGateway.GetCompanyList(condition);
            return View();
        }

        [HttpPost]
        public ActionResult Save(Company company, string submit, string condition = "")
        {
            if ((string)Session["logged"] != "Y")
            {
                return RedirectToAction("AccessDenied", "LogInUser");
            }
            if (submit == "Save")
            {
                ViewBag.alert = companyGateway.Save(company);
            }
            if (submit == "Edit")
            {
                ViewBag.alert = companyGateway.Edit(company, condition);
            }
            if (submit == "Delete")
            {
                ViewBag.alert = companyGateway.Delete(company.CompId, condition);
            }
            condition = "";
            ViewBag.companyList = companyGateway.GetCompanyList(condition);
            return View();
        }

        public ActionResult GetCompany(int compId, string condition = "")
        {
            if ((string)Session["logged"] != "Y")
            {
                return RedirectToAction("AccessDenied", "LogInUser");
            }
            Company company = companyGateway.GetCompany(compId, condition);
            return View(company);
        }
    }
}