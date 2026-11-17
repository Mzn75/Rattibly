using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rattibly.Models
{
    public class StudySession
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public AppUser? User { get; set; }

        [Required]
        [MaxLength(120)]
        public string SubjectName { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? TopicNotes { get; set; }

        [Range(1, 1440)]
        public int DurationMinutes { get; set; }

        public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
    }
}
