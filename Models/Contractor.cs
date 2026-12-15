using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace CAMS.Models
{
    public class Contractor
    {
        public int? Id { get; set; }
        [Display(Name = "Domain")]
        [Required(ErrorMessage = "Domain is required")]
        public string DomainId { get; set; }
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
        [EmailAddress]
        [Display(Name = "Email Address")]
        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Please Select the Company")]
        public string Company { get; set; }
        [Required(ErrorMessage = "Please Select the Team")]
        public string Team { get; set; }
        [Display(Name="Reporting Manager")]
        [Required(ErrorMessage = "Please select the Reporting Manager")]
        public string FManager { get; set; }
        [Display(Name = "Verify Manager")]
        [Required(ErrorMessage = "Please select the Verify Manager")]
        public string SManager { get; set; }
        [Display(Name = "Review Manager")]
        [Required(ErrorMessage = "Please select the Review Manager")]
        public string TManager { get; set; }
        public bool isActive { get; set; }
        [Display(Name="Date Of Birth")]
        public Nullable<DateTime> BirthDate { get; set; }
        [Display(Name = "Joining Date")]
        public DateTime JoiningDate { get; set; }
        public Nullable<DateTime> RelieveDate { get; set; }
    }
}