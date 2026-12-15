using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CAMS.Models
{
    public class Attendance
    {
        public string DomainName { get; set; }
        public DateTime ADate { get; set; }
        public string code { get; set; }
        public string EntryTime { get; set; }
        public string ExitTime { get; set; }
        public string Workinghour { get; set; }
        public string StdInTime { get; set; }
        public string StdOutTime { get; set; }
        public string FirstHalf { get; set; }
        public string SecondHalf { get; set; }
        public string Status { get; set; }
        public string LateBy { get; set; }
        public string EarlyBy { get; set; }
    }
}