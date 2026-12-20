using System;
using System.ComponentModel.DataAnnotations;

namespace HRMApp.Models
{
    public class tblLv
    {
        [Required(ErrorMessage = "Provide ID")]
        [Display(Name = "ID")]
        public decimal ID { get; set; }

        [Required(ErrorMessage = "Select ID")]
        [Display(Name = "ID")]
        public string EmpID { get; set; }

        [Required(ErrorMessage = "Provide Leave Date")]
        [Display(Name = "Leave Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime LvDt { get; set; }

        [Required(ErrorMessage = "Select From Date")]
        [Display(Name = "From")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime ApFrmDt { get; set; }

        [Required(ErrorMessage = "Select To Date")]
        [Display(Name = "To")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime ApToDt { get; set; }

        [Required(ErrorMessage = "Days")]
        [Range(1, 112,ErrorMessage = "Leave Days should Minimum 1")]
        [Display(Name = "Days")]
        public decimal ApDay { get; set; }

        [Required(ErrorMessage = "Select Type")]
        [Display(Name = "Type")]
        public string LType { get; set; }

        [Required(ErrorMessage = "Provide Reason")]
        [Display(Name = "Reason")]
        public string LRes { get; set; }

        [Required(ErrorMessage = "Provide Issue By")]
        [Display(Name = "Issue By")]
        public string IssBy { get; set; }

        [Required(ErrorMessage = "Select Issue From Date")]
        [Display(Name = "From")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime IssFrmDt { get; set; }

        [Required(ErrorMessage = "Select Issue To Date")]
        [Display(Name = "To")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime IssToDt { get; set; }

        [Required(ErrorMessage = "Provide Issued days")]
        [Display(Name = "Days")]
        public decimal Issday { get; set; }

        [Required(ErrorMessage = "Provide Remarks")]
        [Display(Name = "Remarks")]
        public string IssRem { get; set; }

        [Required(ErrorMessage = "Provide Input Date")]
        [Display(Name = "Input Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime InDt { get; set; }

    }
}