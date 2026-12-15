using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace CAMS.Models
{
    public class Company
    {
        public int? Id { get; set; }
        [Display(Name = "Company name")]
        [Required(ErrorMessage = "Company name is required")]
        public string CompName { get; set; }
        public string Location { get; set; }
    }
}