using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BeFit_Final.Models
{
    public class excsession : IValidatableObject
    {
        public int Id { get; set; }

        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public applicationUser User { get; set; }

        [Required(ErrorMessage = "Start date and time is required")]
        [Display(Name = "Start Date Time")]
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy HH:mm}", ApplyFormatInEditMode = false)]
        public DateTime StartDateTime { get; set; }

        [Required(ErrorMessage = "End date and time is required")]
        [Display(Name = "End Date Time")]
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy HH:mm}", ApplyFormatInEditMode = false)]
        public DateTime EndDateTime { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (StartDateTime > EndDateTime)
            {
                yield return new ValidationResult(
                    "Start date must be before end date",
                    new[] { nameof(StartDateTime), nameof(EndDateTime) });
            }
        }
    }
}
