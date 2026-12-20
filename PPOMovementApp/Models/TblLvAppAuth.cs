using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace HRMApp.Models
{
    public class TblLvAppAuth
    {
        [Required(ErrorMessage = "Provide Id")]
        [Display(Name = "Id")]
        public decimal Id { get; set; }

        [Required(ErrorMessage = "Provide Department")]
        [Display(Name = "Department")]
        public string Dept { get; set; }

        [Required(ErrorMessage = "Provide Issue By")]
        [Display(Name = "Issue By")]
        public string IssBy { get; set; }

        [Required(ErrorMessage = "Provide Approve By")]
        [Display(Name = "Approve By")]
        public string AppBy { get; set; }

        [Required(ErrorMessage = "Provide Remarks")]
        [Display(Name = "Remarks")]
        public string Rem { get; set; }
    }
}