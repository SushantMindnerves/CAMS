using CAMS.ActionFilters;
using CAMS.BAL;
using CAMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CAMS.Controllers
{
    public class ManagerController : Controller
    {
        [LoginActionFilter]
        // GET: Manager
        public ActionResult List()
        {
            ManagerBAL mgrobj = new ManagerBAL();
            var managers = mgrobj.getAllManager();
            return View(managers);
        }
        [LoginActionFilter]
        public ActionResult Add()
        {
            ManagerBAL mgrobj = new ManagerBAL();
            ViewBag.Roles = mgrobj.getRoles();
            return View();
        }
        [LoginActionFilter]
        public ActionResult Edit(int id)
        {
            ManagerBAL mgrObj = new ManagerBAL();
            ViewBag.Roles = mgrObj.getRoles();
            var manager = mgrObj.getManager(id);
            return View("add",manager);
        }
        [LoginActionFilter]
        public ActionResult Save(Manager mgr)
        {
            int res = 0;
            ManagerBAL mgrobj = new ManagerBAL();
            res = mgrobj.AddEditManagerDetails(mgr);
            if (res > 0)
                TempData["msg"] = "Add Success";
            return RedirectToAction("list","Manager");
        }
        [LoginActionFilter]
        public ActionResult Update(Manager mgr)
        {
            int res = 0;
            ManagerBAL mgrobj = new ManagerBAL();
            res = mgrobj.AddEditManagerDetails(mgr);
            if (res > 0)
                TempData["msg"] = "Update Success";
            return RedirectToAction("list", "Manager");
        }

        public JsonResult changeStatus(int MangerId)
        {
            string output = "Error";
            ManagerBAL manBal = new ManagerBAL();
            var res = manBal.changeManagerStatus(MangerId);
            if (res > 0)
                output = "Success";
            return Json(output, JsonRequestBehavior.AllowGet);
        }
    }
}