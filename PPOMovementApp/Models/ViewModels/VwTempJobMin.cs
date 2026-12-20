using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace HRMApp.Models.ViewModels
{
    public class VwTempJobMin
    {
        [Display(Name = "EmpID")]
        public string EmpID { get; set; }

        [Display(Name = "Dept")]
        public string Dept { get; set; }

        [Display(Name = "Sect")]
        public string Sect { get; set; }

        [Display(Name = "Desig")]
        public string Desig { get; set; }

        [Display(Name = "AttDt")]
        public DateTime AttDt { get; set; }

        [Display(Name = "TimeIn")]
        public DateTime TimeIn { get; set; }

        [Display(Name = "TimeOut")]
        public DateTime TimeOut { get; set; }

        [Display(Name = "Late")]
        public DateTime Late { get; set; }

        [Display(Name = "SftName")]
        public string SftName { get; set; }

        [Display(Name = "SftType")]
        public string SftType { get; set; }

        [Display(Name = "DutyHr")]
        public DateTime DutyHr { get; set; }

        [Display(Name = "WHr")]
        public decimal WHr { get; set; }

        [Display(Name = "LHr")]
        public decimal LHr { get; set; }

        [Display(Name = "OT")]
        public DateTime OT { get; set; }

        [Display(Name = "OTHr")]
        public decimal OTHr { get; set; }

        [Display(Name = "STS")]
        public string STS { get; set; }

        [Display(Name = "Remark")]
        public string Remark { get; set; }

        [Display(Name = "CompName")]
        public string CompName { get; set; }

        [Display(Name = "Line")]
        public string Line { get; set; }

        [Display(Name = "SalSect")]
        public string SalSect { get; set; }

        [Display(Name = "GS")]
        public decimal GS { get; set; }

        [Display(Name = "Grade")]
        public string Grade { get; set; }

        [Display(Name = "EmpName")]
        public string EmpName { get; set; }

        [Display(Name = "DesigEmp")]
        public string DesigEmp { get; set; }

        [Display(Name = "CompNameEmp")]
        public string CompNameEmp { get; set; }

        [Display(Name = "DeptEmp")]
        public string DeptEmp { get; set; }

        [Display(Name = "SectEmp")]
        public string SectEmp { get; set; }

        [Display(Name = "LineEmp")]
        public string LineEmp { get; set; }

        [Display(Name = "SalSectEmp")]
        public string SalSectEmp { get; set; }

        [Display(Name = "SftNameEmp")]
        public string SftNameEmp { get; set; }

        [Display(Name = "JoinDt")]
        public DateTime JoinDt { get; set; }

        [Display(Name = "RlsYN")]
        public string RlsYN { get; set; }

        [Display(Name = "RlsDt")]
        public DateTime RlsDt { get; set; }

        [Display(Name = "Salary")]
        public decimal Salary { get; set; }

        [Display(Name = "OTYN")]
        public string OTYN { get; set; }

        [Display(Name = "PaySrc")]
        public string PaySrc { get; set; }

        [Display(Name = "Act")]
        public string Act { get; set; }

        [Display(Name = "CardIDEmp")]
        public string CardIDEmp { get; set; }

        [Display(Name = "GradeEmp")]
        public string GradeEmp { get; set; }

        [Display(Name = "SNEmp")]
        public decimal SNEmp { get; set; }

        [Display(Name = "EmpType")]
        public string EmpType { get; set; }

        [Display(Name = "FrmDt")]
        public DateTime FrmDt { get; set; }

        [Display(Name = "ToDt")]
        public DateTime ToDt { get; set; }

        [Display(Name = "SN")]
        public decimal SN { get; set; }

        [Display(Name = "JobStr")]
        public string JobStr { get; set; }

        [Display(Name = "TempComp")]
        public string TempComp { get; set; }

        [Display(Name = "TempCompAdd")]
        public string TempCompAdd { get; set; }

        [Display(Name = "TempDept")]
        public string TempDept { get; set; }

        [Display(Name = "TempSect")]
        public string TempSect { get; set; }

        [Display(Name = "TempSalSect")]
        public string TempSalSect { get; set; }

        [Display(Name = "TempDesig")]
        public string TempDesig { get; set; }

        [Display(Name = "TempGrade")]
        public string TempGrade { get; set; }

        [Display(Name = "TempLine")]
        public string TempLine { get; set; }

        [Display(Name = "TempSftName")]
        public string TempSftName { get; set; }

        [Display(Name = "ActYN")]
        public string ActYN { get; set; }

        [Display(Name = "TempGS")]
        public decimal TempGS { get; set; }

        [Display(Name = "MD")]
        public decimal MD { get; set; }

        [Display(Name = "WHD")]
        public decimal WHD { get; set; }

        [Display(Name = "HD")]
        public decimal HD { get; set; }

        [Display(Name = "WD")]
        public decimal WD { get; set; }

        [Display(Name = "P")]
        public decimal P { get; set; }

        [Display(Name = "A")]
        public decimal A { get; set; }

        [Display(Name = "ANJ")]
        public decimal ANJ { get; set; }

        [Display(Name = "ARls")]
        public decimal ARls { get; set; }

        [Display(Name = "ATtl")]
        public decimal ATtl { get; set; }

        [Display(Name = "L")]
        public decimal L { get; set; }

        [Display(Name = "WHDPL")]
        public decimal WHDPL { get; set; }

        [Display(Name = "HDPL")]
        public decimal HDPL { get; set; }

        [Display(Name = "TtlP")]
        public decimal TtlP { get; set; }

        [Display(Name = "GTtlP")]
        public decimal GTtlP { get; set; }

        [Display(Name = "TtlLHr")]
        public decimal TtlLHr { get; set; }

        [Display(Name = "TtlLHrStr")]
        public string TtlLHrStr { get; set; }

        [Display(Name = "TtlWHr")]
        public decimal TtlWHr { get; set; }

        [Display(Name = "TtlWHrStr")]
        public string TtlWHrStr { get; set; }

        [Display(Name = "CL")]
        public decimal CL { get; set; }

        [Display(Name = "SL")]
        public decimal SL { get; set; }

        [Display(Name = "EL")]
        public decimal EL { get; set; }

        [Display(Name = "ML")]
        public decimal ML { get; set; }

        [Display(Name = "LWP")]
        public decimal LWP { get; set; }

        [Display(Name = "OL")]
        public decimal OL { get; set; }

        [Display(Name = "TtlLv")]
        public decimal TtlLv { get; set; }

        [Display(Name = "TempOT")]
        public decimal TempOT { get; set; }

        [Display(Name = "TempOTStr")]
        public string TempOTStr { get; set; }

        [Display(Name = "TempTtlOTStr")]
        public string TempTtlOTStr { get; set; }

        [Display(Name = "Rem")]
        public string Rem { get; set; }

        [Display(Name = "TempTtlOT")]
        public decimal TempTtlOT { get; set; }

        [Display(Name = "LunHr")]
        public DateTime LunHr { get; set; }
    }
}