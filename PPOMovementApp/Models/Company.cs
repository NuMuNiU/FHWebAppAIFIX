using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace HRMApp.Models
{
    public class Company
    {

        [Required(ErrorMessage = "Provide Company Id")]
        [Display(Name = "Concern")]
        public int CompId { get; set; }

        [Required(ErrorMessage = "Provide Group Id")]
        [Display(Name = "Group Id")]
        public int GroupId { get; set; }

        [Required(ErrorMessage = "Provide Company Name")]
        [Display(Name = "Comp Name")]
        public string CompName { get; set; }

        [Required(ErrorMessage = "Provide Reg Name")]
        [Display(Name = "Reg Name")]
        public string RegName { get; set; }

        [Required(ErrorMessage = "Provide Address")]
        [Display(Name = "Address")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Provide Alias")]
        [Display(Name = "Alias")]
        public string Alias { get; set; }

        [Required(ErrorMessage = "Provide Company Code")]
        [Display(Name = "Comp Code")]
        public string CompCode { get; set; }

        [Required(ErrorMessage = "Provide Database Name")]
        [Display(Name = "DBN")]
        public string DBN { get; set; }

        [Required(ErrorMessage = "Provide Server")]
        [Display(Name = "Server")]
        public string Server { get; set; }

        [Required(ErrorMessage = "Provide User Code")]
        [Display(Name = "User Code")]
        public string UserCode { get; set; }

        [Required(ErrorMessage = "Provide Password")]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Provide Mail")]
        [Display(Name = "Mail")]
        public string Mail { get; set; }

        [Required(ErrorMessage = "Provide Remarks")]
        [Display(Name = "Remarks")]
        public string Remarks { get; set; }

    }
}