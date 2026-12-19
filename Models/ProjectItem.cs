using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Rattibly.Models
{
    public class ProjectItem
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

        [MaxLength(80)]
        public string? TeamLabel { get; set; }

        [MaxLength(300)]
        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }

        public bool IsPinned { get; set; }

        public bool IsCompleted { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<ProjectMilestone> Milestones { get; set; } = new();
    }

    public class ProjectMilestone
    {
        public int Id { get; set; }

        public int ProjectItemId { get; set; }

        [ForeignKey(nameof(ProjectItemId))]
        public ProjectItem? ProjectItem { get; set; }

        [Required]
        [MaxLength(180)]
        public string Title { get; set; } = string.Empty;

        public bool IsCompleted { get; set; }

        public int SortOrder { get; set; }
    }
}
