using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Rattibly.Models
{
    public class AppUser : IdentityUser
    {
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? AcademicTrack { get; set; }

        [MaxLength(120)]
        public string? University { get; set; }

        [MaxLength(40)]
        public string? AcademicYear { get; set; }

        [MaxLength(280)]
        public string? Bio { get; set; }

        [Range(1, 120)]
        public int WeeklyStudyGoalHours { get; set; } = 20;

        [MaxLength(10)]
        public string GpaScale { get; set; } = "4.0"; // "4.0" | "5.0" | "100"

        [Range(5, 180)]
        public int DefaultTimerMinutes { get; set; } = 25;

        public bool EmailRemindersEnabled { get; set; } = true;
    }
}
