using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Configuration;

namespace CAMS.DAL
{
    public class ReportDAL
    {
        string strConnectionString = string.Empty;

        public ReportDAL()
        {
            strConnectionString = WebConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
        }
        // BOC Sourav
        //GET LIST OF ALL VENDORS BY compID -- USP_GetVendorList
        public DataTable GetVendorList(int compId, string domain)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("USP_GET_VENDOR_LIST", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                if (compId >= 0)
                    cmd.Parameters.AddWithValue("@CompId", compId);
                else
                    cmd.Parameters.AddWithValue("@CompId", DBNull.Value);
                if (domain != null)
                    cmd.Parameters.AddWithValue("@DomainId", domain);
                else
                    cmd.Parameters.AddWithValue("@DomainId", DBNull.Value);
                conn.Open();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
            }
            return dt;
        }
        // EOC Sourav

        public DataTable getVendorCompanyList(int compId,string domain)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_GET_VENDORSCOMPANYLIST", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                if (compId > 0)
                    cmd.Parameters.AddWithValue("@CompId", compId);
                else
                    cmd.Parameters.AddWithValue("@CompId", DBNull.Value);
                if(domain != null)
                    cmd.Parameters.AddWithValue("@DomainId", domain);
                else
                    cmd.Parameters.AddWithValue("@DomainId", DBNull.Value);
                conn.Open();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
            }
            return dt;
        }

        public DataTable getTeamListUnderManager(string domain, int compId)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_GET_TEAM_LIST", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@iDomainId", domain);
                cmd.Parameters.AddWithValue("@CompId", compId);
                conn.Open();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
            }
            return dt;
        }

        public DataTable getMonthReportVendorCompany(int month, int year, int? ComId, int? TeamId, string ManagerDomainId, string notJoined, bool IsReviewer)
        {
            DataTable dtReport = new DataTable();
            DataTable dtJoiningDates = new DataTable();
            DataTable dtNewJoinee = new DataTable();
            if (TeamId == null) TeamId = 0;

            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_Attendance_for_VendorCompany", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@iMonth", month);
                cmd.Parameters.AddWithValue("@iyear", year);
                cmd.Parameters.AddWithValue("@compId", ComId);
                cmd.Parameters.AddWithValue("@teamId", TeamId);
                cmd.Parameters.AddWithValue("@managerDomainId", ManagerDomainId);
                if(IsReviewer==true)
                    cmd.Parameters.AddWithValue("@isReviewer", 1);
                else
                    cmd.Parameters.AddWithValue("@isReviewer", 0);
                conn.Open();
                dtReport.Load(cmd.ExecuteReader());
                conn.Close();
            }
            DataRow[] drNew;
            DataRow[] drCur;
            dtJoiningDates = getJoiningDates(ComId, TeamId);
            drNew = dtJoiningDates.Select("JoinMonth = " + month + " And JoinYear = " + year);
            if (drNew.Length > 0)
            {
                dtNewJoinee = drNew.CopyToDataTable();

                foreach (DataColumn col in dtReport.Columns) col.ReadOnly = false;

                string sCurColName = string.Empty;
                for (int iRow = 0; iRow < dtReport.Rows.Count; iRow++)
                {
                    for (int iCol = 1; iCol < dtReport.Columns.Count; iCol++)
                    {
                        sCurColName = dtReport.Columns[iCol].ColumnName;
                        drCur = dtNewJoinee.Select("Name = '" + sCurColName + "'");
                        if (drCur.Length > 0)
                        {
                            if (Convert.ToDateTime(dtReport.Rows[iRow]["Date"]) < Convert.ToDateTime(drCur.CopyToDataTable().Rows[0]["JoiningDate"]))
                            {
                                dtReport.Rows[iRow][iCol] = notJoined;
                            }
                        }
                    }
                }
            }
            return dtReport;
        }



        public DataTable getMonthReportVendorCompanyPDF(int month, int year, int? ComId, int? TeamId, string ManagerDomainId, string notJoined, bool IsReviewer)
        {
            DataTable dtReport = new DataTable();
            DataTable dtJoiningDates = new DataTable();
            DataTable dtNewJoinee = new DataTable();
            if (TeamId == null) TeamId = 0;

            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("[SP_Attendance_for_VendorCompany_PDF]", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@iMonth", month);
                cmd.Parameters.AddWithValue("@iyear", year);
                cmd.Parameters.AddWithValue("@compId", ComId);
                cmd.Parameters.AddWithValue("@teamId", TeamId);
                cmd.Parameters.AddWithValue("@managerDomainId", ManagerDomainId);
                if (IsReviewer == true)
                    cmd.Parameters.AddWithValue("@isReviewer", 1);
                else
                    cmd.Parameters.AddWithValue("@isReviewer", 0);
                conn.Open();
                dtReport.Load(cmd.ExecuteReader());
                conn.Close();
            }
            DataRow[] drNew;
            DataRow[] drCur;
            dtJoiningDates = getJoiningDates(ComId, TeamId);
            drNew = dtJoiningDates.Select("JoinMonth = " + month + " And JoinYear = " + year);
            if (drNew.Length > 0)
            {
                dtNewJoinee = drNew.CopyToDataTable();

                foreach (DataColumn col in dtReport.Columns) col.ReadOnly = false;

                string sCurColName = string.Empty;
                for (int iRow = 0; iRow < dtReport.Rows.Count; iRow++)
                {
                    for (int iCol = 1; iCol < dtReport.Columns.Count; iCol++)
                    {
                        sCurColName = dtReport.Columns[iCol].ColumnName;
                        drCur = dtNewJoinee.Select("Name = '" + sCurColName + "'");
                        if (drCur.Length > 0)
                        {
                            if (Convert.ToDateTime(dtReport.Rows[iRow]["Date"]) < Convert.ToDateTime(drCur.CopyToDataTable().Rows[0]["JoiningDate"]))
                            {
                                dtReport.Rows[iRow][iCol] = notJoined;
                            }
                        }
                    }
                }
            }
            return dtReport;
        }

        public DataTable getJoiningDates(int? ComId, int? TeamId)
        {
            DataTable dtJoiningDates = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_GET_Joining_Dates", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@compId", ComId);
                cmd.Parameters.AddWithValue("@teamId", TeamId);
                conn.Open();
                dtJoiningDates.Load(cmd.ExecuteReader());
                conn.Close();
            }
            return dtJoiningDates;
        }

        public DataTable getMonthReportForTeam(int month, int year, string team, string domain)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_Attendance_for_Team", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@iMonth", month);
                cmd.Parameters.AddWithValue("@iyear", year);
                cmd.Parameters.AddWithValue("@team", team);
                cmd.Parameters.AddWithValue("@Domain", domain);
                conn.Open();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
            }
            return dt;
        }

        public DataTable GetTimesheetManger(int CompId, int TeamId)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("Usp_Get_TimesheetApprover", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@CompId", CompId);
                cmd.Parameters.AddWithValue("@TeamId", TeamId);
                conn.Open();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
            }
            return dt;
        }

        public DataTable getYearReportForDashboard(int year,string domain)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_YEAR_REPORT_FOR_PERTICULARUSER", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                if (domain != null)
                    cmd.Parameters.AddWithValue("@DomainId", domain);
                else
                    cmd.Parameters.AddWithValue("@DomainId", DBNull.Value);
                cmd.Parameters.AddWithValue("@iYear", year);
                conn.Open();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
            }
            return dt;
        }

        public DataSet getDashboardPendingTask(string domain)
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_TodaysUpdateForManager", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@DomainId", domain);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
            }
            return ds;
        }

        public DataTable AddTimesheetStatus(string month, string domain, int company,int? teamId, string status)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_MAINTAIN_TIMESHEET", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@Domain", domain);
                cmd.Parameters.AddWithValue("@iMonth", month);
                cmd.Parameters.AddWithValue("@iStatus", status);
                if (company > 0)
                    cmd.Parameters.AddWithValue("@CompId", company);
                else
                    cmd.Parameters.AddWithValue("@CompId", DBNull.Value);
                cmd.Parameters.AddWithValue("@TeamId", teamId);
                conn.Open();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
            }
            return dt;
        }

        public DataSet checkTimesheetStatus(int? compId, int? teamId, string month)
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_CHECK_TIMESHEETSTATUS", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@iMonth", month);
                if (compId > 0)
                    cmd.Parameters.AddWithValue("@CompId", compId);
                else
                    cmd.Parameters.AddWithValue("@CompId", DBNull.Value);

                if (teamId > 0)
                    cmd.Parameters.AddWithValue("@TeamId", teamId);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
            }
            return ds;
        }
    }
}