using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Configuration;

namespace CAMS.DAL
{
    public class ContractorDAL
    {
        string strConnectionString = string.Empty;
        public ContractorDAL()
        {
            strConnectionString = WebConfigurationManager.ConnectionStrings["ConnectionString"].ToString();
        }

        public DataTable GetAllContractorList(int id)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("USP_GET_CONTRACTORS", conn);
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

        public DataSet GetAllManagerList()
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("USP_GET_MANAGERLIST_FORDDL", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(ds);
            }
            return ds;
        }

        public int AddOREditContractor(Models.Contractor cont)
        {
            int res = 0;
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("USP_ADDORUPDATE_VENDORSDEATILS", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                if (cont.Id == null)
                    cmd.Parameters.AddWithValue("@iId", DBNull.Value);
                else
                    cmd.Parameters.AddWithValue("@iId", cont.Id);
                cmd.Parameters.AddWithValue("@iDomain", cont.DomainId.Trim());
                cmd.Parameters.AddWithValue("@iName", cont.Name);
                cmd.Parameters.AddWithValue("@iEmail", cont.Email.Trim());
                cmd.Parameters.AddWithValue("@iTeam", cont.Team.Trim());
                cmd.Parameters.AddWithValue("@iComp", Convert.ToInt32(cont.Company));
                cmd.Parameters.AddWithValue("@iFManager", cont.FManager.Trim());
                cmd.Parameters.AddWithValue("@iSManager", cont.SManager.Trim());
                cmd.Parameters.AddWithValue("@iTManager", cont.TManager.Trim());
                if(cont.JoiningDate==null)
                    cmd.Parameters.AddWithValue("@iJoiningDate", DBNull.Value);
                else
                    cmd.Parameters.AddWithValue("@iJoiningDate", cont.JoiningDate);
                if (cont.BirthDate == null || cont.BirthDate==DateTime.Now)
                    cmd.Parameters.AddWithValue("@iBirthDate", DBNull.Value);
                else
                    cmd.Parameters.AddWithValue("@iBirthDate", cont.BirthDate);
                if (cont.RelieveDate == null)
                    cmd.Parameters.AddWithValue("@iReliveDate", DBNull.Value);
                else
                    cmd.Parameters.AddWithValue("@iReliveDate", cont.RelieveDate);
                conn.Open();
                res = cmd.ExecuteNonQuery();
                conn.Close();
            }
            return res;
        }

        public int changeContractorStatus(int id)
        {
            int res = 0;
            using (SqlConnection conn = new SqlConnection(strConnectionString))
            {
                SqlCommand cmd = new SqlCommand("USP_CHANGE_CONTRACTORSTATUS", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@pId", id);
                conn.Open();
                res = cmd.ExecuteNonQuery();
                conn.Close();
            }
            return res;
        }
    }
}