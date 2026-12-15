using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CAMS.Models
{
    public class AttendanceReport
    {
        public string Date { get; set; }
        public string Day { get; set; }
        public string Name { get; set; }
        public string LeaveCode { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
    }
}