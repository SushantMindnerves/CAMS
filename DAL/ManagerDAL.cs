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
    public class ManagerDAL
    {
        string strConnectionString = string.Empty;
        public ManagerDAL()
        {
            strConnectionString = WebConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
        }

        public DataTable getAllManager(int id)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("USP_GET_MANAGER", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                if (id == 0)
                    cmd.Parameters.AddWithValue("@Id", DBNull.Value);
                else
                    cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
            }
            return dt;
        }

        public DataTable getRoles()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("USP_GET_ALLROLES", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
            }
            return dt;
        }

        public int AddEditManagerDetails(Manager mgr)
        {
            int res=0;
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("USP_ADDEDITMANAGER", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                if (mgr.id == null)
                    cmd.Parameters.AddWithValue("@iId", DBNull.Value);
                else
                    cmd.Parameters.AddWithValue("@iId", mgr.id);
                cmd.Parameters.AddWithValue("@iDomain", mgr.Domain.Trim());
                cmd.Parameters.AddWithValue("@iName", mgr.Name);
                cmd.Parameters.AddWithValue("@iEmail", mgr.Email.Trim());
                cmd.Parameters.AddWithValue("@iRoles",mgr.Roles);
                conn.Open();
                res = cmd.ExecuteNonQuery();
                conn.Close();
            }
            return res;
        }

        public int changeManagerStatus(int id)
        {
            int res = 0;
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("Usp_Change_ManagerStatus", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ManagerId", id);
                conn.Open();
                res = cmd.ExecuteNonQuery();
                conn.Close();
            }
            return res;
        }
    }
}