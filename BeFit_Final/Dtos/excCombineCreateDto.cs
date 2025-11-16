using System.ComponentModel.DataAnnotations;

namespace BeFit_Final.Dtos
{
    public class excCombineCreateDto
    {
        [Required]
        public int SessionId { get; set; }

        [Required]
        public int ExerciseTypeId { get; set; }

        [Required]
        public double Weight { get; set; }

        [Required]
        public int Sets { get; set; }

        [Required]
        public int Reps { get; set; }
    }
}
