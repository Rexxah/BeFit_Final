using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace BeFit_Final.Models
{
    public class exccombine
    {
        public int Id { get; set; }

        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public applicationUser User { get; set; }

        [Display(Name = "Session")]
        [Required(ErrorMessage = "Please select a session")]
        public int SessionId { get; set; }

        [Display(Name = "Exercise Type")]
        [Required(ErrorMessage = "Please select an exercise type")]
        public int ExerciseTypeId { get; set; }

        [Display(Name = "Weight")]
        [Range(0, 1000, ErrorMessage = "Weight must be between 0 and 1000 kg")]
        public double Weight { get; set; }

        [Display(Name = "Sets")]
        [Range(1, 100, ErrorMessage = "Sets must be between 1 and 100")]
        [Required(ErrorMessage = "Number of sets is required")]
        public int Sets { get; set; }

        [Display(Name = "Reps")]
        [Range(1, 1000, ErrorMessage = "Reps must be between 1 and 1000")]
        [Required(ErrorMessage = "Number of reps is required")]
        public int Reps { get; set; }

        // Nawigacyjne
        [ForeignKey("SessionId")]
        public excsession Session { get; set; }

        [ForeignKey("ExerciseTypeId")]
        public exctype ExerciseType { get; set; }
    }
}
