namespace SchoolManagementApi.Models
{
    public class Mark
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public Student? Student { get; set; }
        public int SubjectId { get; set; }
        public Subject? Subject { get; set; }
        public int Term { get; set; }
        public decimal Score { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
