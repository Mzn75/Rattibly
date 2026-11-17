using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rattibly.Models
{
    public class AssignmentItem
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public AppUser? User { get; set; }

        [Required]
        [MaxLength(180)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(40)]
        public string CourseCode { get; set; } = "General";

        [Required]
        [MaxLength(40)]
        public string ColorToken { get; set; } = "--sn-primary";

        [Required]
        [MaxLength(30)]
        public string Category { get; set; } = "Assignment"; // Assignment | Lab | Quiz | Project

        [Range(0, 100)]
        public int WeightPercent { get; set; } = 5;

        public DateTime DueAt { get; set; }

        public bool IsSubmitted { get; set; }

        [MaxLength(300)]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
