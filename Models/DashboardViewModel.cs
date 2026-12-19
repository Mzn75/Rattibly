namespace Rattibly.Models
{
    public class DashboardViewModel
    {
        public int TotalCredits { get; set; }
        public int PendingTasksCount { get; set; }
        public int UrgentTasksCount { get; set; }
        public double WeeklyStudyHours { get; set; }
        public int WeeklyStudyGoalHours { get; set; } = 20;
        public int StudyStreakDays { get; set; }

        public List<TodoItem> PriorityTasks { get; set; } = new();
        public List<Course> EnrolledCourses { get; set; } = new();
        public ProjectItem? PinnedProject { get; set; }
        public List<StudyBlock> TodaySchedule { get; set; } = new();
    }
}
