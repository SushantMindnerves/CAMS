using CAMS.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Configuration;

namespace CAMS.DAL
{
    public class UserDAL
    {
        string strConnectionString = string.Empty;

        public UserDAL()
        {
            strConnectionString = WebConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
        }

        public DataTable validateVendors(LoginModel _loginmodel)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("USP_VALIDATEUSER", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                   // cmd.CommandTimeout = 600;
                    cmd.Parameters.AddWithValue("@DomainId", _loginmodel.DomainID);
                    con.Open();
                    dt.Load(cmd.ExecuteReader());
                    con.Close();
                }
            }
            return dt;
        }

        public int checkAttendanceMark(string domain)
        {
            int res = 0;
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_CHECK_ATTENDANCE_MARK", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DomainId", domain);
                con.Open();
                res = Convert.ToInt32(cmd.ExecuteScalar());
                con.Close();
            }
            return res;
        }

        public int MarkAttendance(string domain)
        {
            int res = 0;
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("USP_MARKATTENDANCE", con);
                cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@DomainId", domain);
                    cmd.Parameters.AddWithValue("@ADate", DateTime.Now.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@iStartTime",DateTime.Now);
                    con.Open();
                    res = cmd.ExecuteNonQuery();
                    con.Close();
            }
            return res;
        }

        public int AddManualPunch(PunchModel punch)
        {
            int res = 0;
            using (SqlConnection con = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_INSERT_PUNCHDETAILS", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DomainId", punch.DomainId);
                cmd.Parameters.AddWithValue("@PunchDate", punch.PunchDate);
                cmd.Parameters.AddWithValue("@PunchTime", punch.PunchTime);
                if (punch.SystemTime != null)
                    cmd.Parameters.AddWithValue("@SystemTime", punch.SystemTime);
                else
                    cmd.Parameters.AddWithValue("@SystemTime", DBNull.Value);
                cmd.Parameters.AddWithValue("@PunchType", punch.Type);
                cmd.Parameters.AddWithValue("@Reason", punch.Reason);
                cmd.Parameters.AddWithValue("@status", punch.status);
                con.Open();
                res = cmd.ExecuteNonQuery();
                con.Close();
            }
            return res;
        }

        public DataTable getPunchDetails(string domain)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnectionString)) {
                SqlCommand cmd = new SqlCommand("SP_GET_PUNCHDETAILS", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@Domain", domain);
                conn.Open();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
            }
            return dt;
        }

        public DataTable getAttendanceForPerticularVendor(int month, int year, string domain,string startDate,string endDate)
        {
            DataTable dt = new DataTable();
            DateTime StartDate = Convert.ToDateTime(startDate);
            DateTime EndDate = Convert.ToDateTime(endDate);
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("USP_GET_Specific_Vendor_Attendance", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                if (month != 0)
                    cmd.Parameters.AddWithValue("@iMonth", month);
                else
                    cmd.Parameters.AddWithValue("@iMonth", DBNull.Value);
                if(year!=0)
                    cmd.Parameters.AddWithValue("@iYear", year);
                else
                    cmd.Parameters.AddWithValue("@iYear", DBNull.Value);
                if (startDate != null)
                    cmd.Parameters.AddWithValue("@iStartDate", StartDate);
                else
                    cmd.Parameters.AddWithValue("@iStartDate", DBNull.Value);
                if (endDate != null)
                    cmd.Parameters.AddWithValue("@iEndDate", EndDate);
                else
                    cmd.Parameters.AddWithValue("@iEndDate", DBNull.Value);
                cmd.Parameters.AddWithValue("@iDomain", domain);
                conn.Open();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
            }
            return dt;
        }

        public DataTable getListOfHolidays(int year, int month)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_GET_Suzlon_leaves", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@iMonth", month);
                cmd.Parameters.AddWithValue("@year", year);
                conn.Open();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
            }
            return dt;
        }

        public DataTable InsertWorkingStopTime(string domain)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_STOP_USER_WORKING_HOUR", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@DomainId", domain);
                conn.Open();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
            }
            return dt; 
        }
    }
}