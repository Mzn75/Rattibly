namespace Rattibly.Models
{
    public class SettingsViewModel
    {
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int WeeklyStudyGoalHours { get; set; } = 20;
        public string GpaScale { get; set; } = "4.0";
        public int DefaultTimerMinutes { get; set; } = 25;
        public bool EmailRemindersEnabled { get; set; } = true;
    }
}
