using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace HRMApp.Models.ViewModels
{
    public class VwLvApp
    {
        [Display(Name = "Id")]
        public decimal ID { get; set; }

        [Required(ErrorMessage = "Provide Emp Id")]
        [Display(Name = "Emp Id")]
        public string EmpID { get; set; }

        [Display(Name = "Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime LvDt { get; set; }

        [Display(Name = "App From")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime ApFrmDt { get; set; }

        [Display(Name = "App To")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime ApToDt { get; set; }

        [Display(Name = "Days")]
        public decimal ApDay { get; set; }

        [Display(Name = "Type")]
        public string LType { get; set; }

        [Display(Name = "Reason")]
        public string LRes { get; set; }

        [Display(Name = "Issue By")]
        public string IssBy { get; set; }

        [Display(Name = "Issuer Name")]
        public string IssuerName { get; set; }

        [Display(Name = "Issue From")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime IssFrmDt { get; set; }

        [Display(Name = "Issue To")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime IssToDt { get; set; }

        [Display(Name = "Days")]
        public decimal Issday { get; set; }

        [Required(ErrorMessage = "Provide Issue Remarks")]
        [Display(Name = "Issue Remarks")]
        public string IssRem { get; set; }

        [Display(Name = "In Dt")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime InDt { get; set; }

        [Display(Name = "Issue Y/N")]
        public string IssYN { get; set; }

        [Display(Name = "Issue Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime IssDate { get; set; }

        [Display(Name = "Approve Y/N")]
        public string AppYN { get; set; }

        [Display(Name = "Approve By")]
        public string AppBy { get; set; }

        [Display(Name = "Approve Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime AppDate { get; set; }

        [Required(ErrorMessage = "Provide Approve Remarks")]
        [Display(Name = "App Remarks")]
        public string AppRem { get; set; }

        [Display(Name = "Input Y/N")]
        public string InputYN { get; set; }

        [Display(Name = "Input Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime InputDate { get; set; }

        [Display(Name = "Input By")]
        public string InputBy { get; set; }

        [Display(Name = "Status")]
        public string Status { get; set; }

        [Required(ErrorMessage = "Provide Name")]
        [Display(Name = "Name")]
        public string EmpName { get; set; }

        [Display(Name = "Designation")]
        public string Desig { get; set; }

        [Display(Name = "Unit")]
        public string CompName { get; set; }

        [Display(Name = "Department")]
        public string Dept { get; set; }

        [Display(Name = "Section")]
        public string Sect { get; set; }

        [Display(Name = "Floor")]
        public string Flr { get; set; }

        [Display(Name = "Salary Section")]
        public string SalSect { get; set; }

        [Display(Name = "Line")]
        public string Line { get; set; }

        [Display(Name = "Shift")]
        public string SftName { get; set; }

        [Display(Name = "Join Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime JoinDt { get; set; }

        [Display(Name = "Rls Y/N")]
        public string RlsYN { get; set; }

        [Display(Name = "Rls Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime RlsDt { get; set; }

        [Display(Name = "OT Y/N")]
        public string OTYN { get; set; }

        [Display(Name = "Act")]
        public string Act { get; set; }

        [Display(Name = "Card Id")]
        public string CardID { get; set; }

        [Display(Name = "Grade")]
        public string Grade { get; set; }

        [Display(Name = "SN")]
        public decimal SN { get; set; }

        [Display(Name = "Emp Type")]
        public string EmpType { get; set; }

        [Display(Name = "Mobile")]
        public string MobNo { get; set; }

        [Display(Name = "Mail")]
        public string Mail { get; set; }

        [Display(Name = "Balance")]
        public decimal Balance { get; set; }       // balance of the leave type applied for
    }
}