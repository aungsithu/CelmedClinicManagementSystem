namespace ClinicManagementSystem.Models
{
    public class GoogleCalendarEvent
    {
        public string EventID { get; set; } = "";
        public string Title { get; set; } = "";
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Location { get; set; } = "";
        public string Notes { get; set; } = "";
        public string ColorId { get; set; } = "0";
        public bool IsAllDay { get; set; } = false;

        public string DisplayTime => (IsAllDay || StartTime.TimeOfDay == TimeSpan.Zero)
            ? "All Day" : StartTime.ToString("HH:mm");
        public string DisplayText => $"{DisplayTime} {Title}";
    }
}