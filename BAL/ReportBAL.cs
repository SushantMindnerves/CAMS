using CAMS.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace CAMS.BAL
{
    public class ReportBAL
    {
        ReportDAL objDAL = new ReportDAL();

        // BOC Sourav
        public List<SelectListItem> getAllVendorInfo(string Domain)
        {
            List<SelectListItem> vendorlist = new List<SelectListItem>();
            DataTable dt = objDAL.GetVendorList(1, Domain);
            if (dt.Rows.Count > 0)
            {
               // vendorlist.Add(new SelectListItem { Text = "All", Value = "All" });
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    vendorlist.Add(new SelectListItem { Text = dt.Rows[i]["Name"].ToString(), Value = dt.Rows[i]["CompId"].ToString() });
                }
            }
            return vendorlist;
        }


       
        // EOC Sourav
        public List<SelectListItem> getComapnyVendorsList(string Domain)
        {
            List<SelectListItem> complist = new List<SelectListItem>();
            DataTable dt = objDAL.getVendorCompanyList(0,Domain);
            if (dt.Rows.Count > 0)
            {
               // complist.Add(new SelectListItem { Text = "All", Value = "All" });
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    complist.Add(new SelectListItem { Text = dt.Rows[i]["CompName"].ToString(), Value = dt.Rows[i]["CompId"].ToString() });
                }
            }
            return complist;
        }

        public List<SelectListItem> getTeamListUnderManager(string domain, int compId=0)
        {
            List<SelectListItem> teamlist = new List<SelectListItem>();
            DataTable dt = new DataTable();
            dt = objDAL.getTeamListUnderManager(domain, compId);
            if (dt.Rows.Count > 0)
            {
               // teamlist.Add(new SelectListItem { Text = "All", Value = "All" });
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    teamlist.Add(new SelectListItem { Text = dt.Rows[i]["Team"].ToString(), Value = dt.Rows[i]["Id"].ToString() });
                }
            }
            return teamlist;
        }

        public DataTable getMonthReportVendorCompany(int month, int year, int? ComId, int? TeamId, string ManagerDomainId, string notJoined, bool IsReviewer)
        {
            DataTable dt = new DataTable();
            dt = objDAL.getMonthReportVendorCompany(month, year, ComId, TeamId, ManagerDomainId, notJoined, IsReviewer);
            if (dt.Rows.Count > 0)
            {
                DataColumn column = new DataColumn();
                column.DataType = Type.GetType("System.String");
                column.AllowDBNull = false;
                column.Caption = "Day";
                column.ColumnName = "Day";
                // Add the column to the table. 
                dt.Columns.Add(column);
                column.SetOrdinal(1);
                foreach (DataRow d in dt.Rows)
                {
                    d["Day"] = Convert.ToDateTime(d["Date"]).ToString("dddd");
                }
            }
            return dt;
        }


        public DataTable getMonthReportVendorCompanyPDF(int month, int year, int? ComId, int? TeamId, string ManagerDomainId, string notJoined, bool IsReviewer)
        {
            DataTable dt = new DataTable();
            dt = objDAL.getMonthReportVendorCompanyPDF(month, year, ComId, TeamId, ManagerDomainId, notJoined, IsReviewer);
            if (dt.Rows.Count > 0)
            {
                DataColumn column = new DataColumn();
                column.DataType = Type.GetType("System.String");
                column.AllowDBNull = false;
                column.Caption = "Day";
                column.ColumnName = "Day";
                // Add the column to the table. 
                dt.Columns.Add(column);
                column.SetOrdinal(1);
                foreach (DataRow d in dt.Rows)
                {
                    d["Day"] = Convert.ToDateTime(d["Date"]).ToString("dddd");
                }
            }
            return dt;
        }

        public DataTable getMonthReportForTeam(int month, int year, string team, string domain)
        {
            DataTable dt = new DataTable();
            dt = objDAL.getMonthReportForTeam(month, year, team, domain);
            if (dt.Rows.Count > 0)
            {
                DataColumn column = new DataColumn();
                column.DataType = Type.GetType("System.String");
                column.AllowDBNull = false;
                column.Caption = "Day";
                column.ColumnName = "Day";
                // Add the column to the table. 
                dt.Columns.Add(column);
                column.SetOrdinal(1);
                foreach (DataRow d in dt.Rows)
                {
                    d["Day"] = Convert.ToDateTime(d["Date"]).ToString("ddd");
                }
            }
            return dt;
        }

        public DataTable getSingleVendorCompanyDetails(int compId)
        {
            DataTable dt = new DataTable();
            dt = objDAL.getVendorCompanyList(compId,null);
            return dt;
        }

        public DataTable getYearReportForDashboard(int year, string domain)
        {
            DataTable dt = new DataTable();
            dt = objDAL.getYearReportForDashboard(year, domain);
            return dt;
        }

        public List<DataTable> getDashboardPendingTask(string domain)
        {
            List<DataTable> tasklist = new List<DataTable>();
            DataSet ds = objDAL.getDashboardPendingTask(domain);
            if (ds.Tables.Count > 0) {
                foreach (DataTable dt in ds.Tables)
                {
                    tasklist.Add(dt);
                }
            }
            return tasklist;
        }

        public DataTable AddTimesheetStatus(string month, string domain, int company,int? teamId, string status)
        {
            DataTable dt = new DataTable();
            dt = objDAL.AddTimesheetStatus(month,domain,company, teamId,status);
            return dt;
        }
        public DataSet checkTimesheetStatus(int? compId,int? teamId, string month) {
            DataSet ds = new DataSet();
            ds = objDAL.checkTimesheetStatus(compId, teamId,month);
            return ds;
        }
        public DataTable GetTimesheetManger(int CompId, int? TeamId) {
            int TId = TeamId ?? 0;
            return objDAL.GetTimesheetManger(CompId, TId);
        }
    }
}