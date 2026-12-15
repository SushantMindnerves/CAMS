using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CAMS.Models
{
    public class Leave
    {
        public List<LeaveModel> LeaveDetails { get; set; }
        public LeaveDate Dates { get; set; }
    }
}