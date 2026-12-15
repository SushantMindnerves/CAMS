using CAMS.ActionFilters;
using CAMS.BAL;
using CAMS.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Mvc;

namespace CAMS.Controllers
{
    public class PunchController : Controller
    {
        /// <summary>
        /// show list of manual punches
        /// </summary>
        /// <returns></returns>
        [LoginActionFilter]
        public ActionResult List()
        {
            PunchBAL punchObj = new PunchBAL();
            LoginModel _loginModel = (LoginModel)HttpContext.Session["__userDetails"];//uncomment id use session
            //LoginModel _loginModel = (new JavaScriptSerializer()).Deserialize<LoginModel>(Request.Cookies["_userDetails"].Value);//comment if don't required cookies
            List<PunchModel> punchlist = new List<PunchModel>();
            var dt = punchObj.getPunchList(_loginModel.DomainID);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    PunchModel punch = new PunchModel();
                    punch.PunchId = Convert.ToInt32(dr["Id"]);
                    if (!(dr["PunchDate"] == null || dr["PunchDate"].ToString() == ""))
                        punch.PunchDate = Convert.ToDateTime(dr["PunchDate"]);
                    punch.PunchTime = dr["PunchTime"].ToString();
                    punch.SystemTime = dr["SystemTime"].ToString();
                    if(!(dr["DiffInMin"] == null || dr["DiffInMin"].ToString() == ""))
                        punch.DiffInMinute = Convert.ToInt32(dr["DiffInMin"]);
                    punch.Reason = dr["Reason"].ToString();
                    punch.Type = dr["Type"].ToString();
                    punch.status = dr["status"].ToString();
                    punch.ApprovedBy = dr["ApprovedBy"].ToString();
                    punchlist.Add(punch);
                }
            }
            return View(punchlist);
        }

        /// <summary>
        /// open a view for new punch details
        /// </summary>
        /// <returns></returns>
        [LoginActionFilter]
        public ActionResult Add()
        {
            return View();
        }

        [HttpPost]
        [LoginActionFilter]
        public ActionResult Save(FormCollection Frm)
        {
            LoginModel loginDetails = (LoginModel)HttpContext.Session["__userDetails"];//uncomment id use session
            //LoginModel loginDetails = (new JavaScriptSerializer()).Deserialize<LoginModel>(Request.Cookies["_userDetails"].Value);
            UserBAL Uobj = new UserBAL();
            int res = 0;
            if (Frm.AllKeys.Contains("Incheck"))
            {
                PunchModel punch = new PunchModel();
                punch.DomainId = loginDetails.DomainID;
                punch.PunchDate = Convert.ToDateTime(Frm["PunchDate"]);
                punch.Type = "In";
                punch.PunchTime = Frm["InTime"];
                punch.Reason = Frm["Reason"];
                punch.status = "Pending";
                res = Uobj.AddManualPunch(punch);
            }
            if (Frm.AllKeys.Contains("Outcheck"))
            {
                PunchModel punch = new PunchModel();
                punch.DomainId = loginDetails.DomainID;
                punch.PunchDate = Convert.ToDateTime(Frm["PunchDate"]);
                punch.Type = "Out";
                punch.PunchTime = Frm["OutTime"];
                punch.Reason = Frm["Reason"];
                punch.status = "Pending";
                res = Uobj.AddManualPunch(punch);
            }
            if (res <= 0 && Frm.AllKeys.Contains("Outcheck"))
            {
                TempData["PunchStatus"] = "Out-Time should be greater than In-Time";
                return View("Add");
            }
            return RedirectToAction("list");
        }

        public JsonResult cancelManualPunch(string PunchId, string status)
        {
            int res=0;
            PunchBAL punchobj = new PunchBAL();
            string output = "Error";
            res = punchobj.changePunchStatus(Convert.ToInt32(PunchId), status, null);
            if (res > 0)
                output = "Success";
            return Json(output, JsonRequestBehavior.AllowGet);
        }
    }
}