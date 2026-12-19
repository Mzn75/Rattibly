namespace Rattibly.Models
{
    public class ProfileViewModel
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? AcademicTrack { get; set; }
        public string? University { get; set; }
        public string? AcademicYear { get; set; }
        public string? Bio { get; set; }
        public string Initials { get; set; } = "ST";

        public int EnrolledCoursesCount { get; set; }
        public int TotalCredits { get; set; }
        public int CompletedTasksCount { get; set; }
        public int PendingAssignmentsCount { get; set; }
        public int ActiveProjectsCount { get; set; }
        public int TotalStudySessions { get; set; }
        public double TotalStudyHours { get; set; }
        public double WeeklyStudyHours { get; set; }
        public int WeeklyStudyGoalHours { get; set; } = 20;
    }
}
