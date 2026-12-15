using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CAMS.Models
{
    public class PunchModel
    {
        public int PunchId { get; set; }
        public string DomainId { get; set; }
        public DateTime PunchDate { get; set; }
        public string PunchTime { get; set; }
        public string SystemTime { get; set; }
        public int DiffInMinute { get; set; }
        public string Type { get; set; }
        public string Reason { get; set; }
        public string status { get; set; }
        public string DomainName { get; set; }
        public string ApprovedBy { get; set; }
    }
}