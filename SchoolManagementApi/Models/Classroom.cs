namespace SchoolManagementApi.Models
{
    public class Classroom
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Grade { get; set; }
        public int Capacity { get; set; }
        public ICollection<Student> Students { get; set; } = new List<Student>();
        public ICollection<ClassSubject> Subjects { get; set; } = new List<ClassSubject>();
    }
}
