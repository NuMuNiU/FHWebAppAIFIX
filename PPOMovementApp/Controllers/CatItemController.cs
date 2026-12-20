using System.Web.Mvc;
using HRMApp.Manager;
using HRMApp.Models;

namespace HRMApp.Controllers
{
    public class CatItemController : Controller
    {
        CatItemManager catItemManager;
        private CatManager catManager;

        public CatItemController()
        {
            catItemManager = new CatItemManager();

            catManager= new CatManager();
        }

        public ActionResult Index()
        {
            if ((string)System.Web.HttpContext.Current.Session["logged"] != "Y")
            {
                return RedirectToAction("AccessDenied", "LogInUser");
            }

            return View(catItemManager.GetAllCatItem());
        }

        [HttpGet]
        public ActionResult Save()
        {

            if ((string)System.Web.HttpContext.Current.Session["logged"] != "Y")
            {
                return RedirectToAction("AccessDenied", "LogInUser");
            }

            ViewBag.itemList = catItemManager.GetAllCatItem();
            ViewBag.catList = catManager.GetAllCat();

            return View();
        }

        [HttpPost]
        public ActionResult Save(CatItem catItem, string submit)
        {
            if ((string)System.Web.HttpContext.Current.Session["logged"] != "Y")
            {
                return RedirectToAction("AccessDenied", "LogInUser");
            }


            if (submit == "Save")
            {
                ViewBag.alert = catItemManager.Save(catItem);
            }
            if (submit == "Edit")
            {
                ViewBag.alert = catItemManager.Edit(catItem);
            }
            if (submit == "Delete")
            {
                ViewBag.alert = catItemManager.Delete(catItem.ID);
            }

            ViewBag.itemList = catItemManager.GetAllCatItem();
            ViewBag.catList = catManager.GetAllCat();

            return View();
        }

        [HttpGet]
        public ActionResult Edit()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Edit(CatItem catItem)
        {
            ViewBag.alert = catItemManager.Edit(catItem);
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
            ViewBag.alert = catItemManager.Delete(iD);
            return View();
        }

        public ActionResult GetCatItemById(int iD)
        {
            return View(catItemManager.GetCatItemById(iD));
        }

    }
}