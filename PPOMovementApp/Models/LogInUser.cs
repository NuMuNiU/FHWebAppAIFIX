using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRMApp.Models
{
    public class LogInUser
    {
        public int UserId { get; set; }

        [Required(ErrorMessage = "Provide User ID")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Minimum 2 Character")]
        [Display(Name = "User Id")]
        public string LogInId { get; set; }

        [Required(ErrorMessage = "Provide Password")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Minimum 3 Character")]
        [Display(Name = "Password")]
        public string LogInPassword { get; set; }

        [Compare("LogInPassword", ErrorMessage = "Password Not Match")]
        [NotMapped]
        [Display(Name = "Confiorm Password")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "Provide User Name")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Minimum 2 Character")]
        [Display(Name = "User Name")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Provide User Type")]
        [Display(Name = "User Type")]
        public string UserType { get; set; }

        [Required(ErrorMessage = "Provide Email")]
        [EmailAddress(ErrorMessage = "Invalid Email")]
        [RegularExpression(@"[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?", ErrorMessage = "Invalid Email")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Provide Old Password")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Minimum 3 Character")]
        [Display(Name = "Old Password")]
        [NotMapped]
        public string OldPassword { get; set; }

    }
}