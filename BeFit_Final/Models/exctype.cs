using System.ComponentModel.DataAnnotations;

namespace BeFit_Final.Models
{
    public class exctype
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Exercise type name is required")]
        [MaxLength(255, ErrorMessage = "Name cannot exceed 255 characters")]
        [MinLength(2, ErrorMessage = "Name must be at least 2 characters")]
        [Display(Name = "Exercise Type")]
        public string Name { get; set; }
    }
}
