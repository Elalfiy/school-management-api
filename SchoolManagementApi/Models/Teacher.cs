namespace SchoolManagementApi.Models
{
    public class Teacher
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public int SubjectId { get; set; }
        public Subject? Subject { get; set; }
        public ICollection<ClassSubject> Classes { get; set; } = new List<ClassSubject>();
    }
}
