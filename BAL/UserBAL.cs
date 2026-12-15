using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using CAMS.Models;
using System.Web.Configuration;
using System.Data.SqlClient;
using System.Data;
using CAMS.DAL;
using System.Configuration;

namespace CAMS.BAL
{
    public class UserBAL
    {
        UserDAL objDal = new UserDAL();

        public DataTable validateVendors(LoginModel _loginmodel)
        {
            DataTable dt = new DataTable();
            dt = objDal.validateVendors(_loginmodel);
            return dt;
        }

        public int checkAttendanceMark(string domain)
        {
            int count = 0;
            count = objDal.checkAttendanceMark(domain);
            return count;
        }

        public int MarkAttendance(string domain)
        {
            int count = 0;
            count = objDal.MarkAttendance(domain);
            return count;
        }

        public int AddManualPunch(PunchModel punch)
        {
            int count = 0;
            count = objDal.AddManualPunch(punch);
            return count;
        }

        public List<PunchModel> getPunchDetails(string domain)
        {
            List<PunchModel> punchlist = new List<PunchModel>();
            DataTable dt = objDal.getPunchDetails(domain);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    PunchModel punch = new PunchModel();
                    punch.PunchId = Convert.ToInt32(row["Id"]);
                    punch.DomainId = row["DomainId"].ToString();
                    punch.PunchDate = Convert.ToDateTime(row["PunchDate"]);
                    punch.PunchTime = row["PunchTime"].ToString();
                    punch.SystemTime = row["SystemTime"].ToString();
                    if(!(row["DiffInMin"].ToString()== "" || row["DiffInMin"] == null))
                        punch.DiffInMinute = Convert.ToInt32(row["DiffInMin"]);
                    punch.Type = row["Type"].ToString();
                    punch.Reason = row["Reason"].ToString();
                    punch.DomainName = row["DomainName"].ToString();
                    punchlist.Add(punch);
                }
            }
            return punchlist;
        }

        public List<Attendance> GetAttendanceVendor(string domain, int month, int year,string startDate,string endDate)
        {
            List<Attendance> AttendList = new List<Attendance>();
            DataTable dt = objDal.getAttendanceForPerticularVendor(month, year, domain, startDate, endDate);
            //DataTable holidays = objDal.getListOfHolidays(year, month);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    Attendance at = new Attendance();
                    at.ADate = Convert.ToDateTime(dt.Rows[i]["date"]);
                    at.code = dt.Rows[i]["LeaveCode"].ToString();
                    at.EntryTime = dt.Rows[i]["StartTime"].ToString();
                    at.ExitTime = dt.Rows[i]["EndTime"].ToString();
                    at.Workinghour = dt.Rows[i]["WorkingHour"].ToString();
                    if (!(at.code == "WO" || at.code == "PH"))
                    {
                        at.StdInTime = ConfigurationManager.AppSettings["stdInTime"].ToString();
                        at.StdOutTime = ConfigurationManager.AppSettings["stdOutTime"].ToString();
                    }
                    if (dt.Rows[i]["LeaveCode"].ToString() == "")
                    {
                        at.FirstHalf = "AB"; at.SecondHalf = "AB"; at.Status = "AB";
                    }else {
                        at.Status = dt.Rows[i]["LeaveCode"].ToString();
                    }
                    if (dt.Rows[i]["LeaveCode"].ToString() == "PR")
                    {
                        at.FirstHalf = "PR";
                        at.SecondHalf = "PR";
                    }
                    if (dt.Rows[i]["LeaveType"].ToString() == "HD")
                    {
                        if (dt.Rows[i]["LeaveSubType"].ToString() == "First Half")
                        {
                            at.FirstHalf = "AB";
                            at.SecondHalf = "PR";
                        }
                        if (dt.Rows[i]["LeaveSubType"].ToString() == "Second Half")
                        {
                            at.SecondHalf = "AB";
                            at.FirstHalf = "PR";
                        }
                    }
                    if (!(at.EntryTime == null || at.EntryTime == ""))
                    {
                        TimeSpan diff;
                        DateTime stdInTime = Convert.ToDateTime(ConfigurationManager.AppSettings["stdInTime"].ToString());
                        //DateTime stdInTime = Convert.ToDateTime("09:31:00");
                        DateTime EntryTime = Convert.ToDateTime(at.EntryTime);
                        if (stdInTime < EntryTime)
                        {
                            diff = EntryTime.Subtract(stdInTime);
                            at.LateBy = diff.ToString();
                            if (!(dt.Rows[i]["LeaveType"].ToString() == "" || dt.Rows[i]["LeaveType"].ToString() == "HD"))
                                at.FirstHalf = dt.Rows[i]["LeaveType"].ToString();
                            else
                                at.FirstHalf = "AB";
                        } else {
                            if (at.Workinghour != "")
                            {
                                int HDHrInMin = Convert.ToInt32(ConfigurationManager.AppSettings["HDHrInMin"].ToString());
                                at.FirstHalf = (Convert.ToInt32(at.Workinghour) >= HDHrInMin) ? "PR" : "";
                            }
                                
                        }
                    }
                    if (!(at.ExitTime == null || at.ExitTime == "")) {
                        TimeSpan diff;
                        DateTime stdOutTime = Convert.ToDateTime(ConfigurationManager.AppSettings["stdOutTime"].ToString());
                        DateTime ExitTime = Convert.ToDateTime(at.ExitTime);
                        if (ExitTime < stdOutTime)
                        {
                            if (at.Workinghour != "")
                            {
                                int WHrInMin = Convert.ToInt32(ConfigurationManager.AppSettings["WHrInMin"].ToString());
                                int SLHrInMin = Convert.ToInt32(ConfigurationManager.AppSettings["SLHrInMin"].ToString());
                                if (Convert.ToInt32(at.Workinghour) >= WHrInMin || (Convert.ToInt32(at.Workinghour)>=SLHrInMin && at.FirstHalf=="PS")){
                                    at.SecondHalf = "PR";
                                }
                                else {
                                    diff = stdOutTime.Subtract(ExitTime);
                                    at.EarlyBy = diff.ToString();
                                    if (!(dt.Rows[i]["LeaveType"].ToString() == "" || dt.Rows[i]["LeaveType"].ToString() == "HD"))
                                        at.SecondHalf = dt.Rows[i]["LeaveType"].ToString();
                                    else
                                        at.SecondHalf = "AB";
                                }
                            }
                        }else {
                            if (at.Workinghour != "")
                            {
                                int HDHrInMin = Convert.ToInt32(ConfigurationManager.AppSettings["HDHrInMin"].ToString());
                                at.SecondHalf = (Convert.ToInt32(at.Workinghour) >= HDHrInMin) ? "PR" : "";
                            }
                        }
                    }
                    AttendList.Add(at);
                }
            }
            return AttendList;
        }

        public DataTable InsertWorkingStopTime(string domain)
        {
            DataTable dt = new DataTable();
            dt = objDal.InsertWorkingStopTime(domain);
            return dt;
        }
    }
}