using CAMS.ActionFilters;
using CAMS.BAL;
using CAMS.Models;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace CAMS.Controllers
{
    public class ReportController : Controller
    {

        ///// <summary>
        ///// to show the report of all employees by VendorID monthly wise
        ///// </summary>
        ///// <param name="team"></param>
        ///// <param name="month"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[LoginActionFilter]
        //public ActionResult VendorReport(string team, string month, string domain)
        //{
        //    LoginModel LoginDetails = (LoginModel)HttpContext.Session["__userDetails"];//uncomment if use session
        //    //LoginModel LoginDetails = (new JavaScriptSerializer()).Deserialize<LoginModel>(Request.Cookies["_userDetails"].Value);//comment if dont use cookies
        //    DataTable dt = new DataTable();
        //    ReportBAL obj = new ReportBAL();
        //    ViewBag.VendorList = obj.getAllVendorInfo(LoginDetails.DomainID);

        //    ViewBag.TeamList = obj.getTeamListUnderManager(LoginDetails.DomainID);
        //    ViewBag.agentList = obj.getComapnyVendorsList(LoginDetails.DomainID);
        //    if (team != null)
        //    {
        //        var date = month.Split(' ');
        //        int monthNu = DateTime.ParseExact(date[0], "MMM", CultureInfo.InvariantCulture).Month;
        //        dt = obj.getMonthReportForTeam(monthNu, Convert.ToInt32(date[1]), team, LoginDetails.DomainID);
        //        ViewBag.DaysinMonth = DateTime.DaysInMonth(Convert.ToInt32(date[1]), monthNu);
        //    }
        //    return View(dt);
        //}


        /// <summary>
        /// to show the report of team with month wise
        /// </summary>
        /// <param name="team"></param>
        /// <param name="month"></param>
        /// <returns></returns>
        [HttpPost]
        [LoginActionFilter]
        public ActionResult TeamReport(string team, string month, string domain)
        {
            LoginModel LoginDetails = (LoginModel)HttpContext.Session["__userDetails"];//uncomment if use session
            //LoginModel LoginDetails = (new JavaScriptSerializer()).Deserialize<LoginModel>(Request.Cookies["_userDetails"].Value);//comment if dont use cookies
            DataTable dt = new DataTable();
            ReportBAL obj = new ReportBAL();
            ViewBag.TeamList = obj.getTeamListUnderManager(LoginDetails.DomainID);
            ViewBag.AgentList = obj.getAllVendorInfo(LoginDetails.DomainID);
            ViewBag.VendorList = obj.getComapnyVendorsList(LoginDetails.DomainID);
            if (team != null)
            {
                var date = month.Split(' ');
                int monthNu = DateTime.ParseExact(date[0], "MMM", CultureInfo.InvariantCulture).Month;
                dt = obj.getMonthReportForTeam(monthNu, Convert.ToInt32(date[1]), team, LoginDetails.DomainID);
                ViewBag.DaysinMonth = DateTime.DaysInMonth(Convert.ToInt32(date[1]), monthNu);
            }
            return View(dt);
        }

        public JsonResult GetTeamList(int CompId)
        {
            LoginModel LoginDetails = (LoginModel)HttpContext.Session["__userDetails"];
            ReportBAL obj = new ReportBAL();
            List<SelectListItem> TeamList = obj.getTeamListUnderManager(LoginDetails.DomainID, CompId);

            return Json(TeamList, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// To view the Company Report month wise
        /// </summary>
        /// <param name="CompanyId"></param>
        /// <param name="month"></param>
        /// <returns></returns>
        [HttpPost]
        [LoginActionFilter]
        public ActionResult CompanyReport(int? CompanyId, int? TeamId, string month)
        {
            if (CompanyId == null) CompanyId = 0;
            if (TeamId == null) TeamId = 0;
            string strNotJoined = "--";
            bool IsReviewer = false;
            TempData["NotJoined"] = strNotJoined;

            LoginModel LoginDetails = (LoginModel)HttpContext.Session["__userDetails"];//uncomment if use session
            //LoginModel LoginDetails = (new JavaScriptSerializer()).Deserialize<LoginModel>(Request.Cookies["_userDetails"].Value);
            DataTable dtCompanyReport = new DataTable();
            DataTable dtManagers = new DataTable();

            ReportBAL obj = new ReportBAL();
            DataSet timesheet = obj.checkTimesheetStatus(CompanyId, TeamId, month);
            if (timesheet.Tables.Count > 0)
            {
                dtManagers = timesheet.Tables[0];
                if (dtManagers.Select("TmanagerId = '" + LoginDetails.DomainID + "'").Length > 0)
                {
                    IsReviewer = true;
                    TempData["IsReviewer"] = true;
                }
                ViewBag.Managers = dtManagers;

                ViewBag.TimeSheet = timesheet.Tables[1];
            }

            ViewBag.CompanyList = obj.getComapnyVendorsList(LoginDetails.DomainID);
            ViewBag.TeamList = obj.getTeamListUnderManager(LoginDetails.DomainID);

            if (CompanyId != 0 && TeamId != 0)
            {
                var date = month.Split(' ');
                int monthNu = DateTime.ParseExact(date[0], "MMM", CultureInfo.InvariantCulture).Month;
                dtCompanyReport = obj.getMonthReportVendorCompany(monthNu, Convert.ToInt32(date[1]), CompanyId, TeamId, LoginDetails.DomainID, strNotJoined, IsReviewer);
                ViewBag.DaysinMonth = DateTime.DaysInMonth(Convert.ToInt32(date[1]), monthNu);
                ViewBag.notJoinedString = strNotJoined;
            }

            ViewBag.AgentList = obj.getAllVendorInfo(LoginDetails.DomainID);
            ViewBag.DataCount = dtCompanyReport.Rows.Count;
            return View(dtCompanyReport);
        }

        /// <summary>
        /// Export the vendor Attendance Month Wise
        /// </summary>
        /// <param name="CompanyId"></param>
        /// <param name="month"></param>
        /// <returns></returns>
        [LoginActionFilter]
        public FileResult CompanyExport(int CompanyId, string month, int? TeamId)
        {
            string compName = string.Empty;
            string strNotJoined = string.Empty;

            LoginModel LoginDetails = (LoginModel)HttpContext.Session["__userDetails"];
            ReportBAL obj = new ReportBAL();
            DataTable companydetails = obj.getSingleVendorCompanyDetails(CompanyId);
            if (companydetails.Rows.Count > 0)
            {
                compName = companydetails.Rows[0]["CompName"].ToString();
            }
            var date = month.Split(' ');
            bool IsReviewer = false;
            if (TempData["IsReviewer"] != null)
            {
                IsReviewer = Convert.ToBoolean(TempData["IsReviewer"]);
            }
            if (TempData["NotJoined"] != null)
            {
                strNotJoined = Convert.ToString(TempData["NotJoined"]);
            }

            MemoryStream stream = new MemoryStream(Encoding.UTF8.GetBytes(getTimesheetTable(CompanyId, month, TeamId, LoginDetails.DomainID, strNotJoined, IsReviewer) ?? ""));
            string attachment = compName + "_" + date[0] + "_" + date[1] + ".xls";
            return File(stream.ToArray(), "application/vnd.ms-excel", attachment);
        }

        /// <summary>
        /// Mark as verify attendance for vendors company on month basis
        /// </summary>
        /// <param name="Month"></param>
        /// <param name="CompanyId"></param>
        /// <returns></returns>
        [LoginActionFilter]
        public JsonResult MarkAsVerified(string Month, int CompanyId, int? TeamId)
        {
            string output = "Error";
            ReportBAL obj = new ReportBAL();
            LoginModel loginDetails = (LoginModel)HttpContext.Session["__userDetails"];
            if (TeamId == null) TeamId = 0;
            var dt = obj.AddTimesheetStatus(Month, loginDetails.DomainID, CompanyId, TeamId, "Verify");
            if (dt.Rows.Count > 0)
            {
                output = "success";
                var managers = obj.GetTimesheetManger(CompanyId, TeamId);
                if (managers.Rows.Count > 0)
                {
                    DataRow dr = managers.Rows[0];
                    string body = MailConfig.VerifiedTimesheet(dr["RMName"].ToString(), dr["VMName"].ToString(), Month, dr["CompName"].ToString());
                    MailConfig.sendMail("CAMS Web Portal", body, dr["Email"].ToString(), dr["VMEmail"].ToString());
                }
            }
            return Json(output, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Mark as Review attendance for vendors company on month basis
        /// </summary>
        /// <param name="Month"></param>
        /// <param name="CompanyId"></param>
        /// <returns></returns>
        [LoginActionFilter]
        public JsonResult MarkAsReviewed(string Month, int CompanyId, int? TeamId)
        {
            string output = "Error";
            ReportBAL obj = new ReportBAL();
            LoginModel loginDetails = (LoginModel)HttpContext.Session["__userDetails"];//uncomment if use session
            //LoginModel loginDetails = (new JavaScriptSerializer()).Deserialize<LoginModel>(Request.Cookies["_userDetails"].Value);//comment if don't required cookies
            var dt = obj.AddTimesheetStatus(Month, loginDetails.DomainID, CompanyId, TeamId, "Review");
            if (dt.Rows.Count > 0)
                output = "success";
            return Json(output, JsonRequestBehavior.AllowGet);
        }

        public JsonResult MarkAsVerifiedAndReviewed(string Month, int CompanyId, int? TeamId)
        {
            string output = "Error";
            ReportBAL obj = new ReportBAL();
            LoginModel loginDetails = (LoginModel)HttpContext.Session["__userDetails"];//uncomment if use session
            //LoginModel loginDetails = (new JavaScriptSerializer()).Deserialize<LoginModel>(Request.Cookies["_userDetails"].Value);//comment if don't required cookies
            var dt = obj.AddTimesheetStatus(Month, loginDetails.DomainID, CompanyId, TeamId, "VerifyAndReview");
            if (dt.Rows.Count > 0)
                output = "success";
            return Json(output, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// generate timesheet with pdf format
        /// </summary>
        /// <param name="CompanyId"></param>
        /// <param name="month"></param>
        /// <returns></returns>
        [LoginActionFilter]
        public FileResult GenerateTimeSheetPDF(int CompanyId, string month, int? TeamId)
        {
            string compName = "";
            string strNotJoined = string.Empty;
            LoginModel LoginDetails = (LoginModel)HttpContext.Session["__userDetails"];
            ReportBAL obj = new ReportBAL();
            DataTable companydetails = obj.getSingleVendorCompanyDetails(CompanyId);
            if (companydetails.Rows.Count > 0)
            {
                compName = companydetails.Rows[0]["CompName"].ToString();
            }
            if (TempData["NotJoined"] != null)
            {
                strNotJoined = Convert.ToString(TempData["NotJoined"]);
            }
            bool IsReviewer = false;
            if (TempData["IsReviewer"] != null)
            {
                IsReviewer = Convert.ToBoolean(TempData["IsReviewer"]);
            }
            var date = month.Split(' ');
            if (string.IsNullOrEmpty(TeamId.ToString()))
                TeamId = 0;
            using (MemoryStream stream = new MemoryStream())
            {
                StringReader sr = new StringReader(getTimesheetTablePDF(CompanyId, month, TeamId, LoginDetails.DomainID, strNotJoined, IsReviewer));
                Document pdfDoc = new Document(PageSize.A4, 10f, 10f, 10f, 10f);
                PdfWriter pdfWriter = PdfWriter.GetInstance(pdfDoc, stream);
                pdfDoc.Open();

                #region TimeSheet PDF header
                string imgUrl = Server.MapPath("~") + "/images/suzlon-logo.png";
                PdfPTable head = new PdfPTable(3);
                Image img = Image.GetInstance(imgUrl);
                img.ScalePercent(32f);
                //img.Alignment = Element.ALIGN_LEFT;
                PdfPCell cell1 = new PdfPCell(img, false);
                //ell1.Colspan = 3;
                cell1.HorizontalAlignment = 0;
                cell1.BorderColor = BaseColor.WHITE;
                head.AddCell(cell1);
                PdfPCell cell2 = new PdfPCell(new Phrase("Timesheet " + month));
                cell2.HorizontalAlignment = 1;
                cell2.BorderColor = BaseColor.WHITE;
                head.AddCell(cell2);
                PdfPCell cell3 = new PdfPCell(new Phrase("Date: " + DateTime.Now.ToString("dd-MMM-yyyy")));
                cell3.HorizontalAlignment = 2;
                cell3.BorderColor = BaseColor.WHITE;
                head.AddCell(cell3);
                head.WidthPercentage = 100f;
                head.DefaultCell.Border = Rectangle.NO_BORDER;
                head.DefaultCell.BorderColor = BaseColor.WHITE;
                head.SpacingAfter = 10f;
                head.SpacingBefore = 20f;
                pdfDoc.Add(head);

                iTextSharp.text.pdf.draw.LineSeparator line1 = new iTextSharp.text.pdf.draw.LineSeparator(1f, 100f, BaseColor.DARK_GRAY, Element.ALIGN_LEFT, 1);
                pdfDoc.Add(new Chunk(line1));
                #endregion

                XMLWorkerHelper.GetInstance().ParseXHtml(pdfWriter, pdfDoc, sr);

                #region TimeSheet PDF footer
                //PdfPTable footer = new PdfPTable(3);
                //PdfPCell fcell1 = new PdfPCell(new Phrase("Note*: This is a system generated TimeSheet so a signature is not required. If you need any help, please contact to CAMS Support Team."));
                //fcell1.HorizontalAlignment = Element.ALIGN_LEFT;
                //fcell1.BorderColor = BaseColor.WHITE;
                //footer.AddCell(fcell1);
                //footer.TotalWidth = 300f;
                //footer.DefaultCell.Border = Rectangle.NO_BORDER;
                //footer.DefaultCell.BorderColor = BaseColor.WHITE;
                //footer.WriteSelectedRows(0, -1, 415, 30, pdfWriter.DirectContent);
                //pdfDoc.Add(footer);
                #endregion

                pdfDoc.Close();
                string attachment = compName + "_" + date[0] + "_" + date[1] + ".pdf";
                return File(stream.ToArray(), "application/pdf", attachment);
            }
        }

        #region common function
        private string getTimesheetTable(int cid, string Mname, int? teamId, string managerDomainId, string notJoinedCode, bool IsReviewer)
        {
            string result = "";
            string compName = "";
            int holidaycount = 0;
            int weekoffcount = 0;
            LoginModel LoginDetails = (LoginModel)HttpContext.Session["__userDetails"];//uncomment if use session
            //LoginModel LoginDetails = (new JavaScriptSerializer()).Deserialize<LoginModel>(Request.Cookies["_userDetails"].Value);//comment if dont use cookies
            ReportBAL obj = new ReportBAL();
            DataTable companydetails = obj.getSingleVendorCompanyDetails(cid);
            if (companydetails.Rows.Count > 0)
            {
                compName = companydetails.Rows[0]["CompName"].ToString();
            }
            var date = Mname.Split(' ');
            int monthNu = DateTime.ParseExact(date[0], "MMM", CultureInfo.InvariantCulture).Month;
            int DaysinMonth = DateTime.DaysInMonth(Convert.ToInt32(date[1]), monthNu);
            DataTable dt = obj.getMonthReportVendorCompany(monthNu, Convert.ToInt32(date[1]), cid, teamId, managerDomainId, notJoinedCode, IsReviewer);
            if (dt.Rows.Count == 0) return "";

            weekoffcount = dt.Select("[" + dt.Columns[2].Caption + "]= 'WO'").Length;
            holidaycount = dt.Select("[" + dt.Columns[2].Caption + "]='PH'").Length;

            result += "<Table border='1' borderColor='#aaaaaa' cellSpacing='0' cellPadding='0' width='100%' style='font-size:10.0pt; font-family:Calibri;margin-top:10px;'><TR><td colspan='8' height='10px' style='border-color:#fff;'></td></TR><TR>";
            //Added company Name
            result += "<td colspan='8' align='Center' style='border-color:#ffffff;font-size:12.0pt'><b>";
            result += compName + " (" + date[0] + "-" + date[1] + ")";
            result += "</b></td></TR><TR><td colspan='8' height='10px' style='border-color:#fff;'></td></TR><TR height='25px'>";

            //added leave master
            result += "<td style='border-color:#ffffff;'></td><td align='center'>Full Day Attendance</td><td align='center'>PR</td><td colspan='2' style='border-color:#ffffff;'></td><td align='center'><b>Working Days</b></td><td align='center'><b>";
            result += (DaysinMonth - (weekoffcount + holidaycount)).ToString();
            result += "</b></td><td style='border-color:#ffffff;'></td></TR><tr height='20px'>";
            result += "<td style='border-color:#ffffff;'></td><td align='center'>Half Day Attendance</td><td align='Center'>HD</td><td colspan='2' style='border-color:#ffffff;'></td><td align='center'><b>Holidays</b></td><td align='center'><b>";
            result += holidaycount;
            result += "</b></td></tr><tr height='20px'>";
            result += "<td style='border-color:#fff;'></td><td align='center'>Leave</td><td align='Center'>PL</td><td colspan='2' style='border-color:#fff;'></td><td align='center'><b>Total Days</b></td><td align='center'><b>";
            result += (DaysinMonth - weekoffcount).ToString();
            result += "</b></td></tr><tr height='20px'>";
            result += "<td style='border-color:#fff;'></td><td align='center'>Flexi leave</td><td align='center'>FL</td></tr><tr height='20px'>";
            result += "<td style='border-color:#fff;'></td><td align='center'>Comp-Off</td><td align='center'>COL</td></tr><tr height='20px'>";
            result += "<td style='border-color:#fff;'></td><td align='center'>Holiday</td><td align='center'>PH</td></tr><tr><td colspan='8' height='10px' style='border-color:#ffffff;'></td></tr><tr height='35px'>";
            // Check not to increase number of records more than 65k according to excel,03
            if (dt.Rows.Count > 0)
            {
                //Get DataTable Column's Header
                foreach (DataColumn column in dt.Columns)
                {
                    //Write in new column
                    result += "<Td border='1' borderColor='#aaaaaa' cellSpacing='0' cellPadding='0' align='center' valign='middle' style='font-size:11.0pt; font-family:Calibri; background:#806000; color:white;'>";

                    //Get column headers  and make it as bold in excel columns
                    result += "<B>";
                    result += column;
                    result += "</B>";
                    result += "</Td>";
                }
                result += "</tr>";
                // Get DataTable Column's Row
                foreach (DataRow dtRow in dt.Rows)
                {
                    //Write in new row
                    result += "<TR height='20px'>";

                    for (int i = 0; i <= dt.Columns.Count - 1; i++)
                    {
                        if (i == 0)
                        {
                            result += "<Td align='center' style='font-size:10.0pt; font-family:Calibri; color:black;'>";
                            result += Convert.ToDateTime(dtRow[i]).ToString("dd-MMM-yy");
                            result += "</Td>";
                        }
                        else
                        {
                            result += "<Td align='center' style='font-size:10.0pt; font-family:Calibri; color:black;'>";
                            if (dtRow[i].ToString() == "")
                                result += "AB";
                            else
                                result += dtRow[i].ToString();
                            result += "</Td>";
                        }
                    }

                    result += "</TR>";
                }
                //total prsent column
                result += "<TR height='20px'><td colspan='2' align='center'><b>Total Present Days</b></td>";
                for (int i = 2; i < dt.Columns.Count; i++)
                {
                    result += "<td align='center'>";
                    float days1 = 0;
                    float Presnt = (float)dt.Select("[" + dt.Columns[i].Caption + "]='PR'").Length;
                    float halfday = (float)dt.Select("[" + dt.Columns[i].Caption + "]='HD'").Length;
                    if (halfday > 0)
                    {
                        days1 = Presnt + (halfday / 2);
                    }
                    else
                    {
                        days1 = Presnt;
                    }
                    result += days1.ToString();
                    result += "</td>";
                }
                result += "</TR>";
                //row for flexi/comp-off/holiday
                result += "<TR height='20px'><td colspan='2' align='center'><b>Flexi Leave + Comp-Off + Holiday</b></td>";
                for (int i = 2; i < dt.Columns.Count; i++)
                {
                    result += "<td align='center'>";
                    var days2 = dt.Select("[" + dt.Columns[i].Caption + "]='FL' OR [" + dt.Columns[i].Caption + "]='COL' OR [" + dt.Columns[i].Caption + "]='PH' OR [" + dt.Columns[i].Caption + "]='FLB' OR [" + dt.Columns[i].Caption + "]='SP'").Length;
                    result += days2;
                    result += "</td>";
                }
                result += "</TR>";
                //row for Total Leaves
                result += "<TR height='20px'><td colspan='2' align='center'><b>Total Leaves</b></td>";
                for (int i = 2; i < dt.Columns.Count; i++)
                {
                    result += "<td align='center'>";
                    float Tleaves = (float)dt.Select("[" + dt.Columns[i].Caption + "]='PL'").Length + (float)dt.Select("[" + dt.Columns[i].Caption + "]='AB'").Length + (float)dt.Select("[" + dt.Columns[i].Caption + "] is null").Length;
                    float halfleaves = (float)dt.Select("[" + dt.Columns[i].Caption + "]='HD'").Length;
                    if (halfleaves > 0)
                        Tleaves = Tleaves + (halfleaves / 2);
                    result += Tleaves.ToString();
                    result += "</td>";
                }
                result += "</TR>";
                //add row for Round-off
                result += "<TR  height='20px'><td colspan='2' align='center'><b>Round-Off Days</b></td>";
                //***************** Modified by Suman Kumar Das on 12 Mar 2021 - Start ********************

                #region "Commented earlier code"
                //for (int i = 2; i < dt.Columns.Count; i++)
                //{
                //    result += "<td align='center'>";
                //    if ((DaysinMonth - weekoffcount) > 24)
                //        result += ((DaysinMonth - weekoffcount) - 24).ToString();
                //    else if ((DaysinMonth - weekoffcount) < 24)
                //        result += (24 - (DaysinMonth - weekoffcount)).ToString();
                //    else
                //        result += "0";
                //    result += "</td>";
                //}
                //result += "</TR>";
                #endregion

                for (int i = 2; i < dt.Columns.Count; i++)
                {
                    var noOfWeekOff = Convert.ToInt32(dt.Select("[" + dt.Columns[i].Caption + "]='WO'").Length);
                    double notJoinedDays = Convert.ToInt32(dt.Select("[" + dt.Columns[i].Caption + "]='" + notJoinedCode + "'").Length);

                    var days = (DaysinMonth - noOfWeekOff);
                    var billingDays = 24.0;
                    result += "<td align='center'>";
                    if (notJoinedDays > 0)
                    {
                        int holidays = dt.Select("[" + dt.Columns[i].Caption + "]='FL' OR [" + dt.Columns[i].Caption + "]='COL' OR [" + dt.Columns[i].Caption + "]='PH' OR [" + dt.Columns[i].Caption + "]='FLB' OR [" + dt.Columns[i].Caption + "]='SP'").Length;

                        billingDays = ((DaysinMonth - notJoinedDays) / DaysinMonth) * 24.0;

                        double count = billingDays - ((DaysinMonth - notJoinedDays) - noOfWeekOff);
                        int iCount = (int)Math.Round(count);
                        result += iCount.ToString();
                        result += "</td>";
                    }
                    else
                    {
                        if ((DaysinMonth - weekoffcount) > 24)
                            result += ((DaysinMonth - weekoffcount) - 24).ToString();
                        else if ((DaysinMonth - weekoffcount) < 24)
                            result += (24 - (DaysinMonth - weekoffcount)).ToString();
                        else
                            result += "0";
                        result += "</td>";
                    }
                }
                result += "</TR>";

                //***************** Modified by Suman Kumar Das on 12 Mar 2021 - End  ********************
                //add row total billing man days
                result += "<TR height='20px'><td colspan='2' border='1' borderColor='#aaaaaa' cellSpacing='0' cellPadding='0' align='center' style='font-size:10.0pt; font-family:Calibri; background:#806000; color:white;'><b>Total Billable Man-days - " + date[0] + " " + date[1] + "</b></td>";

                #region"Commented Earlier Code"
                //***************** Modified by Suman Kumar Das on 12 Mar 2021 - Start ********************
                //for (int i = 2; i < dt.Columns.Count; i++)
                //{
                //    result += "<td border='1' borderColor='#aaaaaa' cellSpacing='0' cellPadding='0' align='center' style='font-size:10.0pt; font-family:Calibri; background:#806000; color:white;'><b>";
                //    float days = 0;
                //    float Presnt = (float)dt.Select("[" + dt.Columns[i].Caption + "]='PR'").Length;
                //    float halfday = (float)dt.Select("[" + dt.Columns[i].Caption + "]='HD'").Length;
                //    if (halfday > 0)
                //    {
                //        days = Presnt + (halfday / 2);
                //    }
                //    else
                //    {
                //        days = Presnt;
                //    }
                //    days = days + (dt.Select("[" + dt.Columns[i].Caption + "]='FL' OR [" + dt.Columns[i].Caption + "]='COL' OR [" + dt.Columns[i].Caption + "]='PH' OR [" + dt.Columns[i].Caption + "]='FLB' OR [" + dt.Columns[i].Caption + "]='SP'").Length);
                //    if ((DaysinMonth - weekoffcount) > 24)
                //        days = days - ((DaysinMonth - weekoffcount) - 24);
                //    if ((DaysinMonth - weekoffcount) < 24)
                //        days = days + (24 - (DaysinMonth - weekoffcount));
                //    result += days;
                //    result += "</b></td>";
                //}
                #endregion

                for (int i = 2; i < dt.Columns.Count; i++)
                {
                    result += "<td border='1' borderColor='#aaaaaa' cellSpacing='0' cellPadding='0' align='center' style='font-size:10.0pt; font-family:Calibri; background:#806000; color:white;'><b>";

                    double halfday = dt.Select("[" + dt.Columns[i] + "]='HD'").Length;
                    double present = dt.Select("[" + dt.Columns[i] + "]='PR'").Length + (halfday / Convert.ToInt32(2));
                    int holidays = dt.Select("[" + dt.Columns[i].Caption + "]='FL' OR [" + dt.Columns[i].Caption + "]='COL' OR [" + dt.Columns[i].Caption + "]='PH' OR [" + dt.Columns[i].Caption + "]='FLB' OR [" + dt.Columns[i].Caption + "]='SP'").Length;
                    var roundOff = DaysinMonth - dt.Select("[" + dt.Columns[i].Caption + "]='WO'").Length;
                    double notJoinedDays = Convert.ToInt32(dt.Select("[" + dt.Columns[i].Caption + "]='" + notJoinedCode + "'").Length);
                    double billingDays = 24.0;

                    double round_Off = 0.0;
                    int iRoundOff = 0;

                    if (notJoinedDays == 0)
                    {
                        if (roundOff > billingDays)
                        {
                            present = present - 1;
                        }
                        if (roundOff < billingDays)
                        {
                            present = present + (billingDays - roundOff);
                        }
                    }
                    else
                    {
                        var noOfWeekOff = Convert.ToInt32(dt.Select("[" + dt.Columns[i].Caption + "]='WO'").Length);
                        billingDays = ((DaysinMonth - notJoinedDays) / DaysinMonth) * 24.0;

                        round_Off = billingDays - ((DaysinMonth - notJoinedDays) - noOfWeekOff);
                        iRoundOff = (int)Math.Round(round_Off);
                        // present = present + round_Off;
                        present = present + iRoundOff;
                    }
                    result += Convert.ToString(present + holidays);
                    result += "</b></td>";
                }
                //***************** Modified by Suman Kumar Das on 12 Mar 2021 - End  ********************

                result += "</TR>";
                result += "<tr></tr><tr><td height='25px' style='border-color:#fff;'></td></tr>";

                //add a row for checked by and Approved by
                result += "<tr><td style='border-color:#fff;'></td><td align='center' colspan='2' style='border-color:#fff;'>Verified By</td><td style='border-color:#fff;'></td><td align='center' colspan='2' style='border-color:#fff;'>Reviewed By</td></tr><tr></tr>";
                DataSet ds = obj.checkTimesheetStatus(cid, teamId, Mname);
                DataTable timesheet = ds.Tables[1];
                if (timesheet.Rows.Count > 0)
                {
                    result += "<tr><td style='border-color:#fff;'></td><td align='center' colspan='2' style='border-color:#fff;'><b>";
                    result += timesheet.Rows[0]["VerifyName"];
                    result += "</b></td><td style='border-color:#fff;'></td><td style='border-color:#fff;' colspan='2' align='center'><b>";
                    if (!(timesheet.Rows[0]["ReviewBy"] == null || timesheet.Rows[0]["ReviewBy"].ToString() == ""))
                        result += timesheet.Rows[0]["ReviewName"];
                    result += "</b></td></tr>";
                }
                result += "<tr><td height='6px' style='border-color:#fff'></td></tr>";

            }

            result += "</Table>";

            result += "<div style='font-size:10.0pt; font-family:Calibri;'><b>Note:</b> This is a system generated document and does not require any signature.For any queries/issues, please contact to CAMS Support Team.</div>";

            return result;
        }
        #endregion


        #region common function
        private string getTimesheetTablePDF(int cid, string Mname, int? teamId, string managerDomainId, string notJoinedCode, bool IsReviewer)
        {
            string result = "";
            string compName = "";
            int holidaycount = 0;
            int weekoffcount = 0;
            LoginModel LoginDetails = (LoginModel)HttpContext.Session["__userDetails"];//uncomment if use session
            //LoginModel LoginDetails = (new JavaScriptSerializer()).Deserialize<LoginModel>(Request.Cookies["_userDetails"].Value);//comment if dont use cookies
            ReportBAL obj = new ReportBAL();
            DataTable companydetails = obj.getSingleVendorCompanyDetails(cid);
            if (companydetails.Rows.Count > 0)
            {
                compName = companydetails.Rows[0]["CompName"].ToString();
            }
            var date = Mname.Split(' ');
            int monthNu = DateTime.ParseExact(date[0], "MMM", CultureInfo.InvariantCulture).Month;
            int DaysinMonth = DateTime.DaysInMonth(Convert.ToInt32(date[1]), monthNu);
            DataTable dt = obj.getMonthReportVendorCompanyPDF(monthNu, Convert.ToInt32(date[1]), cid, teamId, managerDomainId, notJoinedCode, IsReviewer);
            DataTable dtForCount = obj.getMonthReportVendorCompany(monthNu, Convert.ToInt32(date[1]), cid, teamId, managerDomainId, notJoinedCode, IsReviewer);
            if (dt.Rows.Count == 0) return "";

            weekoffcount = dtForCount.Select("[" + dtForCount.Columns[2].Caption + "]= 'WO'").Length;
            holidaycount = dtForCount.Select("[" + dtForCount.Columns[2].Caption + "]='PH'").Length;

            result += "<Table border='1' borderColor='#aaaaaa' cellSpacing='0' cellPadding='0' width='100%' style='font-size:10.0pt; font-family:Calibri;margin-top:10px;'><TR><td colspan='8' height='10px' style='border-color:#fff;'></td></TR><TR>";
            //Added company Name
            result += "<td colspan='8' align='Center' style='border-color:#ffffff;font-size:12.0pt'><b>";
            result += compName + " (" + date[0] + "-" + date[1] + ")";
            result += "</b></td></TR><TR><td colspan='8' height='10px' style='border-color:#fff;'></td></TR><TR height='25px'>";

            //added leave master

            result += "<td style='border-color:#ffffff;'></td><td align='center'>Full Day Attendance</td><td align='center'>PR</td><td colspan='2' style='border-color:#ffffff;'></td><td align='center'><b>Working Days</b></td><td align='center'><b>";
            result += (DaysinMonth - (weekoffcount + holidaycount)).ToString();
            result += "</b></td><td style='border-color:#ffffff;'></td></TR><tr height='20px'>";
            result += "<td style='border-color:#ffffff;'></td><td align='center'>Half Day Attendance</td><td align='Center'>HD</td><td colspan='2' style='border-color:#ffffff;'></td><td align='center'><b>Holidays</b></td><td align='center'><b>";
            result += holidaycount;
            result += "</b></td></tr><tr height='20px'>";
            result += "<td style='border-color:#fff;'></td><td align='center'>Leave</td><td align='Center'>PL</td><td colspan='2' style='border-color:#fff;'></td><td align='center'><b>Total Days</b></td><td align='center'><b>";
            result += (DaysinMonth - weekoffcount).ToString();
            result += "</b></td></tr><tr height='20px'>";
            result += "<td style='border-color:#fff;'></td><td align='center'>Flexi leave</td><td align='center'>FL</td></tr><tr height='20px'>";
            result += "<td style='border-color:#fff;'></td><td align='center'>Comp-Off</td><td align='center'>COL</td></tr><tr height='20px'>";
            result += "<td style='border-color:#fff;'></td><td align='center'>Holiday</td><td align='center'>PH</td></tr><tr><td colspan='8' height='10px' style='border-color:#ffffff;'></td></tr>";


            // Check not to increase number of records more than 65k according to excel,03
            if (dt.Rows.Count > 0)
            {
                //result += "<tr height='35px'><td style='border-color:#fff;'></td>";
                ////Get DataTable Column's Header
                //foreach (DataColumn column in dt.Columns)
                //{
                //    //Write in new column
                  

                //    result += "<Td border='1' borderColor='#aaaaaa' cellSpacing='0' cellPadding='0' align='center' valign='middle' style='font-size:11.0pt; font-family:Calibri; background:#806000; color:white;'>";

                //    //Get column headers  and make it as bold in excel columns
                //    result += "<B>";
                //    result += column;
                //    result += "</B>";
                //    result += "</Td>";
                //}
                //result += "</tr>";

                List<AttendanceReportPDF> reportPDFs=new List<AttendanceReportPDF>();
                string prevName = "";
                List <AttendanceReport> attendances= new List<AttendanceReport>();
               
                foreach (DataRow dtRow in dt.Rows)
                {
                    
                    if(string.IsNullOrEmpty(prevName) || !prevName.Equals(dtRow["Name"]))
                    {
                        if (!string.IsNullOrEmpty(prevName))
                        {
                            reportPDFs.Add(new AttendanceReportPDF(attendances));
                            attendances=new List<AttendanceReport>();
                        }
                        prevName = dtRow["Name"].ToString();
                    }
                    AttendanceReport attendanceReport=new AttendanceReport ();
                    attendanceReport.Date = dtRow["date"].ToString();
                    attendanceReport.Day = dtRow["Day"].ToString();
                    attendanceReport.Name = dtRow["Name"].ToString();
                    attendanceReport.LeaveCode = dtRow["LeaveCode"].ToString();
                    attendanceReport.StartTime = dtRow["StartTime"].ToString();
                    attendanceReport.EndTime = dtRow["EndTime"].ToString();
                    attendances.Add(attendanceReport);                    
                }

                foreach(AttendanceReportPDF attendanceReportPDF in reportPDFs)
                {

                    result += "<tr height='35px'><td style='border-color:#fff;'></td>";
                    //Get DataTable Column's Header
                    foreach (DataColumn column in dt.Columns)
                    {
                        //Write in new column


                        result += "<Td border='1' borderColor='#aaaaaa' cellSpacing='0' cellPadding='0' align='center' valign='middle' style='font-size:11.0pt; font-family:Calibri; background:#806000; color:white;'>";

                        //Get column headers  and make it as bold in excel columns
                        result += "<B>";
                        result += column;
                        result += "</B>";
                        result += "</Td>";
                    }
                    result += "</tr>";

                    foreach (AttendanceReport attendance in attendanceReportPDF.attenceReportList)
                    {
                        result += "<TR height='20px'>";
                        result += "<td style='border-color:#fff;'></td>";
                        
                        result += "<Td align='center' style='font-size:10.0pt; font-family:Calibri; color:black;'>";
                        result += Convert.ToDateTime(attendance.Date).ToString("dd-MMM-yy");
                        result += "</Td>";

                        result += "<Td align='center' style='font-size:10.0pt; font-family:Calibri; color:black;'>";
                        result += attendance.Day;
                        result += "</Td>";

                        result += "<Td align='center' style='font-size:10.0pt; font-family:Calibri; color:black;'>";
                        result += attendance.Name;
                        result += "</Td>";

                        result += "<Td align='center' style='font-size:10.0pt; font-family:Calibri; color:black;'>";                       
                            if (string.IsNullOrEmpty(attendance.LeaveCode))
                                result += "AB";
                            else
                                result += attendance.LeaveCode;
                       
                        result += "</Td>";

                        result += "<Td align='center' style='font-size:10.0pt; font-family:Calibri; color:black;'>";
                            if(string.IsNullOrEmpty(attendance.StartTime))
                                result += "AB";
                            else
                                result += attendance.StartTime;                      
                        result += "</Td>";

                        result += "<Td align='center' style='font-size:10.0pt; font-family:Calibri; color:black;'>";
                            if (string.IsNullOrEmpty(attendance.EndTime))
                                result += "AB";
                            else
                                result += attendance.EndTime;                     
                        result += "</Td>";

                        result += "</TR>";
                    }

                    result += "<tr height='35px' style='border-color:#fff;'><td style='border-color:#fff;'></td></tr>";

                }


                // Get DataTable Column's Row
                //foreach (DataRow dtRow in dt.Rows)
                //{
                //    //Write in new row
                //    result += "<TR height='20px'>";
                //    result += "<td style='border-color:#fff;'></td>";

                //    for (int i = 0; i <= dt.Columns.Count - 1; i++)
                //    {
                //        if (i == 0)
                //        {
                //            result += "<Td align='center' style='font-size:10.0pt; font-family:Calibri; color:black;'>";
                //            result += Convert.ToDateTime(dtRow[i]).ToString("dd-MMM-yy");
                //            result += "</Td>";
                //        }
                //        else
                //        {
                //            result += "<Td align='center' style='font-size:10.0pt; font-family:Calibri; color:black;'>";
                //            if (dtRow[i].ToString() == "")
                //                result += "AB";
                //            else
                //                result += dtRow[i].ToString();
                //            result += "</Td>";
                //        }
                //    }

                //    result += "</TR>";
                //}

                //total prsent column

                var arrayNames = (from DataColumn x
                  in dtForCount.Columns.Cast<DataColumn>()
                                  select x.ColumnName).ToArray();

                result += "<TR height='20px'><td colspan='2' align='center'><b>Name</b></td>";
                for (int i = 2; i < arrayNames.Length; i++)
                {
                    result += "<td align='center'>";
                    //float days1 = 0;
                    //float Presnt = (float)dtForCount.Select("[" + dtForCount.Columns[i].Caption + "]='PR'").Length;
                    //float halfday = (float)dtForCount.Select("[" + dtForCount.Columns[i].Caption + "]='HD'").Length;
                    //if (halfday > 0)
                    //{
                    //    days1 = Presnt + (halfday / 2);
                    //}
                    //else
                    //{
                    //    days1 = Presnt;
                    //}
                    result += arrayNames[i];
                    result += "</td>";
                }
                result += "</TR>";


                //total prsent column

                result += "<TR height='20px'><td colspan='2' align='center'><b>Total Present Days</b></td>";
                for (int i = 2; i < dtForCount.Columns.Count; i++)
                {
                    result += "<td align='center'>";
                    float days1 = 0;
                    float Presnt = (float)dtForCount.Select("[" + dtForCount.Columns[i].Caption + "]='PR'").Length;
                    float halfday = (float)dtForCount.Select("[" + dtForCount.Columns[i].Caption + "]='HD'").Length;
                    if (halfday > 0)
                    {
                        days1 = Presnt + (halfday / 2);
                    }
                    else
                    {
                        days1 = Presnt;
                    }
                    result += days1.ToString();
                    result += "</td>";
                }
                result += "</TR>";


                //row for flexi/comp-off/holiday

                result += "<TR height='20px'><td colspan='2' align='center'><b>Flexi Leave + Comp-Off + Holiday</b></td>";
                for (int i = 2; i < dtForCount.Columns.Count; i++)
                {
                    result += "<td align='center'>";
                    var days2 = dtForCount.Select("[" + dtForCount.Columns[i].Caption + "]='FL' OR [" + dtForCount.Columns[i].Caption + "]='COL' OR [" + dtForCount.Columns[i].Caption + "]='PH' OR [" + dtForCount.Columns[i].Caption + "]='FLB' OR [" + dtForCount.Columns[i].Caption + "]='SP'").Length;
                    result += days2;
                    result += "</td>";
                }
                result += "</TR>";

                //row for Total Leaves

                result += "<TR height='20px'><td colspan='2' align='center'><b>Total Leaves</b></td>";
                for (int i = 2; i < dtForCount.Columns.Count; i++)
                {
                    result += "<td align='center'>";
                    float Tleaves = (float)dtForCount.Select("[" + dtForCount.Columns[i].Caption + "]='PL'").Length + (float)dtForCount.Select("[" + dtForCount.Columns[i].Caption + "]='AB'").Length + (float)dtForCount.Select("[" + dtForCount.Columns[i].Caption + "] is null").Length;
                    float halfleaves = (float)dtForCount.Select("[" + dtForCount.Columns[i].Caption + "]='HD'").Length;
                    if (halfleaves > 0)
                        Tleaves = Tleaves + (halfleaves / 2);
                    result += Tleaves.ToString();
                    result += "</td>";
                }
                result += "</TR>";

                //add row for Round-off

                result += "<TR  height='20px'><td colspan='2' align='center'><b>Round-Off Days</b></td>";


                for (int i = 2; i < dtForCount.Columns.Count; i++)
                {
                    var noOfWeekOff = Convert.ToInt32(dtForCount.Select("[" + dtForCount.Columns[i].Caption + "]='WO'").Length);
                    double notJoinedDays = Convert.ToInt32(dtForCount.Select("[" + dtForCount.Columns[i].Caption + "]='" + notJoinedCode + "'").Length);

                    var days = (DaysinMonth - noOfWeekOff);
                    var billingDays = 24.0;
                    result += "<td align='center'>";
                    if (notJoinedDays > 0)
                    {
                        int holidays = dtForCount.Select("[" + dtForCount.Columns[i].Caption + "]='FL' OR [" + dtForCount.Columns[i].Caption + "]='COL' OR [" + dtForCount.Columns[i].Caption + "]='PH' OR [" + dtForCount.Columns[i].Caption + "]='FLB' OR [" + dtForCount.Columns[i].Caption + "]='SP'").Length;

                        billingDays = ((DaysinMonth - notJoinedDays) / DaysinMonth) * 24.0;

                        double count = billingDays - ((DaysinMonth - notJoinedDays) - noOfWeekOff);
                        int iCount = (int)Math.Round(count);
                        result += iCount.ToString();
                        result += "</td>";
                    }
                    else
                    {
                        if ((DaysinMonth - weekoffcount) > 24)
                            result += ((DaysinMonth - weekoffcount) - 24).ToString();
                        else if ((DaysinMonth - weekoffcount) < 24)
                            result += (24 - (DaysinMonth - weekoffcount)).ToString();
                        else
                            result += "0";
                        result += "</td>";
                    }
                }
                result += "</TR>";

                //***************** Modified by Suman Kumar Das on 12 Mar 2021 - End  ********************
                //add row total billing man days

                result += "<TR height='20px'><td colspan='2' border='1' borderColor='#aaaaaa' cellSpacing='0' cellPadding='0' align='center' style='font-size:10.0pt; font-family:Calibri; background:#806000; color:white;'><b>Total Billable Man-days - " + date[0] + " " + date[1] + "</b></td>";



                for (int i = 2; i < dtForCount.Columns.Count; i++)
                {
                    result += "<td border='1' borderColor='#aaaaaa' cellSpacing='0' cellPadding='0' align='center' style='font-size:10.0pt; font-family:Calibri; background:#806000; color:white;'><b>";

                    double halfday = dtForCount.Select("[" + dtForCount.Columns[i] + "]='HD'").Length;
                    double present = dtForCount.Select("[" + dtForCount.Columns[i] + "]='PR'").Length + (halfday / Convert.ToInt32(2));
                    int holidays = dtForCount.Select("[" + dtForCount.Columns[i].Caption + "]='FL' OR [" + dtForCount.Columns[i].Caption + "]='COL' OR [" + dtForCount.Columns[i].Caption + "]='PH' OR [" + dtForCount.Columns[i].Caption + "]='FLB' OR [" + dtForCount.Columns[i].Caption + "]='SP'").Length;
                    var roundOff = DaysinMonth - dtForCount.Select("[" + dtForCount.Columns[i].Caption + "]='WO'").Length;
                    double notJoinedDays = Convert.ToInt32(dtForCount.Select("[" + dtForCount.Columns[i].Caption + "]='" + notJoinedCode + "'").Length);
                    double billingDays = 24.0;

                    double round_Off = 0.0;
                    int iRoundOff = 0;

                    if (notJoinedDays == 0)
                    {
                        if (roundOff > billingDays)
                        {
                            present = present - 1;
                        }
                        if (roundOff < billingDays)
                        {
                            present = present + (billingDays - roundOff);
                        }
                    }
                    else
                    {
                        var noOfWeekOff = Convert.ToInt32(dtForCount.Select("[" + dtForCount.Columns[i].Caption + "]='WO'").Length);
                        billingDays = ((DaysinMonth - notJoinedDays) / DaysinMonth) * 24.0;

                        round_Off = billingDays - ((DaysinMonth - notJoinedDays) - noOfWeekOff);
                        iRoundOff = (int)Math.Round(round_Off);
                        // present = present + round_Off;
                        present = present + iRoundOff;
                    }
                    result += Convert.ToString(present + holidays);
                    result += "</b></td>";
                }


                result += "</TR>";

                result += "<tr></tr><tr><td height='25px' style='border-color:#fff;'></td></tr>";

                //add a row for checked by and Approved by
                result += "<tr><td style='border-color:#fff;'></td><td align='center' colspan='2' style='border-color:#fff;'>Verified By</td><td style='border-color:#fff;'></td><td align='center' colspan='2' style='border-color:#fff;'>Reviewed By</td></tr><tr></tr>";
                DataSet ds = obj.checkTimesheetStatus(cid, teamId, Mname);
                DataTable timesheet = ds.Tables[1];
                if (timesheet.Rows.Count > 0)
                {
                    result += "<tr><td style='border-color:#fff;'></td><td align='center' colspan='2' style='border-color:#fff;'><b>";
                    result += timesheet.Rows[0]["VerifyName"];
                    result += "</b></td><td style='border-color:#fff;'></td><td style='border-color:#fff;' colspan='2' align='center'><b>";
                    if (!(timesheet.Rows[0]["ReviewBy"] == null || timesheet.Rows[0]["ReviewBy"].ToString() == ""))
                        result += timesheet.Rows[0]["ReviewName"];
                    result += "</b></td></tr>";
                }
                result += "<tr><td height='6px' style='border-color:#fff'></td></tr>";

            }

            result += "</Table>";

            result += "<div style='font-size:10.0pt; font-family:Calibri;'><b>Note:</b> This is a system generated document and does not require any signature.For any queries/issues, please contact to CAMS Support Team.</div>";

            return result;
        }
        #endregion
    }
}