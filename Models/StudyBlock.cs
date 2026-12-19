using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rattibly.Models
{
    public class StudyBlock
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public AppUser? User { get; set; }

        [Required]
        [MaxLength(160)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(40)]
        public string CourseCode { get; set; } = "General";

        [Required]
        [MaxLength(40)]
        public string ColorToken { get; set; } = "--sn-primary";

        // 0 = Sunday .. 6 = Saturday (matches System.DayOfWeek)
        [Range(0, 6)]
        public int DayOfWeekIndex { get; set; }

        // Stored as "HH:mm"
        [Required]
        [MaxLength(5)]
        public string StartTime { get; set; } = "09:00";

        // Stored as "HH:mm"
        [Required]
        [MaxLength(5)]
        public string EndTime { get; set; } = "10:30";

        [Required]
        [MaxLength(30)]
        public string BlockType { get; set; } = "Study"; // Study | Lecture | Lab | Review

        [MaxLength(160)]
        public string? LocationOrNotes { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "ToStudy"; // ToStudy | InProgress | Done

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
