using CAMS.ActionFilters;
using CAMS.BAL;
using CAMS.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CAMS.Controllers
{
    public class ContractorController : Controller
    {
        // GET: Contractor
        [LoginActionFilter]
        public ActionResult List()
        {
            ContractorBAL conBAL = new ContractorBAL();
            var contractors = conBAL.GetAllContractorList();
            return View(contractors);
        }

        [LoginActionFilter]
        public ActionResult Add()
        {
            LoginModel LoginDetails = (LoginModel)HttpContext.Session["__userDetails"];
            DropDownBind();
            return View();
        }

        [LoginActionFilter]
        public ActionResult Edit(int id)
        {
            ContractorBAL conBAL = new ContractorBAL();
            var contractor = conBAL.GetContractor(id);
            DropDownBind();
            return View("add", contractor);
        }

        [LoginActionFilter]
        public ActionResult Save(Contractor contract)
        {
            int res = 0;
            ContractorBAL conBAL = new ContractorBAL();
            res = conBAL.AddOREditContractor(contract);
            if (res > 0)
                TempData["Msg"] = "Added Successfully";
            else
                TempData["Msg"] = "Error during Save";
            return RedirectToAction("List", "Contractor");
        }

        [LoginActionFilter]
        public ActionResult Update(Contractor contract)
        {
            int res = 0;
            ContractorBAL conBAL = new ContractorBAL();
            res=conBAL.AddOREditContractor(contract);
            if (res > 0)
                TempData["Msg"] = "Update Successfully";
            else
                TempData["Msg"] = "Error during Update";
            return RedirectToAction("List","Contractor");
        }

        [LoginActionFilter]
        public JsonResult changeStatus(int id)
        {
            string output = "Error";
            ContractorBAL conBal = new ContractorBAL();
            var res = conBal.changeContractorStatus(id);
            if (res > 0)
                output = "Success";
            return Json(output, JsonRequestBehavior.AllowGet);
        }
        private void DropDownBind()
        {
            ContractorBAL conBAL = new ContractorBAL();
            ReportBAL ReportBAL = new ReportBAL();
            DataSet dt = conBAL.GetAllManagerList();
            List<SelectListItem> RManager = new List<SelectListItem>();
            List<SelectListItem> SManager = new List<SelectListItem>();
            List<SelectListItem> TManager = new List<SelectListItem>();
            List<SelectListItem> TeamList = new List<SelectListItem>();
            if (dt.Tables.Count > 0)
            {
                if (dt.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Tables[0].Rows)
                    {
                        RManager.Add(new SelectListItem { Value = dr["DomainId"].ToString(), Text = dr["Name"].ToString() });
                    }
                }
                if (dt.Tables[1].Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Tables[1].Rows)
                    {
                        SManager.Add(new SelectListItem { Value = dr["DomainId"].ToString(), Text = dr["Name"].ToString() });
                    }
                }
                if (dt.Tables[2].Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Tables[2].Rows)
                    {
                        TManager.Add(new SelectListItem { Value = dr["DomainId"].ToString(), Text = dr["Name"].ToString() });
                    }
                }
                if (dt.Tables[3].Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Tables[3].Rows)
                    {
                        TeamList.Add(new SelectListItem { Value = dr["Name"].ToString(), Text = dr["Name"].ToString() });
                    }
                }
            }
            List<SelectListItem> Ustatus = new List<SelectListItem>();
            Ustatus.Add(new SelectListItem { Text="Active", Value = 1.ToString(), Selected=true });
            Ustatus.Add(new SelectListItem { Text = "In-Active", Value = 0.ToString() });
            ViewBag.ReportManger = RManager;
            ViewBag.VerifyManager = SManager;
            ViewBag.ReviewManager = TManager;
            ViewBag.TeamList = TeamList;
            ViewBag.CompanyList = ReportBAL.getComapnyVendorsList(null);
            ViewBag.CStatus = Ustatus;
        }
    }
}