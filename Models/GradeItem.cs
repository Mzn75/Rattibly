using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rattibly.Models
{
    public class GradeItem
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public AppUser? User { get; set; }

        [Required]
        [MaxLength(40)]
        public string CourseCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(120)]
        public string CourseName { get; set; } = string.Empty;

        [Required]
        [MaxLength(40)]
        public string ColorToken { get; set; } = "--sn-primary";

        [Range(0, 12)]
        public int CreditHours { get; set; } = 3;

        // Percentage achieved so far on the graded portion (0 - 100)
        [Range(0, 100)]
        public double CurrentPercent { get; set; } = 85;

        // Percentage of the total course grade already graded (0 - 100)
        [Range(0, 100)]
        public double CompletedWeight { get; set; } = 50;

        // Desired final course percentage (0 - 100)
        [Range(0, 100)]
        public double TargetPercent { get; set; } = 90;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
