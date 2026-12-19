namespace Rattibly.Models
{
    public class KanbanCardViewModel
    {
        public int Id { get; set; }
        public string SourceType { get; set; } = "StudyBlock";
        public string Title { get; set; } = string.Empty;
        public string CourseCode { get; set; } = "General";
        public string ColorToken { get; set; } = "--sn-primary";
        public string MetaLabel { get; set; } = string.Empty;
        public string BadgeText { get; set; } = string.Empty;
        public string Status { get; set; } = "ToStudy";
        public int? DayOfWeekIndex { get; set; }
    }
}
