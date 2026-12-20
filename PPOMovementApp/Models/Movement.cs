using System;
using System.ComponentModel.DataAnnotations;

namespace HRMApp.Models
{
    public class Movement
    {
        public int MoveId { get; set; }

        [Required(ErrorMessage = "Provide Enrollment ID")]
        [StringLength(15,MinimumLength = 15,ErrorMessage = "Enrollment ID Should 15 Digit")]
        [Display(Name = "Enrollment ID")]
        public string EnrollNo { get; set; }

        [Required(ErrorMessage = "Select Received From")]
        [Display(Name = "Received From")]
        public int RcvFrom { get; set; }

        //[Required(ErrorMessage = "Provide Recieve Note")]
        [Display(Name = "Recieve Note")]
        public string RcvNote { get; set; }

        [Required(ErrorMessage = "Provide Recieve Status")]
        [Display(Name = "Recieve Status")]
        public string RcvSts { get; set; }

        [Required(ErrorMessage = "Provide Recieve Reason")]
        [Display(Name = "Recieve Reason")]
        public string RcvReason { get; set; }

        [Required(ErrorMessage = "Select Receive Date")]
        [Display(Name = "Receive Date")]
        public DateTime RcvDate { get; set; }

        [Required(ErrorMessage = "Select Send To")]
        [Display(Name = "Send To")]
        public int SentTo { get; set; }

        //[Required(ErrorMessage = "Provide Send Note")]
        [Display(Name = "Send Note")]
        public string SentNote { get; set; }

        [Required(ErrorMessage = "Provide Send Status")]
        [Display(Name = "Send Status")]
        public string SentSts { get; set; }

        [Required(ErrorMessage = "Provide Send Reason")]
        [Display(Name = "Send Reason")]
        public string SentReason { get; set; }

        [Required(ErrorMessage = "Select Send Date")]
        [Display(Name = "Send Date")]
        public DateTime SentDate { get; set; }

        [Required(ErrorMessage = "Provide Send By")]
        [Display(Name = "Send By")]
        public int SentBy { get; set; }

        [Required(ErrorMessage = "Enrollment Status?")]
        [Display(Name = "Enrollment Status")]
        public string EnrollSts { get; set; }
        public string RcvYN { get; set; }
        public string NewYN { get; set; }

    }
}