using SchoolManagementApi.Data;
using SchoolManagementApi.Models;
using Microsoft.EntityFrameworkCore;

namespace SchoolManagementApi.Repositories
{
    public interface ITeacherRepo : IGenericRepo<Teacher>
    {
        Task<List<Teacher>> GetAllWithSubjectAsync();
        Task<bool> HasClassesAsync(int id);
    }

    public class TeacherRepo : GenericRepo<Teacher>, ITeacherRepo
    {
        public TeacherRepo(SchoolDbContext db) : base(db) { }

        public async Task<List<Teacher>> GetAllWithSubjectAsync() =>
            await db.Teachers.Include(t => t.Subject).Include(t => t.Classes).ThenInclude(c => c.Classroom).OrderBy(t => t.FullName).ToListAsync();

        public async Task<bool> HasClassesAsync(int id) =>
            await db.ClassSubjects.AnyAsync(c => c.TeacherId == id);
    }
}
