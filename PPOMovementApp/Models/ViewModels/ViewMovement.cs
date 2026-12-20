using System;
using System.ComponentModel.DataAnnotations;

namespace HRMApp.Models.ViewModels
{
    public class ViewMovement
    {
        [Display(Name = "ID")]
        public int MoveId { get; set; }

        [Display(Name = "Enroll No.")]
        public string EnrollNo { get; set; }

        [Display(Name = "From")]
        public int RcvFrom { get; set; }

        [Display(Name = "Rcv. Note")]
        public string RcvNote { get; set; }

        [Display(Name = "Rcv. Sts")]
        public string RcvSts { get; set; }

        [Display(Name = "Rcv. Reason")]
        public string RcvReason { get; set; }

        [Display(Name = "Rcv. Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime RcvDate { get; set; }

        [Display(Name = "To")]
        public int SentTo { get; set; }

        [Display(Name = "Sent Note")]
        public string SentNote { get; set; }

        [Display(Name = "Sent Sts")]
        public string SentSts { get; set; }

        [Display(Name = "Sent Reason")]
        public string SentReason { get; set; }

        [Display(Name = "Sent Date")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:dd-MMM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime SentDate { get; set; }

        [Display(Name = "Enroll Sts")]
        public string EnrollSts { get; set; }

        [Display(Name = "Sent By")]
        public int SentBy { get; set; }

        [Display(Name = "Sent By")]
        public string SentByName { get; set; }

        [Display(Name = "From")]
        public string RcvFromName { get; set; }

        [Display(Name = "To")]
        public string SentToName { get; set; }

        [Display(Name = "Rcv.Y/N")]
        public string RcvYN { get; set; }
    }
}