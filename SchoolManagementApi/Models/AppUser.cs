namespace SchoolManagementApi.Models
{
    public class AppUser
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "Teacher";
        public int? TeacherId { get; set; }
        public Teacher? Teacher { get; set; }
    }
}
