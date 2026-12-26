using SchoolManagementApi.Data;
using SchoolManagementApi.Models;
using Microsoft.EntityFrameworkCore;

namespace SchoolManagementApi.Repositories
{
    public interface IStudentRepo : IGenericRepo<Student>
    {
        Task<List<Student>> SearchAsync(int? classroomId, string? name);
        Task<Student?> GetFullAsync(int id);
        Task<bool> EmailExistsAsync(string email, int exceptId = 0);
    }

    public class StudentRepo : GenericRepo<Student>, IStudentRepo
    {
        public StudentRepo(SchoolDbContext db) : base(db) { }

        public async Task<List<Student>> SearchAsync(int? classroomId, string? name)
        {
            var q = db.Students.Include(s => s.Classroom).AsQueryable();
            if (classroomId.HasValue)
                q = q.Where(s => s.ClassroomId == classroomId.Value);
            if (!string.IsNullOrWhiteSpace(name))
                q = q.Where(s => s.FullName.ToLower().Contains(name.Trim().ToLower()));
            return await q.OrderBy(s => s.FullName).ToListAsync();
        }

        public async Task<Student?> GetFullAsync(int id) =>
            await db.Students
                .Include(s => s.Classroom).ThenInclude(c => c!.Subjects).ThenInclude(cs => cs.Subject)
                .Include(s => s.Marks)
                .Include(s => s.Attendance)
                .FirstOrDefaultAsync(s => s.Id == id);

        public async Task<bool> EmailExistsAsync(string email, int exceptId = 0) =>
            await db.Students.AnyAsync(s => s.Email == email && s.Id != exceptId);
    }
}
