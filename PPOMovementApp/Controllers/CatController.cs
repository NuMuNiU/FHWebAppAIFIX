using System.Web.Mvc;
using HRMApp.Manager;
using HRMApp.Models;

namespace HRMApp.Controllers
{
    public class CatController : Controller
    {

        CatManager catManager;

        public CatController()
        {
            catManager = new CatManager();
        }

        public ActionResult Index()
        {
            if ((string)System.Web.HttpContext.Current.Session["logged"] != "Y")
            {
                return RedirectToAction("AccessDenied", "LogInUser");
            }

            return View(catManager.GetAllCat());
        }

        [HttpGet]
        public ActionResult Save()
        {
            if ((string)System.Web.HttpContext.Current.Session["logged"] != "Y")
            {
                return RedirectToAction("AccessDenied", "LogInUser");
            }

            ViewBag.catList = catManager.GetAllCat();
            return View();
        }

        [HttpPost]
        public ActionResult Save(Cat cat, string submit)
        {
            if ((string)System.Web.HttpContext.Current.Session["logged"] != "Y")
            {
                return RedirectToAction("AccessDenied", "LogInUser");
            }

            if (submit == "Save")
            {
                ViewBag.alert = catManager.Save(cat);
            }
            if (submit == "Edit")
            {
                ViewBag.alert = catManager.Edit(cat);
            }
            if (submit == "Delete")
            {
                ViewBag.alert = catManager.Delete(cat.ID);
            }

            ViewBag.catList = catManager.GetAllCat();
            return View();
        }

        [HttpGet]
        public ActionResult Edit()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Edit(Cat cat)
        {
            ViewBag.alert = catManager.Edit(cat);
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
            ViewBag.alert = catManager.Delete(iD);
            return View();
        }

        public ActionResult GetCatById(int iD)
        {
            return View(catManager.GetCatById(iD));
        }

    }
}