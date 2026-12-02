namespace ClinicManagementSystem.Models
{
    public class ActivityLog
    {
        public int LogID { get; set; }
        public int UserID { get; set; }
        public string Username { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Action { get; set; } = "";
        public string Module { get; set; } = "";
        public string Description { get; set; } = "";
        public string IPAddress { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }
}