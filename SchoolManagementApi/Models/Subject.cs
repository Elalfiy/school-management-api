namespace SchoolManagementApi.Models
{
    public class Subject
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int PassMark { get; set; } = 50;
        public ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();
    }
}
