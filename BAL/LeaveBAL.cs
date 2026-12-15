using CAMS.DAL;
using CAMS.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;

namespace CAMS.BAL
{
    public class LeaveBAL
    {
        LeaveDAL objDAL = new LeaveDAL();
        public List<SelectListItem> getListLeaveType(string domain)
        {
            List<SelectListItem> leavetype = new List<SelectListItem>();
            DataTable dt = objDAL.getListLeaveType(domain);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    leavetype.Add(new SelectListItem { Text = dt.Rows[i]["type"].ToString(), Value = dt.Rows[i]["id"].ToString() });
                }
            }
            return leavetype;
        }

        public int addLeave(Leave _leave,LoginModel _user)
        {
            int res = 0;
            foreach (var leave in _leave.LeaveDetails)
            {
                int r1 = objDAL.addLeave(leave, _user.DomainID);
                if (r1 > 0)
                    res += r1;
            }
            return res;
        }

        public List<LeaveModel> getAllLeaves(string Domain)
        {
            List<LeaveModel> leaveslist = new List<LeaveModel>();
            DataTable dt = objDAL.getAllLeaves(Domain);
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    LeaveModel leave = new LeaveModel();
                    leave.Id = Convert.ToInt32(dt.Rows[i]["Id"]);
                    leave.LeaveDate = Convert.ToDateTime(dt.Rows[i]["LeaveDate"].ToString());
                    leave.LeaveType = dt.Rows[i]["type"].ToString();
                    leave.domain = dt.Rows[i]["DomainId"].ToString();
                    leave.Remark = dt.Rows[i]["Remark"].ToString();
                    leave.status = dt.Rows[i]["Status"].ToString();
                    leave.LeaveSubType = dt.Rows[i]["LeaveSubType"].ToString();
                    leave.ApprovedBy = dt.Rows[i]["ApprovedBy"].ToString();
                    leaveslist.Add(leave);
                }
            }
            return leaveslist;
        }

        public DataTable getHolidayslistWithinDate(DateTime startdate, DateTime endDate,string domain)
        {
            return objDAL.getHolidayslistWithinDate(startdate, endDate, domain); ;
        }

        public  int changeLeaveStatus(int id,string status,string domain, string comment)
        {
            int res = objDAL.changeLeaveStatus(id, status, domain,comment);
            return res;
        }
        

        public DataTable getReportingManager(string Domain, string leavedate,string leavetype)
        {
            return objDAL.getReportingManager(Domain,leavedate,leavetype);   
        }

        public DataTable getConsultantDeatils(string leaveids)
        {
            return objDAL.getConsultantDeatils(leaveids);
        }

        //public DataTable getLeavesOfPerticularMonth(int month, int year)
        //{
        //    DataTable dt = new DataTable();
        //        dt = objDAL.getLeavesOfPerticularMonth(month, year);
        //    return dt;
        //}

        //public string getWeekendDayscount(int month, int year)
        //{
        //    string res="";
        //    int weekday = 0;int holiday = 0;
        //    DataTable dt = new DataTable();
        //    dt = objDAL.getLeavesOfPerticularMonth(month, year);
        //    if (dt.Rows.Count > 0)
        //    {
        //        foreach(DataRow dr in dt.Rows)
        //        {
        //            if (dr["LeaveCode"].ToString() == "WO")
        //                weekday = Convert.ToInt32(dr["HolidayCount"]);
        //            if (dr["LeaveCode"].ToString() == "H")
        //                holiday = Convert.ToInt32(dr["HolidayCount"]);
        //        }
        //    }
        //    res = weekday + " " + holiday;
        //    return res;
        //}
    }
}