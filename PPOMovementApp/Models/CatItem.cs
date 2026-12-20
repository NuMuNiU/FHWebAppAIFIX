using System.ComponentModel.DataAnnotations;

namespace HRMApp.Models
{
    public class CatItem
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "Provide Catagory")]
        [Display(Name = "Catagory")]
        public string Cat { get; set; }

        [Required(ErrorMessage = "Provide Item")]
        [Display(Name = "Item")]
        public string Item { get; set; }
    }
}