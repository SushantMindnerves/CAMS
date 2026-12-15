using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using CAMS.Models;
using CAMS.ActionFilters;
using System.Data;
using CAMS.BAL;
using System.Globalization;
using System.Configuration;

namespace CAMS.Controllers
{
    public class DashboardController : Controller
    {
        /// <summary>
        /// consultant and manager dashboard
        /// </summary>
        /// <returns></returns>
        [LoginActionFilter]
        public ActionResult Index()
        {
            UserBAL obj = new UserBAL();

            LoginModel LoginDetails = (LoginModel)HttpContext.Session["__userDetails"]; //un-comment if use session
            //LoginModel LoginDetails = (new JavaScriptSerializer()).Deserialize<LoginModel>(Request.Cookies["_userDetails"].Value);
            DataTable vendorReport = new DataTable();

            if (LoginDetails.RoleId == 5)
            {
                ReportBAL reportobj = new ReportBAL();
                vendorReport = reportobj.getYearReportForDashboard(DateTime.Now.Year, LoginDetails.DomainID);
                var list = reportobj.getDashboardPendingTask(LoginDetails.DomainID);
                ViewBag.NotPunch = list[0].AsEnumerable();
                ViewBag.Updates = list[1].AsEnumerable();
                ViewBag.PendingTask = list[2].AsEnumerable();
                if (list.Count > 3)
                    ViewBag.verifyReport = list[3].Rows.Count;
                return View("adminlist", vendorReport);
            }
            else
            {
                ReportBAL reportobj = new ReportBAL();
                DataTable dt = reportobj.getYearReportForDashboard(DateTime.Now.Year, LoginDetails.DomainID);
                var list = obj.GetAttendanceVendor(LoginDetails.DomainID, 0, 0, null, null);
                Attendance att = list.LastOrDefault();
                if (att != null) {
                    ViewBag.LastExitTime = att.ExitTime;
                }
                ViewBag.TodayStart = LoginDetails.startTime;
                ViewBag.LastSevenDaysAttendance = list;
                return View(dt);
            }

        }

        #region Consultant Operation
        /// <summary>
        /// complete month attendance of perticular Consultant
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        [HttpPost]
        [LoginActionFilter]
        public ActionResult attendancelist(string date,string domain, string DomainName)
        {
            LoginModel LoginDetails = (LoginModel)HttpContext.Session["__userDetails"]; //uncomment id use session
            //LoginModel LoginDetails = (new JavaScriptSerializer()).Deserialize<LoginModel>(Request.Cookies["_userDetails"].Value);//comment if don't required cookies
            int month =Convert.ToInt32(DateTime.Now.ToString("MM"));
            int year = Convert.ToInt32(DateTime.Now.ToString("yyyy"));
            ViewBag.cardheader = DomainName + " " + date;
            if (DomainName!=null)
                ViewBag.cardheader = DomainName + " | " + date;
            if (domain == null || domain == "")
                domain = LoginDetails.DomainID;
            if (date !=null)
            {
                var data = date.Split('-');
                month = DateTime.ParseExact(data[0], "MMM", CultureInfo.CurrentCulture).Month;
                year = Convert.ToInt32(data[1]);
            }
            UserBAL obj = new UserBAL();
            List<Attendance> lists = obj.GetAttendanceVendor(domain,month,year,null,null);
            return View(lists);
        }

        /// <summary>
        /// consultant attendance Date range wise
        /// </summary>
        /// <param name="StartDate"></param>
        /// <param name="EndDate"></param>
        /// <returns></returns>
        [LoginActionFilter]
        public ActionResult DateRangeAttendance(string StartDate, string EndDate)
        {
            UserBAL obj = new UserBAL();
            LoginModel LoginDetails = (LoginModel)HttpContext.Session["__userDetails"]; //uncomment id use session
            var lists = obj.GetAttendanceVendor(LoginDetails.DomainID, 0, 0, StartDate, EndDate);
            return PartialView(lists);
        }

        /// <summary>
        /// capture stop working time
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [LoginActionFilter]
        public JsonResult StopWorkingHour()
        {
            string output = "";
            UserBAL obj = new UserBAL();
            if (HttpContext.Session["__userDetails"] != null)
            {
                LoginModel loginDetails = (LoginModel)HttpContext.Session["__userDetails"]; //uncomment if use session
                //LoginModel loginDetails = (new JavaScriptSerializer()).Deserialize<LoginModel>(Request.Cookies["_userDetails"].Value);
                var res = obj.InsertWorkingStopTime(loginDetails.DomainID);
                if (res.Rows.Count != 0)
                {
                    if (!(res.Rows[0]["WorkingHour"] == null || res.Rows[0]["WorkingHour"].ToString() == ""))
                    {
                         int WHrInMin = Convert.ToInt32(ConfigurationManager.AppSettings["WHrInMin"].ToString());
                        if (Convert.ToInt32(res.Rows[0]["WorkingHour"])<WHrInMin)
                            output = "Your End Time is " + res.Rows[0]["EndTime"] + " <br/><b style='color:red;'>Today's working hour - " + TimeSpan.FromMinutes(Convert.ToInt32(res.Rows[0]["WorkingHour"])) + " </b>";
                        else
                            output = "Your End Time is " + res.Rows[0]["EndTime"] + " <br/><b>Today's working hour - " + TimeSpan.FromMinutes(Convert.ToInt32(res.Rows[0]["WorkingHour"])) + " </b>";
                    }
                    else
                        output = "Your End Time is " + res.Rows[0]["EndTime"];
                }
            }
            else
            {
                output = "Session Expire";
            }
            return Json(output, JsonRequestBehavior.AllowGet);
        }
        #endregion
    }
}