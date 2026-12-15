using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace CAMS.Models
{
    public class Manager
    {
        public int? id { get; set; }
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Domain is required")]
        public string Domain { get; set; }
        [EmailAddress]
        [Display(Name = "Email Address")]
        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Roles is required")]
        public string Roles { get; set; }
        public Boolean DeletedStatus { get; set; }

    }
}