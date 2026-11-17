using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rattibly.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey(nameof(UserId))]
        public AppUser? User { get; set; }

        [Required]
        [MaxLength(24)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [MaxLength(120)]
        public string Name { get; set; } = string.Empty;

        [Range(0, 12)]
        public int CreditHours { get; set; } = 3;

        [MaxLength(120)]
        public string? Instructor { get; set; }

        [Required]
        [MaxLength(7)]
        [RegularExpression("^#([A-Fa-f0-9]{6})$")]
        public string ColorHex { get; set; } = "#2A7B76";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}