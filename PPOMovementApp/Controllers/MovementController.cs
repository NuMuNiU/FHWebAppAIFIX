using System;
using System.Web.Mvc;
using HRMApp.Manager;
using HRMApp.Models;
using HRMApp.Models.ViewModels;

namespace HRMApp.Controllers
{
    public class MovementController : Controller
    {
        MovementManager movementManager;
        private LogInUserManager logInUserManager;
        private CatItemManager catItemManager;

        public MovementController()
        {
            movementManager = new MovementManager();
            logInUserManager = new LogInUserManager();
            catItemManager = new CatItemManager();
        }

        public ActionResult Index()
        {
            if ((string)Session["logged"] != "Y")
            {
                return RedirectToAction("AccessDenied", "LogInUser");
            }

            return View(movementManager.GetAllViewMovement());
        }

        public ActionResult MovementList()
        {
            if ((string)Session["logged"] != "Y")
            {
                return RedirectToAction("AccessDenied", "LogInUser");
            }

            return View();
        }

        public ActionResult MyMovementList()
        {

            if ((string)Session["logged"] != "Y")
            {
                return RedirectToAction("AccessDenied", "LogInUser");
            }

            return View();
        }

        public ActionResult MyRevMovementList()
        {
            if ((string)Session["logged"] != "Y")
            {
                return RedirectToAction("AccessDenied", "LogInUser");
            }

            return View();
        }

        [HttpGet]
        public ActionResult Save()
        {
            if ((string)Session["logged"] != "Y")
            {
                return RedirectToAction("AccessDenied", "LogInUser");
            }

            ViewBag.userList = logInUserManager.GetAllLogInUser();
            ViewBag.stsList = catItemManager.GetAllCatItemByCat("Status");
            ViewBag.enrollstsList = catItemManager.GetAllCatItemByCat("Enroll Status");
            ViewBag.reasonList = catItemManager.GetAllCatItemByCat("Reason");

            //ModelState.Clear();

            return View();
        }

        [HttpPost]
        public ActionResult Save(Movement movement)
        {
            if ((string)Session["logged"] != "Y")
            {
                return RedirectToAction("AccessDenied", "LogInUser");
            }

            movement.SentBy = (int)Session["UserId"];
            movement.RcvYN = "N";
            movement.NewYN = "Y";

            ViewBag.userList = logInUserManager.GetAllLogInUser();
            ViewBag.stsList = catItemManager.GetAllCatItemByCat("Status");
            ViewBag.enrollstsList = catItemManager.GetAllCatItemByCat("Enroll Status");
            ViewBag.reasonList = catItemManager.GetAllCatItemByCat("Reason");

            ViewBag.eid = movement.EnrollNo;

            ViewBag.alert = movementManager.Save(movement);

            if ((string)ViewBag.alert.Type == "success")
            {
                //ModelState.Clear();
            }

            System.Web.HttpContext.Current.Session["NewApp"] = movementManager.GetNewMovementCountBySentTo((int)Session["UserId"]);

            return View();
        }

        /////////////////
        [HttpGet]
        public ActionResult Send()
        {
            if ((string)Session["logged"] != "Y")
            {
                return RedirectToAction("AccessDenied", "LogInUser");
            }

            ViewBag.userList = logInUserManager.GetAllLogInUser();
            ViewBag.stsList = catItemManager.GetAllCatItemByCat("Status");
            ViewBag.enrollstsList = catItemManager.GetAllCatItemByCat("Enroll Status");
            ViewBag.reasonList = catItemManager.GetAllCatItemByCat("Reason");

            ViewBag.movementList = movementManager.GetAllViewMovementNotReceivedBySentTo(Convert.ToInt32(Session["UserId"]));
            //ModelState.Clear();

            return View();
        }

        [HttpPost]
        public ActionResult Send(Movement movement, int rcvMoveId)
        {
            if ((string)Session["logged"] != "Y")
            {
                return RedirectToAction("AccessDenied", "LogInUser");
            }

            movement.SentBy = (int)Session["UserId"];
            movement.RcvYN = "N";
            movement.NewYN = "N";

            if (movement.SentTo == movement.SentBy)
            {
                movement.RcvYN = "Y";
            }

            ViewBag.alert = movementManager.Save(movement);

            if ((string)ViewBag.alert.Type == "success")
            {
                //ModelState.Clear();
                movement.RcvYN = "Y";
                movementManager.ReceivedYes(rcvMoveId);
            }

            ViewBag.userList = logInUserManager.GetAllLogInUser();
            ViewBag.stsList = catItemManager.GetAllCatItemByCat("Status");
            ViewBag.enrollstsList = catItemManager.GetAllCatItemByCat("Enroll Status");
            ViewBag.reasonList = catItemManager.GetAllCatItemByCat("Reason");

            ViewBag.eid = movement.EnrollNo;

            ViewBag.movementList = movementManager.GetAllViewMovementNotReceivedBySentTo(Convert.ToInt32(Session["UserId"]));

            System.Web.HttpContext.Current.Session["NewApp"] = movementManager.GetNewMovementCountBySentTo((int)Session["UserId"]);

            return View();
        }
        ///////////////

        /////////////////
        [HttpGet]
        public ActionResult SentByBarcode()
        {
            if ((string)Session["logged"] != "Y")
            {
                return RedirectToAction("AccessDenied", "LogInUser");
            }

            ViewBag.userList = logInUserManager.GetAllLogInUser();
            ViewBag.stsList = catItemManager.GetAllCatItemByCat("Status");
            ViewBag.enrollstsList = catItemManager.GetAllCatItemByCat("Enroll Status");
            ViewBag.reasonList = catItemManager.GetAllCatItemByCat("Reason");

            ViewBag.EnrollNo = "";
            ViewBag.RcvFromName = "";
            ViewBag.RcvNote = "";
            ViewBag.RcvSts = "";
            ViewBag.RcvReason = "";
            ViewBag.RcvDate = "";

            ViewMovement viewMovement = new ViewMovement();
            ViewBag.viewmove = viewMovement;


            ViewBag.movementList = movementManager.GetAllViewMovementNotReceivedBySentTo(Convert.ToInt32(Session["UserId"]));
            //ModelState.Clear();

            return View();
        }

        [HttpPost]
        public ActionResult SentByBarcode(Movement movement, int rcvMoveId = 0)
        {
            if ((string)Session["logged"] != "Y")
            {
                return RedirectToAction("AccessDenied", "LogInUser");
            }

            movement.SentBy = (int)Session["UserId"];
            movement.RcvYN = "N";
            movement.NewYN = "N";

            if (movement.SentTo == movement.SentBy)
            {
                movement.RcvYN = "Y";
            }

            Alert alert = new Alert("", "");

            ViewMovement viewMovement = new ViewMovement();
            viewMovement = movementManager.GetViewMovementNotRcvByEnrollNo(Convert.ToInt32(Session["UserId"]), movement.EnrollNo);

            if (viewMovement.EnrollNo != null)
            {
                movement.RcvFrom = viewMovement.SentBy;
                movement.RcvNote = viewMovement.SentNote;
                movement.RcvSts = viewMovement.SentSts;
                movement.RcvReason = viewMovement.RcvReason;
                movement.RcvDate = viewMovement.SentDate;

                alert = movementManager.Save(movement);

                if (alert.Type == "success")
                {
                    //ModelState.Clear();
                    movement.RcvYN = "Y";
                    movementManager.ReceivedYes(viewMovement.MoveId);
                    movementManager.UpdateEnrollStatus(movement.EnrollNo, movement.EnrollSts);
                }
            }
            else
            {
                alert.Type = "warning";
                alert.Message = " Not Found In Recive List";
            }

            ViewBag.alert = alert;

            ViewBag.userList = logInUserManager.GetAllLogInUser();
            ViewBag.stsList = catItemManager.GetAllCatItemByCat("Status");
            ViewBag.enrollstsList = catItemManager.GetAllCatItemByCat("Enroll Status");
            ViewBag.reasonList = catItemManager.GetAllCatItemByCat("Reason");

            //ViewBag.viewmove = viewMovement;
            ViewBag.EnrollNo = viewMovement.EnrollNo;
            ViewBag.RcvFromName = viewMovement.SentByName;
            ViewBag.RcvNote = viewMovement.SentNote;
            ViewBag.RcvSts = viewMovement.SentSts;
            ViewBag.RcvReason = viewMovement.RcvReason;
            ViewBag.RcvDate = viewMovement.SentDate.ToString("dd-MMM-yyyy");

            if (ViewBag.RcvDate == "01-Jan-0001")
            {
                ViewBag.RcvDate = "";
            }

            ViewBag.eid = movement.EnrollNo;

            ViewBag.movementList = movementManager.GetAllViewMovementNotReceivedBySentTo(Convert.ToInt32(Session["UserId"]));

            System.Web.HttpContext.Current.Session["NewApp"] = movementManager.GetNewMovementCountBySentTo((int)Session["UserId"]);

            return View();
        }
        ///////////////

        /////////////////
        [HttpGet]
        public ActionResult SentAll()
        {
            if ((string)Session["logged"] != "Y")
            {
                return RedirectToAction("AccessDenied", "LogInUser");
            }

            ViewBag.userList = logInUserManager.GetAllLogInUser();
            ViewBag.stsList = catItemManager.GetAllCatItemByCat("Status");
            ViewBag.enrollstsList = catItemManager.GetAllCatItemByCat("Enroll Status");
            ViewBag.reasonList = catItemManager.GetAllCatItemByCat("Reason");


            ViewBag.movementList = movementManager.GetAllViewMovementNotReceivedBySentTo(Convert.ToInt32(Session["UserId"]));
            //ModelState.Clear();

            return View();
        }

        [HttpPost]
        public ActionResult SentAll(Movement movement, string selected, int rcvMoveId = 0)
        {
            if ((string)Session["logged"] != "Y")
            {
                return RedirectToAction("AccessDenied", "LogInUser");
            }

            movement.SentBy = (int)Session["UserId"];
            movement.RcvYN = "N";
            movement.NewYN = "N";

            if (movement.SentTo == movement.SentBy)
            {
                movement.RcvYN = "Y";
            }

            ViewBag.alert = movementManager.SendSelectd(movement,selected);

            if ((string)ViewBag.alert.Type == "success")
            {
                movement.RcvYN = "Y";
                movementManager.ReceivedYesSelected(selected);
                movementManager.UpdateEnrollStatusSelected(selected,movement.EnrollSts);
            }


            ViewBag.userList = logInUserManager.GetAllLogInUser();
            ViewBag.stsList = catItemManager.GetAllCatItemByCat("Status");
            ViewBag.enrollstsList = catItemManager.GetAllCatItemByCat("Enroll Status");
            ViewBag.reasonList = catItemManager.GetAllCatItemByCat("Reason");

            ViewBag.movementList = movementManager.GetAllViewMovementNotReceivedBySentTo(Convert.ToInt32(Session["UserId"]));

            System.Web.HttpContext.Current.Session["NewApp"] = movementManager.GetNewMovementCountBySentTo((int)Session["UserId"]);

            return View();
        }


        ///////////////

        [ValidateInput(false)]
        public ActionResult MyGridViewPartial()
        {
            if ((string)Session["logged"] != "Y")
            {
                return RedirectToAction("AccessDenied", "LogInUser");
            }

            var model = movementManager.GetAllSentViewMovement((int)Session["UserId"]);
            return PartialView("_MyGridViewPartial", model);
        }

        [ValidateInput(false)]
        public ActionResult MyRcvGridViewPartial()
        {
            if ((string)Session["logged"] != "Y")
            {
                return RedirectToAction("AccessDenied", "LogInUser");
            }

            var model = movementManager.GetAllReceivedViewMovement((int)Session["UserId"]);
            return PartialView("_MyRcvGridViewPartial", model);
        }

        [ValidateInput(false)]
        public ActionResult GridViewPartial()
        {
            if ((string)Session["logged"] != "Y")
            {
                return RedirectToAction("AccessDenied", "LogInUser");
            }

            var model = movementManager.GetAllViewMovement();
            return PartialView("_GridViewPartial", model);
        }
        [ValidateInput(false)]
        public ActionResult GridViewPartialSentAll()
        {
            if ((string)Session["logged"] != "Y")
            {
                return RedirectToAction("AccessDenied", "LogInUser");
            }

            var model = movementManager.GetAllViewMovementNotReceivedBySentTo(Convert.ToInt32(Session["UserId"]));
            return PartialView("_GridViewPartialSentAll", model);
        }

    }
}