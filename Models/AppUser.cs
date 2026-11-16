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
    }
}
