namespace SchoolManagementApi.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Address { get; set; } = string.Empty;
        public int ClassroomId { get; set; }
        public Classroom? Classroom { get; set; }
        public ICollection<Mark> Marks { get; set; } = new List<Mark>();
        public ICollection<Attendance> Attendance { get; set; } = new List<Attendance>();
    }
}
