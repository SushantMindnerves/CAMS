using CAMS.DAL;
using CAMS.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace CAMS.BAL
{
    public class CompanyBAL
    {
        CompanyDAL CompObj = new CompanyDAL();
        public List<Company> GetAllVendorCompany()
        {
            List<Company> companylist = new List<Company>();
            DataTable dt = CompObj.GetAllVendorCompany(0,null);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    Company comp = new Company();
                    comp.Id = Convert.ToInt32(dr["CompId"]);
                    comp.CompName = dr["CompName"].ToString();
                    comp.Location = dr["Location"].ToString();
                    companylist.Add(comp);
                }
            }
            return companylist;
        }

        public Company GetVendorCompany(int id)
        {
            Company comp = new Company();
            DataTable dt = CompObj.GetAllVendorCompany(id, null);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                comp.Id = Convert.ToInt32(dr["CompId"]);
                comp.CompName = dr["CompName"].ToString();
                comp.Location = dr["Location"].ToString();
            }
            return comp;
        }

        public int AddEditVendorCompany(Company comp)
        {
            return CompObj.AddEditVendorCompany(comp);
        }
    }
}