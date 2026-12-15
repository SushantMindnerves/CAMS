using CAMS.DAL;
using CAMS.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace CAMS.BAL
{
    public class ContractorBAL
    {
        ContractorDAL ConDAL = new ContractorDAL();
        public List<Contractor> GetAllContractorList()
        {
            List<Contractor> conlist = new List<Contractor>();
            DataTable dt = ConDAL.GetAllContractorList(0);
            if (dt.Rows.Count > 0) {
                foreach (DataRow dr in dt.Rows)
                {
                    Contractor con = new Contractor();
                    con.Id = Convert.ToInt32(dr["Id"]);
                    con.DomainId = dr["DomainId"].ToString();
                    con.Name = dr["Name"].ToString();
                    con.Email = dr["Email"].ToString();
                    con.Company = dr["CompName"].ToString();
                    con.Team = dr["Team"].ToString();
                    con.isActive = Convert.ToBoolean(dr["status"]);
                    conlist.Add(con);
                }
            }
            return conlist;
        }

        public Contractor GetContractor(int id)
        {
            Contractor con = new Contractor();
            DataTable dt = ConDAL.GetAllContractorList(id);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                con.Id = Convert.ToInt32(dr["Id"]);
                con.DomainId = dr["DomainId"].ToString();
                con.Name = dr["Name"].ToString();
                con.Email = dr["Email"].ToString();
                con.Company = dr["CompId"].ToString();
                con.Team = dr["Team"].ToString();
                con.FManager = dr["FManagerId"].ToString();
                con.SManager = dr["SManagerId"].ToString();
                con.TManager = dr["TmanagerId"].ToString();
                con.isActive = Convert.ToBoolean(dr["status"]);
                if (dr["JoiningDate"].ToString() == null || dr["JoiningDate"].ToString() == "")
                    con.JoiningDate = DateTime.Now;
                else
                    con.JoiningDate = Convert.ToDateTime(dr["JoiningDate"]);
                if (dr["BirthDate"].ToString() == null || dr["BirthDate"].ToString() == "")
                    con.BirthDate = DateTime.Now;
                else
                    con.BirthDate = Convert.ToDateTime(dr["BirthDate"]);
                if (dr["RelieveDate"].ToString() == null || dr["RelieveDate"].ToString() == "")
                    con.RelieveDate = DateTime.Now;
                else
                    con.RelieveDate = Convert.ToDateTime(dr["RelieveDate"]);
            }
            return con;
        }
        public DataSet GetAllManagerList()
        {
            return ConDAL.GetAllManagerList();
        }
        public int AddOREditContractor(Contractor cont)
        {
            return ConDAL.AddOREditContractor(cont);
        }

        public int changeContractorStatus(int id)
        {
            return ConDAL.changeContractorStatus(id);
        }
    }
}