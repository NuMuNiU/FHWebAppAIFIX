using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace HRMApp.Models
{
    public class TblLvApp
    {
        [Required(ErrorMessage = "Provide ID")]
        [Display(Name = "ID")]
        public decimal ID { get; set; }

        [Required(ErrorMessage = "Provide Emp Id")]
        [Display(Name = "Emp Id")]
        public string EmpID { get; set; }

        [Required(ErrorMessage = "Provide Leave Date")]
        [Display(Name = "Leave Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime LvDt { get; set; }

        [Required(ErrorMessage = "Provide Application from date")]
        [Display(Name = "From")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime ApFrmDt { get; set; }

        [Required(ErrorMessage = "Provide Application to date")]
        [Display(Name = "To")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime ApToDt { get; set; }

        [Required(ErrorMessage = "Provide Application Day")]
        [Display(Name = "Day")]
        public decimal ApDay { get; set; }

        [Required(ErrorMessage = "Provide Leave Type")]
        [Display(Name = "Leave Type")]
        public string LType { get; set; }

        [Required(ErrorMessage = "Provide Reason")]
        [Display(Name = "Reason")]
        public string LRes { get; set; }

        [Required(ErrorMessage = "Provide Iss By")]
        [Display(Name = "Iss By")]
        public string IssBy { get; set; }

        [Required(ErrorMessage = "Provide Issue from")]
        [Display(Name = "Issue From")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime IssFrmDt { get; set; }

        [Required(ErrorMessage = "Provide Issue To")]
        [Display(Name = "Issue To")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime IssToDt { get; set; }

        [Required(ErrorMessage = "Provide Issue day")]
        [Display(Name = "Issue day")]
        public decimal Issday { get; set; }

        [Required(ErrorMessage = "Remarks")]
        [Display(Name = "Remarks")]
        public string IssRem { get; set; }

        [Required(ErrorMessage = "Application Date")]
        [Display(Name = "Application Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime InDt { get; set; }

        [Required(ErrorMessage = "Provide Issue Y/N")]
        [Display(Name = "Issue")]
        public string IssYN { get; set; }

        [Required(ErrorMessage = "Provide Issue Date")]
        [Display(Name = "Issue Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime IssDate { get; set; }

        [Required(ErrorMessage = "Provide Approve Y/N")]
        [Display(Name = "Approve")]
        public string AppYN { get; set; }

        [Required(ErrorMessage = "Provide Approve By")]
        [Display(Name = "App. By")]
        public string AppBy { get; set; }

        [Required(ErrorMessage = "Provide Approve Date")]
        [Display(Name = "App. Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime AppDate { get; set; }

        [Required(ErrorMessage = "Provide Remarks")]
        [Display(Name = "App Rem")]
        public string AppRem { get; set; }

        [Required(ErrorMessage = "Provide Input Y/N")]
        [Display(Name = "Input")]
        public string InputYN { get; set; }

        [Required(ErrorMessage = "Provide Input By")]
        [Display(Name = "Input By")]
        public string InputBy { get; set; }

        [Required(ErrorMessage = "Provide Input Date")]
        [Display(Name = "Input Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime InputDate { get; set; }

        [Required(ErrorMessage = "Provide Status")]
        [Display(Name = "Status")]
        public string Status { get; set; }
    }
}