using System;
using System.ComponentModel.DataAnnotations;

namespace HRMApp.Models
{
    public class tblEmp
    {
        [Display(Name = "ID")]
        public string EmpID { get; set; }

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

        [Display(Name = "Line")]
        public string Line { get; set; }

        [Display(Name = "Salary Section")]
        public string SalSect { get; set; }

        [Display(Name = "Shift")]
        public string SftName { get; set; }

        [Display(Name = "Gender")]
        public string Sex { get; set; }

        [Display(Name = "Date of birth")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime DOB { get; set; }

        [Display(Name = "Religion")]
        public string Rlg { get; set; }

        [Display(Name = "Blood Group")]
        public string Blood { get; set; }

        [Display(Name = "Mobile No")]
        public string MobNo { get; set; }

        [Display(Name = "Emg. Contact")]
        public string EmgCont { get; set; }

        [Display(Name = "Email")]
        public string Mail { get; set; }

        [Display(Name = "নাম")]
        public string BNa { get; set; }

        [Display(Name = "Father")]
        public string FNa { get; set; }

        [Display(Name = "Mother")]
        public string MNa { get; set; }

        [Display(Name = "Spouse")]
        public string SNa { get; set; }

        [Display(Name = "পিতা")]
        public string FNaB { get; set; }

        [Display(Name = "মাতা")]
        public string MNaB { get; set; }

        [Display(Name = "স্বামী/স্ত্রী")]
        public string SNaB { get; set; }

        [Display(Name = "Par. Add")]
        public string ParAdd { get; set; }

        [Display(Name = "Pre. Add")]
        public string PreAdd { get; set; }

        [Display(Name = "স্থায়ী ঠিকানা")]
        public string ParAddB { get; set; }

        [Display(Name = "বর্তমান ঠিকানা")]
        public string PreAddB { get; set; }

        [Display(Name = "Maritial Status")]
        public string MSts { get; set; }

        [Display(Name = "NID No")]
        public string NID { get; set; }

        [Display(Name = "Birth Cert.")]
        public string BCNo { get; set; }

        [Display(Name = "Passport No.")]
        public string PPNo { get; set; }

        [Display(Name = "Driving License")]
        public string DLNo { get; set; }

        [Display(Name = "Body Sign")]
        public string BodySign { get; set; }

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

        [Display(Name = "Salary")]
        public decimal Salary { get; set; }

        [Display(Name = "Basic")]
        public decimal Basic { get; set; }

        [Display(Name = "OT Y/N")]
        public string OTYN { get; set; }

        [Display(Name = "Lun Y/N")]
        public string LunYN { get; set; }

        [Display(Name = "Conf Y/N")]
        public string ConfYN { get; set; }

        [Display(Name = "Conf. Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime ConfDt { get; set; }

        [Display(Name = "Transport Y/N")]
        public string TransYN { get; set; }

        [Display(Name = "Pay Source")]
        public string PaySrc { get; set; }

        [Display(Name = "Active")]
        public string Act { get; set; }

        [Display(Name = "Finger ID")]
        public string CardID { get; set; }

        [Display(Name = "Grade")]
        public string Grade { get; set; }

        [Display(Name = "SN")]
        public decimal SN { get; set; }

        [Display(Name = "Emp. Type")]
        public string EmpType { get; set; }

        [Display(Name = "App. Type")]
        public string AppType { get; set; }

        [Display(Name = "Highest Edu.")]
        public string HEdu { get; set; }

        [Display(Name = "PF Y/N")]
        public string PFYN { get; set; }

        [Display(Name = "Tax Y/N")]
        public string TaxYN { get; set; }

        [Display(Name = "Salary Buyer")]
        public decimal SalB { get; set; }

        [Display(Name = "Join Date (Buyer)")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime JDB { get; set; }

        [Display(Name = "Desig (Buyer)")]
        public string DesigB { get; set; }

        [Display(Name = "B Show")]
        public string BShow { get; set; }

        [Display(Name = "Bank")]
        public string BankNa { get; set; }

        [Display(Name = "Bank Acc. No")]
        public string BAccNo { get; set; }

        [Display(Name = "BGMEA ID")]
        public string BGMEAID { get; set; }

    }
}