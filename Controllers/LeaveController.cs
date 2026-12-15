using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CAMS.Models;
using CAMS.ActionFilters;
using CAMS.BAL;
using System.Web.Script.Serialization;
using System.Data;

namespace CAMS.Controllers
{
    public class LeaveController : Controller
    {
        #region Consultant Operation
        /// <summary>
        /// Consultant and Manager leave manage list
        /// </summary>
        /// <returns></returns>
        [LoginActionFilter]
        public ActionResult List()
        {
            LeaveBAL obj = new LeaveBAL();
            LoginModel loginDetails = (LoginModel)HttpContext.Session["__userDetails"];//uncomment id use session
            //LoginModel loginDetails = (new JavaScriptSerializer()).Deserialize<LoginModel>(Request.Cookies["_userDetails"].Value);//comment if don't required cookies
            List<LeaveModel> lists = obj.getAllLeaves(loginDetails.DomainID);
            UserBAL uobj = new UserBAL();
            ViewBag.PunchList =  uobj.getPunchDetails(loginDetails.DomainID);
            return View(lists);
        }

        /// <summary>
        /// display page for leave request
        /// </summary>
        /// <returns></returns>
        [LoginActionFilter]
        public ActionResult Add()
        {
            LoginModel loginDetails = (LoginModel)HttpContext.Session["__userDetails"];//uncomment id use session
            //LoginModel loginDetails = (new JavaScriptSerializer()).Deserialize<LoginModel>(Request.Cookies["_userDetails"].Value);
            LeaveBAL obj = new LeaveBAL();
            Leave list = new Leave();
            List<LeaveModel> leave = new List<LeaveModel>();
            LeaveDate ftdates = new LeaveDate();
            if (TempData["Leaves"] != null)
            {
                list.LeaveDetails = TempData["Leaves"] as List<LeaveModel>;
                ftdates.LeaveFrom = DateTime.Now;
                ftdates.LeaveTo = DateTime.Now;
            }
            list.Dates = ftdates;
            ViewBag.levetypelist = obj.getListLeaveType(loginDetails.DomainID);
            return View(list);
        }

        /// <summary>
        /// check leave date is already holiday or not
        /// </summary>
        /// <param name="_leave"></param>
        /// <returns></returns>
        [HttpPost]
        [LoginActionFilter]
        public ActionResult Add(Leave _leave)
        {
            if (ModelState.IsValid)
            {
                LeaveBAL obj = new LeaveBAL();
                List<LeaveModel> _leaves = new List<LeaveModel>();
                LoginModel loginDetails = (LoginModel)HttpContext.Session["__userDetails"];//uncomment id use session
                //LoginModel loginDetails = (new JavaScriptSerializer()).Deserialize<LoginModel>(Request.Cookies["_userDetails"].Value);
                var leaveslist = obj.getHolidayslistWithinDate(_leave.Dates.LeaveFrom, _leave.Dates.LeaveTo,loginDetails.DomainID);
                while (_leave.Dates.LeaveFrom <= _leave.Dates.LeaveTo)
                {
                    LeaveModel leave = new LeaveModel();
                    leave.LeaveDate = _leave.Dates.LeaveFrom;
                    if (leaveslist.Rows.Count > 0)
                    {
                        foreach (DataRow l in leaveslist.Rows)
                        {
                            if (leave.LeaveDate == Convert.ToDateTime(l["LeaveDate"]))
                            {
                                leave.LeaveType = l["type"].ToString();
                            }
                        }
                    }
                    _leaves.Add(leave);
                    _leave.Dates.LeaveFrom = _leave.Dates.LeaveFrom.AddDays(1);
                }
                TempData["Leaves"] = _leaves;
                _leave.LeaveDetails = _leaves;
                ViewBag.levetypelist = obj.getListLeaveType(loginDetails.DomainID);
            }
            return View(_leave);
        }

        /// <summary>
        /// save leave in database
        /// </summary>
        /// <param name="_leave"></param>
        /// <returns></returns>
        [HttpPost]
        [LoginActionFilter]
        public JsonResult save(Leave _leave)
        {
            LeaveBAL obj = new LeaveBAL();
            string output="Error";
            LoginModel loginDetails = (LoginModel)HttpContext.Session["__userDetails"];//uncomment id use session
            //LoginModel loginDetails = (new JavaScriptSerializer()).Deserialize<LoginModel>(Request.Cookies["_userDetails"].Value);//comment if don't required cookies
            var res = obj.addLeave(_leave, loginDetails);
            if (res > 0)
            {
                output = "success";
                DataTable Managerdt;
                if (_leave.LeaveDetails.Count == 1)
                {
                     Managerdt = obj.getReportingManager(loginDetails.DomainID, _leave.LeaveDetails[0].LeaveDate.ToString(), _leave.LeaveDetails[0].LeaveType);
                } else {
                     Managerdt = obj.getReportingManager(loginDetails.DomainID,null,null);
                }
                if (Managerdt.Rows.Count > 0)
                {
                    string body = BAL.MailConfig.LeaveRequesteBody(Managerdt.Rows[0]["Manager"].ToString(), Managerdt.Rows[0]["Consultant"].ToString());
                    if (Managerdt.Columns.Contains("code"))
                    {
                        body = BAL.MailConfig.SelfApprovedLeaveBody(Managerdt.Rows[0]["Manager"].ToString(), Managerdt.Rows[0]["Consultant"].ToString(), Managerdt.Rows[0]["code"].ToString(), Convert.ToDateTime(Managerdt.Rows[0]["LeaveDate"]));
                    }
                    MailConfig.sendMail("CAMS Web Portal", body, Managerdt.Rows[0]["Email"].ToString(), null);
                }
            }
            return Json(output,JsonRequestBehavior.AllowGet);
        }

        #endregion

        #region Manager operation
        /// <summary>
        /// approved or reject single leave
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <param name="comment"></param>
        /// <returns></returns>
        [LoginActionFilter]
        public ActionResult changeLeaveStatus(int id, string status,string comment)
        {
            LeaveBAL obj = new LeaveBAL();
            LoginModel loginDetails = (LoginModel)HttpContext.Session["__userDetails"];//uncomment id use session
            //LoginModel loginDetails = (new JavaScriptSerializer()).Deserialize<LoginModel>(Request.Cookies["_userDetails"].Value);//comment if don't required cookies
            int res = obj.changeLeaveStatus(id,status,loginDetails.DomainID,comment);
            if (res > 0)
            {
                var consultantDetails = obj.getConsultantDeatils(id.ToString());
                if (consultantDetails.Rows.Count > 0)
                {
                    string body = BAL.MailConfig.LeaveChangeStatusBody(consultantDetails.Rows[0]["Consultant"].ToString(), consultantDetails.Rows[0]["status"].ToString());
                    MailConfig.sendMail("CAMS Web Portal", body, consultantDetails.Rows[0]["Email"].ToString(), null);
                }
                TempData["msg"] = "Leave Status Changed Successfully";
            }
            else
                TempData["msg"] = "Error during Delete leave";
            return RedirectToAction("list");
        }

        /// <summary>
        /// Approved Bulk leave
        /// </summary>
        /// <param name="bodyChk"></param>
        /// <returns></returns>
        [LoginActionFilter]
        [HttpPost]
        public ActionResult changeBulkApproved(Array bodyChk)
        {
            string status = "Approved";
            LoginModel loginDetails = (LoginModel)HttpContext.Session["__userDetails"];//uncomment id use session
            //LoginModel loginDetails = (new JavaScriptSerializer()).Deserialize<LoginModel>(Request.Cookies["_userDetails"].Value);//comment if don't required cookies
            LeaveBAL obj = new LeaveBAL();
            int res = 0;
            string ids = "";
            foreach (var i in bodyChk)
            {
                ids +=","+ i;
                res = obj.changeLeaveStatus(Convert.ToInt32(i), status, loginDetails.DomainID, null);
            }
            if (res > 0)
            {
                var consultantsInfo = obj.getConsultantDeatils(ids);
                if (consultantsInfo.Rows.Count > 0)
                {
                    foreach (DataRow dr in consultantsInfo.Rows)
                    {
                        string body = BAL.MailConfig.LeaveChangeStatusBody(dr["Consultant"].ToString(), dr["status"].ToString());
                        MailConfig.sendMail("CAMS Web Portal", body, dr["Email"].ToString(), null);
                    }
                }
                TempData["msg"] = "Leave Approved Successfully";
            }else
                TempData["msg"] = "Error during Approved leave";
            return RedirectToAction("list");
        }

        /// <summary>
        /// change bulk leave approved
        /// </summary>
        /// <param name="bodyChk"></param>
        /// <returns></returns>
        [HttpPost]
        [LoginActionFilter]
        public ActionResult changeBulkReject(Array bodyChk)
        {
            string status = "Reject";
            LoginModel loginDetails = (LoginModel)HttpContext.Session["__userDetails"];//uncomment id use session
            //LoginModel loginDetails = (new JavaScriptSerializer()).Deserialize<LoginModel>(Request.Cookies["_userDetails"].Value);//comment if don't required cookies
            LeaveBAL obj = new LeaveBAL();
            int res = 0;
            string ids="";
            foreach (var i in bodyChk)
            {
                ids +=","+ i;
                res = obj.changeLeaveStatus(Convert.ToInt32(i), status, loginDetails.DomainID, null);
            }
            if (res > 0)
            {
                var consultantsInfo = obj.getConsultantDeatils(ids);
                if (consultantsInfo.Rows.Count > 0)
                {
                    foreach (DataRow dr in consultantsInfo.Rows)
                    {
                        string body = BAL.MailConfig.LeaveChangeStatusBody(dr["Consultant"].ToString(), dr["status"].ToString());
                        MailConfig.sendMail("CAMS Web Portal", body, dr["Email"].ToString(), null);
                    }
                }
                TempData["msg"] = "Leave Rejected Successfully";
            }
            else
                TempData["msg"] = "Error during Reject leave";
            return RedirectToAction("list");
        }

        /// <summary>
        /// cancelled bulk leave which is Approved
        /// </summary>
        /// <param name="cancelbodychk"></param>
        /// <returns></returns>
        [HttpPost]
        [LoginActionFilter]
        public ActionResult CancelledApproval(Array cancelbodychk)
        {
            string status = "Cancelled";
            LoginModel loginDetails = (LoginModel)HttpContext.Session["__userDetails"];//uncomment id use session
            //LoginModel loginDetails = (new JavaScriptSerializer()).Deserialize<LoginModel>(Request.Cookies["_userDetails"].Value);//comment if don't required cookies
            LeaveBAL obj = new LeaveBAL();
            int res = 0;
            foreach (var i in cancelbodychk)
            {
                res = obj.changeLeaveStatus(Convert.ToInt32(i), status, loginDetails.DomainID, null);
            }
            if (res > 0)
                TempData["msg"] = "Leave Cancelled Successfully";
            else
                TempData["msg"] = "Error during Cancel leave";
            return RedirectToAction("list");
        }

        /// <summary>
        /// Rejected cancelled leave 
        /// </summary>
        /// <param name="cancelbodychk"></param>
        /// <returns></returns>
        [HttpPost]
        [LoginActionFilter]
        public ActionResult CancellationRejected(Array cancelbodychk)
        {
            string status = "Approved";
            LoginModel loginDetails = (LoginModel)HttpContext.Session["__userDetails"];//uncomment id use session
            //LoginModel loginDetails = (new JavaScriptSerializer()).Deserialize<LoginModel>(Request.Cookies["_userDetails"].Value);//comment if don't required cookies
            LeaveBAL obj = new LeaveBAL();
            int res = 0;
            foreach (var i in cancelbodychk)
            {
                res = obj.changeLeaveStatus(Convert.ToInt32(i), status, loginDetails.DomainID, null);
            }
            if (res > 0)
                TempData["msg"] = "Leave for pending cancellation Rejected";
            else
                TempData["msg"] = "Error during rejected pending cancellation";
            return RedirectToAction("list");
        }

        /// <summary>
        /// Appoval punch time
        /// </summary>
        /// <param name="punchbodychk"></param>
        /// <returns></returns>
        [LoginActionFilter]
        public ActionResult PunchAppoval(Array punchbodychk)
        {
            int res = 0;
            LoginModel loginDetails = (LoginModel)HttpContext.Session["__userDetails"];
            PunchBAL punchobj = new PunchBAL();
            foreach (var punch in punchbodychk)
            {
                res = punchobj.changePunchStatus(Convert.ToInt32(punch),"Approved", loginDetails.DomainID);
            }
            if (res > 0)
                TempData["msg"] = "Punch Approval Successfuly Done!!";
            return RedirectToAction("list");
        }

        /// <summary>
        /// Reject punch time
        /// </summary>
        /// <param name="punchbodychk"></param>
        /// <returns></returns>
        [LoginActionFilter]
        public ActionResult PunchReject(Array punchbodychk)
        {
            int res = 0;
            LoginModel loginDetails = (LoginModel)HttpContext.Session["__userDetails"];
            PunchBAL Punchobj = new PunchBAL();
            foreach (var punch in punchbodychk)
            {
                res = Punchobj.changePunchStatus(Convert.ToInt32(punch), "Rejected",loginDetails.DomainID);
            }
            if (res > 0)
                TempData["msg"] = "Punch Rejected Successfuly Done!!";
            return RedirectToAction("list");
        }

        /// <summary>
        /// change single punch Approve, reject
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <param name="comment"></param>
        /// <returns></returns>
        [LoginActionFilter]
        public ActionResult changeSinglePunchStatus(int id, string status, string comment)
        {
            PunchBAL obj = new PunchBAL();
            LoginModel loginDetails = (LoginModel)HttpContext.Session["__userDetails"];//uncomment id use session
            //LoginModel loginDetails = (new JavaScriptSerializer()).Deserialize<LoginModel>(Request.Cookies["_userDetails"].Value);//comment if don't required cookies

            int res = obj.changePunchStatus(id, status, loginDetails.DomainID);
            if (res > 0)
                TempData["msg"] = "Leave Status Changed Successfully";
            else
                TempData["msg"] = "Error during Delete leave";
            return RedirectToAction("list");
        }

        /// <summary>
        /// change single cancellattion leave approve and reject
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <param name="comment"></param>
        /// <returns></returns>
        [LoginActionFilter]
        public ActionResult changeSingleCancellationStatus(int id, string status, string comment)
        {
            if (status == "Approved")
                status = "Cancelled";
            if (status == "Reject")
                status = "Approved";
            LeaveBAL obj = new LeaveBAL();
            LoginModel loginDetails = (LoginModel)HttpContext.Session["__userDetails"];//uncomment id use session
            //LoginModel loginDetails = (new JavaScriptSerializer()).Deserialize<LoginModel>(Request.Cookies["_userDetails"].Value);//comment if don't required cookies
            int res = obj.changeLeaveStatus(id, status, loginDetails.DomainID, null);
            if (res > 0)
                TempData["msg"] = "Leave Status Changed Successfully";
            else
                TempData["msg"] = "Error during Delete leave";
            return RedirectToAction("list");
        }
        #endregion
    }
}