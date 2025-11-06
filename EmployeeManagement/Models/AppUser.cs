namespace EmployeeManagement.Models
{
    public class AppUser
    {
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty; // demo only
        public string[] Roles { get; set; } = Array.Empty<string>();
    }
}
