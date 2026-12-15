using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CAMS.Models
{
    public class MonthlyAttence
    {
        public float TotalPresentDay { get; set; }
        public float Flexi_Compof { get; set; }
        public float TotalLeave { get; set; }
        public float Round_Off_Day { get; set; }
        public float Total_Billing_Day { get; set; } 
    }
}