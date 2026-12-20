using System.ComponentModel.DataAnnotations;

namespace HRMApp.Models
{
    public class Cat
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "Provide Catagory Name")]
        [Display(Name = "Catagory")]
        public string CatName { get; set; }
    }
}