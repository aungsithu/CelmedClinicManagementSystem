namespace ClinicManagementSystem.Models
{
    public class AppUser
    {
        public int UserID { get; set; }
        public string FullName { get; set; } = "";
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public string Role { get; set; } = "User";
        public bool IsActive { get; set; } = true;
    }
}