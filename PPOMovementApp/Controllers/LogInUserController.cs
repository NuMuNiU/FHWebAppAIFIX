using System.Collections.Generic;
using System.Web.Mvc;
using HRMApp.Gateway;
using HRMApp.Manager;
using HRMApp.Models;

namespace HRMApp.Controllers
{
    public class LogInUserController : Controller
    {
        private LogInUserManager logInUserManager;
        private MovementManager movementManager;
        private tblLvManager tblLvManager = new tblLvManager();
        private TblLvAppAuthGateway tblLvAppAuthGateway;
        private TblLvAppGateway tblLvAppGateway;

        public LogInUserController()
        {
            logInUserManager = new LogInUserManager();
            movementManager = new MovementManager();
            tblLvManager = new tblLvManager();
            tblLvAppAuthGateway = new TblLvAppAuthGateway();
            tblLvAppGateway = new TblLvAppGateway();
        }

        public ActionResult Index()
        {
            return View();
        }

        //public ActionResult LogIn()
        //{
        //    return View(new LogInUser());
        //}

        /// Alert if Pass is 123
        public ActionResult LogIn()
        {
            if (TempData["alert"] != null)
                ViewBag.alert = TempData["alert"];

            return View(new LogInUser());
        }

        [HttpPost]
        public ActionResult LogIn(LogInUser logInUser)
        {
            ViewBag.alert = logInUserManager.LogIn(logInUser);

            //System.Web.HttpContext.Current.Session.Clear();

            LogInUser loggedUser = new LogInUser();
            loggedUser = logInUserManager.UserInformation(logInUser);

            if (ViewBag.alert.Type == "success")
            {
                System.Web.HttpContext.Current.Session["UserId"] = loggedUser.UserId;
                System.Web.HttpContext.Current.Session["LogInId"] = loggedUser.LogInId;
                System.Web.HttpContext.Current.Session["UserName"] = loggedUser.UserName;
                System.Web.HttpContext.Current.Session["UserType"] = loggedUser.UserType;
                System.Web.HttpContext.Current.Session["logged"] = "Y";

                if (loggedUser.UserType == "Management")
                {
                    bool isIssuer = tblLvAppGateway.IsAuthority(loggedUser.LogInId, "IssBy");
                    bool isApprover = tblLvAppGateway.IsAuthority(loggedUser.LogInId, "AppBy");
                    
                    //bool isIssuer = tblLvAppAuthGateway.IsExist("IssBy='" + loggedUser.LogInId + "'");
                    //bool isApprover = tblLvAppAuthGateway.IsExist("AppBy='" + loggedUser.LogInId + "'");

                    var isBoth = System.Web.HttpContext.Current.Session["Both"] = (isIssuer && isApprover) ? "Y" : "N";

                    if (isIssuer)
                    {
                        // Issuers, and people who are both, work from the issuer list
                        System.Web.HttpContext.Current.Session["Auth"] = "IssBy";
                        System.Web.HttpContext.Current.Session["NewApp"] = tblLvAppGateway.GetNewAppCountIssBy(loggedUser.LogInId);
                    }
                    if (isApprover)
                    {
                        System.Web.HttpContext.Current.Session["Auth"] = "AppBy";
                        System.Web.HttpContext.Current.Session["NewApp"] = tblLvAppGateway.GetNewAppCountAppBy(loggedUser.LogInId);
                    }

                    if (isBoth == "Y")
                    {
                        // Issuers, and people who are both, work from the issuer list
                        System.Web.HttpContext.Current.Session["Auth"] = "IssBy";
                        System.Web.HttpContext.Current.Session["NewApp"] = tblLvAppGateway.GetNewAppCountIssBy(loggedUser.LogInId);

                    }

                }
            }

            // default password: force a change before anything else
            if (logInUser.LogInPassword == "123")
            {
                System.Web.HttpContext.Current.Session["MustChange"] = "Y";
                return RedirectToAction("ChangePassword");
            }

            return View();
        }

        public ActionResult LogOut()
        {
            System.Web.HttpContext.Current.Session.Clear();
            RedirectToAction(LogIn().ToString());
            return View();
        }

        //[HttpGet]
        //public ActionResult ChangePassword()
        //{
        //    if ((string)Session["logged"] != "Y")
        //    {
        //        return RedirectToAction("AccessDenied", "LogInUser");
        //    }

        //    return View();
        //}


        ///explain why the user landed here:
        [HttpGet]
        public ActionResult ChangePassword()
        {
            if ((string)Session["logged"] != "Y")
                return RedirectToAction("AccessDenied", "LogInUser");

            if ((string)Session["MustChange"] == "Y")
                ViewBag.alert = new Alert("warning", "Your password is the default password. Please change it to continue.");

            return View();
        }


        //[HttpPost]
        //public ActionResult ChangePassword(LogInUser logInUser)
        //{
        //    if ((string)Session["logged"] != "Y")
        //    {
        //        return RedirectToAction("AccessDenied", "LogInUser");
        //    }

        //    logInUser.UserId = (int)Session["UserId"];
        //    logInUser.LogInId = Session["LogInId"].ToString();

        //    ViewBag.alert = logInUserManager.ChangePassword(logInUser);

        //    return View();
        //}



        [HttpPost]
        public ActionResult ChangePassword(LogInUser logInUser)
        {
            if ((string)Session["logged"] != "Y")
                return RedirectToAction("AccessDenied", "LogInUser");

            // otherwise the user would be sent back here on every login
            if (logInUser.LogInPassword == "123")
            {
                ViewBag.alert = new Alert("warning", "New password cannot be the default password.");
                return View();
            }

            logInUser.UserId = (int)Session["UserId"];
            logInUser.LogInId = Session["LogInId"].ToString();

            var alert = logInUserManager.ChangePassword(logInUser);

            if (alert.Type == "success")
            {
                Session.Clear();   // log the user out
                TempData["alert"] = new Alert("success", "Password changed successfully. Please log in with your new password.");
                return RedirectToAction("LogIn");
            }

            ViewBag.alert = alert;
            return View();
        }


        public ActionResult AccessDenied()
        {
            return View();
        }

        public ActionResult GetAllUser()
        {
            if ((string)Session["logged"] != "Y")
            {
                return RedirectToAction("AccessDenied", "LogInUser");
            }

            return View(logInUserManager.GetAllLogInUser());
        }

        [HttpGet]
        public ActionResult Save()
        {
            if ((string)Session["logged"] != "Y")
            {
                return RedirectToAction("AccessDenied", "LogInUser");
            }

            ViewBag.userList = logInUserManager.GetAllLogInUser();
            ViewBag.typeList = UserTypeList();
            return View(new LogInUser());
        }

        [HttpPost]
        public ActionResult Save(LogInUser logInUser, string submit)
        {
            if ((string)Session["logged"] != "Y")
            {
                return RedirectToAction("AccessDenied", "LogInUser");
            }

            if (submit == "Save")
            {
                ViewBag.alert = logInUserManager.Save(logInUser);
            }
            if (submit == "Edit")
            {
                ViewBag.alert = logInUserManager.Edit(logInUser);
            }
            if (submit == "Delete")
            {
                ViewBag.alert = logInUserManager.Delete(logInUser.UserId);
            }
            if (submit == "Reset Password")
            {
                ViewBag.alert = logInUserManager.ResetPassword(logInUser.LogInId);
            }

            ViewBag.userList = logInUserManager.GetAllLogInUser();
            ViewBag.typeList = UserTypeList();

            return View();
        }
        public List<SelectListItem> UserTypeList()
        {
            return new List<SelectListItem>()
            {
                new SelectListItem()
                {
                    Text = "Admin",
                    Value = "Admin"
                },

                new SelectListItem()
                {
                    Text = "Management",
                    Value = "Management"
                },

                new SelectListItem()
                {
                Text = "User",
                Value = "User"
            }

            };
        }

        [HttpGet]
        public ActionResult Edit()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Edit(LogInUser logInUser)
        {
            ViewBag.alert = logInUserManager.Edit(logInUser);
            //RedirectToAction("GetAllUser");
            return View();
        }

        [HttpGet]
        public ActionResult Delete()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Delete(int userId)
        {
            ViewBag.alert = logInUserManager.Delete(userId);
            RedirectToAction("GetAllUser");
            return View();
        }

        public ActionResult GetLogInUserById(int userId)
        {
            return View(logInUserManager.GetLogInUserById(userId));
        }

    }
}