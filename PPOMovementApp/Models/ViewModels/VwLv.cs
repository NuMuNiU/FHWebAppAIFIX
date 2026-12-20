using System;
using System.ComponentModel.DataAnnotations;

namespace HRMApp.Models.ViewModels
{
    public class VwLv
    {
        [Display(Name = "ID")]
        public decimal ID { get; set; }

        [Display(Name = "ID")]
        public string EmpID { get; set; }

        [Display(Name = "Leave Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime LvDt { get; set; }

        [Display(Name = "From")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime ApFrmDt { get; set; }

        [Display(Name = "To")]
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

        [Display(Name = "Issue days")]
        public decimal Issday { get; set; }

        [Display(Name = "Remarks")]
        public string IssRem { get; set; }

        [Display(Name = "Input Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime InDt { get; set; }

        [Display(Name = "Name")]
        public string EmpName { get; set; }

        [Display(Name = "Designation")]
        public string Desig { get; set; }

        [Display(Name = "Company")]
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

        [Display(Name = "Gender")]
        public string Sex { get; set; }

        [Display(Name = "Religion")]
        public string Rlg { get; set; }

        [Display(Name = "Mobile No")]
        public string MobNo { get; set; }

        [Display(Name = "Emg. Contact")]
        public string EmgCont { get; set; }

        [Display(Name = "Email")]
        public string Mail { get; set; }

        [Display(Name = "নাম")]
        public string BNa { get; set; }

        [Display(Name = "Pre. Add")]
        public string PreAdd { get; set; }

        [Display(Name = "Par. Add")]
        public string ParAdd { get; set; }

        [Display(Name = "স্থায়ী ঠিকানা")]
        public string ParAddB { get; set; }

        [Display(Name = "বর্তমান র্ঠিকানা")]
        public string PreAddB { get; set; }

        [Display(Name = "Maritial Status")]
        public string MSts { get; set; }

        [Display(Name = "Join Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime JoinDt { get; set; }

        [Display(Name = "Rls. Y/N")]
        public string RlsYN { get; set; }

        [Display(Name = "Rls. Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime RlsDt { get; set; }

        [Display(Name = "Salary")]
        public decimal Salary { get; set; }

        [Display(Name = "Basic")]
        public decimal Basic { get; set; }

        [Display(Name = "OT Y/N")]
        public string OTYN { get; set; }

        [Display(Name = "Conf. Y/N")]
        public string ConfYN { get; set; }

        [Display(Name = "Conf. Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime ConfDt { get; set; }

        [Display(Name = "Trans. Y/N")]
        public string TransYN { get; set; }

        [Display(Name = "Pay Source")]
        public string PaySrc { get; set; }

        [Display(Name = "Act. Y/N")]
        public string Act { get; set; }

        [Display(Name = "Finger ID")]
        public string CardID { get; set; }

        [Display(Name = "Grade")]
        public string Grade { get; set; }

        [Display(Name = "SN")]
        public decimal SN { get; set; }

        [Display(Name = "Type")]
        public string EmpType { get; set; }

        [Display(Name = "App. Type")]
        public string AppType { get; set; }

        [Display(Name = "Salary 2")]
        public decimal SalB { get; set; }

        [Display(Name = "Join Date 2")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime JDB { get; set; }

        [Display(Name = "Desig 2")]
        public string DesigB { get; set; }

        [Display(Name = "BShow")]
        public string BShow { get; set; }

        [Display(Name = "BGMEA ID")]
        public string BGMEAID { get; set; }

        [Display(Name = "Birth Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime DOB { get; set; }

        [Display(Name = "Blood Group")]
        public string Blood { get; set; }

        [Display(Name = "NID No")]
        public string NID { get; set; }

        [Display(Name = "LunYN")]
        public string LunYN { get; set; }

        [Display(Name = "PF")]
        public string PFYN { get; set; }

        [Display(Name = "Tax")]
        public string TaxYN { get; set; }

        [Display(Name = "Bank Acc. No")]
        public string BAccNo { get; set; }

        [Display(Name = "Bank")]
        public string BankNa { get; set; }
    }
}