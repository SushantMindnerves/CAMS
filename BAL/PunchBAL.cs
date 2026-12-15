using CAMS.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace CAMS.BAL
{
    public class PunchBAL
    {
        PunchDAL punchObj = new PunchDAL();

        public DataTable getPunchList(string Domain)
        {
            DataTable dt = new DataTable();
            dt = punchObj.getPunchList(Domain);
            return dt;
        }

        public int changePunchStatus(int Punchid, string action, string Domain)
        {
            return punchObj.changePunchStatus(Punchid, action, Domain);
        }
    }
}