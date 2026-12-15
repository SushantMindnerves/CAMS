using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CAMS.Models
{
    public class AttendanceReportPDF
    {
      public  List<AttendanceReport> attenceReportList { get; set; }
      public  MonthlyAttence MonthlyAttence { get; set; }

        public AttendanceReportPDF(List<AttendanceReport> attenceReportList)
        {
            this.attenceReportList = attenceReportList;           
        }
    }
}