using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace CAMS.Models
{
    public class LoginModel
    {
        [Required(ErrorMessage = "Please enter password ")]
        public string Password { get; set; }

        public string EMailId { get; set; }

        public string Name { get; set; }

        public bool IsValid { get; set; }

        public int RoleId { get; set; }

        public string Role { get; set; }

        [Display(Name = "User Name")]
        [Required(ErrorMessage = "Please enter user name ")]
        public string DomainID { get; set; }

        public string Designation { get; set; }
        public string startTime { get; set; }
    }
}