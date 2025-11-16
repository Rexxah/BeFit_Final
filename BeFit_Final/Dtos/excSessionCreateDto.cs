using System.ComponentModel.DataAnnotations;

namespace BeFit_Final.Dtos
{
    public class excSessionCreateDto
    {
        [Required]
        [Display(Name = "Data rozpoczęcia")]
        public DateTime StartDateTime { get; set; }

        [Required]
        [Display(Name = "Data zakończenia")]
        public DateTime EndDateTime { get; set; }
    }
}
