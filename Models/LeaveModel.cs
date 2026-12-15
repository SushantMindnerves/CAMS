using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace CAMS.Models
{
    public class LeaveModel 
    {
        public DateTime LeaveDate { get; set; }
        [Required(ErrorMessage = "Please select a Leave Type")]
        public string LeaveType { get; set; }
        [Required(ErrorMessage = "Remark is required")]
        public string Remark { get; set; }
        public string status { get; set; }
        public int? Id { get; set; }
        [Required(ErrorMessage = "Please select a Leave Sub Type")]
        public string LeaveSubType { get; set; }
        public string domain { get; set; }
        public string ApprovedBy { get; set; }
    }

    public class LeaveDate : IValidatableObject
    {
        [Display(Name ="Leave Start Date")]
        [DataType(DataType.Date), DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        [Required(ErrorMessage = "Please select a Leave start Date")]
        public DateTime LeaveFrom { get; set; }

        [Display(Name = "Leave End Date")]
        [DataType(DataType.Date), DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        [Required(ErrorMessage = "Please select a Leave end date")]
        
        public DateTime LeaveTo { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            List<ValidationResult> results = new List<ValidationResult>();

            //if (LeaveFrom < DateTime.Today)
            //{
            //    results.Add(new ValidationResult("Start date must be greater than current Date", new[] { "LeaveFrom" }));
            //}

            if (LeaveTo < LeaveFrom)
            {
                results.Add(new ValidationResult("End Date must be greater that Start Date", new[] { "LeaveTo" }));
            }

            return results;
        }
    }
}