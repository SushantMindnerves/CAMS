using CAMS.DAL;
using CAMS.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CAMS.BAL
{
    public class ManagerBAL
    {
        ManagerDAL managerObj = new ManagerDAL();
        public List<Manager> getAllManager()
        {
            List<Manager> managerlist = new List<Manager>();
            DataTable dt = managerObj.getAllManager(0);
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    Manager mgr = new Manager();
                    mgr.id = Convert.ToInt32(dr["Id"]);
                    mgr.Name = dr["Name"].ToString();
                    mgr.Domain = dr["DomainId"].ToString();
                    mgr.Email = dr["Email"].ToString();
                    mgr.Roles = dr["Roles"].ToString();
                    mgr.DeletedStatus = Convert.ToBoolean(dr["DeleteStatus"]);
                    managerlist.Add(mgr);
                }
            }
            return managerlist; 
        }

        public Manager getManager(int id)
        {
            Manager mgr = new Manager();
            DataTable dt = managerObj.getAllManager(id);
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                mgr.id = Convert.ToInt32(dr["Id"]);
                mgr.Name = dr["Name"].ToString();
                mgr.Domain = dr["DomainId"].ToString();
                mgr.Email = dr["Email"].ToString();
                mgr.Roles = dr["Roles"].ToString();
                mgr.DeletedStatus = Convert.ToBoolean(dr["DeleteStatus"]);
            }
            return mgr;
        }

        public List<Role> getRoles()
        {
            List<Role> rolelist = new List<Role>();
            DataTable dt = managerObj.getRoles();
            if (dt.Rows.Count>0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    Role r = new Role();
                    r.id = Convert.ToInt32(dr["RoleId"]);
                    r.Name = dr["RoleName"].ToString();
                    rolelist.Add(r);
                }
            }
            return rolelist;
        }

        public int AddEditManagerDetails(Manager mgr) {
            return managerObj.AddEditManagerDetails(mgr);
        }

        public int changeManagerStatus(int id)
        {
            return managerObj.changeManagerStatus(id);
        }
    }
}