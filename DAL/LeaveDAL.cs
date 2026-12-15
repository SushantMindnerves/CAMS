using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Configuration;

namespace CAMS.DAL
{
    public class LeaveDAL
    {
        string strConnectionString = string.Empty;
        public LeaveDAL()
        {
            strConnectionString = WebConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
        }

        public DataTable getListLeaveType(string domain)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_GET_LEAVEMASTER", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@DomainId", domain);
                conn.Open();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
            }
            return dt;
        }

        public int addLeave(Models.LeaveModel leave, string _user)
        {
            int res = 0;
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_STORED_LEAVE_DETAILS", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@domainId", _user);
                cmd.Parameters.AddWithValue("@leaveDate", leave.LeaveDate);
                if (leave.LeaveType == null)
                    cmd.Parameters.AddWithValue("@leaveType", DBNull.Value);
                else
                    cmd.Parameters.AddWithValue("@leaveType", leave.LeaveType);
                if (leave.Remark == null)
                    cmd.Parameters.AddWithValue("@remark", DBNull.Value);
                else
                    cmd.Parameters.AddWithValue("@remark", leave.Remark);
                if (leave.LeaveSubType == null)
                    cmd.Parameters.AddWithValue("@leaveSubType", DBNull.Value);
                else
                    cmd.Parameters.AddWithValue("@leaveSubType", leave.LeaveSubType);
                conn.Open();
                res = cmd.ExecuteNonQuery();
                conn.Close();
            }
            return res;
        }

        public DataTable getAllLeaves(string Domain)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_GET_ALL_LEAVES", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@DomainId", Domain);
                conn.Open();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
            }
            return dt;
        }

        public DataTable getHolidayslistWithinDate(DateTime startdate, DateTime endDate,string domain)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_GET_LEAVE_WITHINTWODATES", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@LeaveStart", startdate);
                cmd.Parameters.AddWithValue("@LeaveEnd", endDate);
                cmd.Parameters.AddWithValue("@DomainId", domain);
                conn.Open();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
            }
            return dt;
        }

        public int changeLeaveStatus(int id, string status, string domain,string comment)
        {
            int res = 0;
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_CHANGE_LEAVESTATUS", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@LeaveId", id);
                cmd.Parameters.AddWithValue("@Domain", domain);
                cmd.Parameters.AddWithValue("@iStatus", status);
                if (comment == null)
                    cmd.Parameters.AddWithValue("@comment", DBNull.Value);
                else
                    cmd.Parameters.AddWithValue("@comment", comment);
                conn.Open();
                res = cmd.ExecuteNonQuery();
                conn.Close();
            }
            return res;
        }

        public DataTable getReportingManager(string Domain,string leavedate, string leavetype)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("USP_GET_REPORTINGMANAGER", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@DomainId", Domain);
                if (leavedate != null)
                    cmd.Parameters.AddWithValue("@leaveDate", Convert.ToDateTime(leavedate));
                else
                    cmd.Parameters.AddWithValue("@leaveDate", DBNull.Value);
                if (leavetype != null)
                    cmd.Parameters.AddWithValue("@leaveType", Convert.ToInt32(leavetype));
                else
                    cmd.Parameters.AddWithValue("@leaveType", DBNull.Value);
                conn.Open();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
            }
            return dt;
        }

        public DataTable getConsultantDeatils(string bulkleave)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("USP_LEAVE_STATUSFORMAIL", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@BulkLeave", bulkleave);
                conn.Open();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
            }
            return dt;
        }

        //public DataTable getLeavesOfPerticularMonth(int month, int year)
        //{
        //    DataTable dt = new DataTable();
        //    using (SqlConnection conn = new SqlConnection(strConnectionString))
        //    {
        //        SqlCommand cmd = new SqlCommand("SP_GET_Suzlon_leaves", conn);
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.Clear();
        //        cmd.Parameters.AddWithValue("@iMonth", month);
        //        cmd.Parameters.AddWithValue("@year", year);
        //        conn.Open();
        //        dt.Load(cmd.ExecuteReader());
        //        conn.Close();
        //    }
        //    return dt;
        //}
    }
}