using CAMS.BAL;
using CAMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CAMS.Controllers
{
    public class CompanyController : Controller
    {
        // GET: Company
        public ActionResult List()
        {
            CompanyBAL CompObj = new CompanyBAL();
            var companies = CompObj.GetAllVendorCompany();
            return View(companies);
        }

        public ActionResult Add()
        {
            return View();
        }

        public ActionResult Edit(int id)
        {
            CompanyBAL CompObj = new CompanyBAL();
            var company = CompObj.GetVendorCompany(id);
            return View("add",company);
        }

        public ActionResult Save(Company comp)
        {
            int res = 0;
            CompanyBAL CompObj = new CompanyBAL();
            res = CompObj.AddEditVendorCompany(comp);
            if (res > 0)
                TempData["msg"] = "Added Success";
            return RedirectToAction("list");
        }

        public ActionResult Update(Company comp)
        {
            int res = 0;
            CompanyBAL CompObj = new CompanyBAL();
            res = CompObj.AddEditVendorCompany(comp);
            if (res > 0)
                TempData["msg"] = "Added Success";
            return RedirectToAction("list");
        }
    }
}