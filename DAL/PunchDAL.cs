using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace CAMS.DAL
{
    public class PunchDAL
    {
        string strConnectionString;
        public PunchDAL()
        {
            strConnectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
        }

        public DataTable getPunchList(string Domain)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnectionString)) {
                SqlCommand cmd = new SqlCommand("SP_PUNCHLIST", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@DomainId", Domain);
                conn.Open();
                dt.Load(cmd.ExecuteReader());
                conn.Close();
            }
            return dt;
        }

        public int changePunchStatus(int Punchid, string action, string Domain)
        {
            int res = 0;
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_PUNCH_APRROVEORREJECT", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@punchId", Punchid);
                cmd.Parameters.AddWithValue("@punchAction", action);
                if (Domain != null)
                    cmd.Parameters.AddWithValue("@ApprovedBy", Domain);
                else
                    cmd.Parameters.AddWithValue("@ApprovedBy", DBNull.Value);
                conn.Open();
                res = cmd.ExecuteNonQuery();
                conn.Close();
            }
            return res;
        }
    }
}