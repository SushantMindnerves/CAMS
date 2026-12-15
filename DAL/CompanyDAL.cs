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
    public class CompanyDAL
    {
        string strConnectionString = string.Empty;
        public CompanyDAL()
        {
            strConnectionString = WebConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
        }

        public DataTable GetAllVendorCompany(int CompId,string Domain)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_GET_VENDORSCOMPANYLIST", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                if (CompId > 0)
                    cmd.Parameters.AddWithValue("@CompId", CompId);
                else
                    cmd.Parameters.AddWithValue("@CompId", DBNull.Value);
                if (Domain != null)
                    cmd.Parameters.AddWithValue("@DomainId", Domain);
                else
                    cmd.Parameters.AddWithValue("@DomainId", DBNull.Value);
                conn.Open();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
            }
            return dt;
        }

        public int AddEditVendorCompany(Company comp)
        {
            int res = 0;
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("USP_ADD_EDITVENDORCOMPANY", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                if (comp.Id > 0)
                    cmd.Parameters.AddWithValue("@iId", comp.Id);
                else
                    cmd.Parameters.AddWithValue("@iId", DBNull.Value);
                cmd.Parameters.AddWithValue("@iCompanyName", comp.CompName);
                if(comp.Location != null)
                    cmd.Parameters.AddWithValue("@iLocation", comp.Location);
                else
                    cmd.Parameters.AddWithValue("@iLocation", comp.Location);
                conn.Open();
                res = cmd.ExecuteNonQuery();
                conn.Close();
            }
            return res;
        }
    }
}