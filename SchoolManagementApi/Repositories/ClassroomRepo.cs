using SchoolManagementApi.Data;
using SchoolManagementApi.Models;
using Microsoft.EntityFrameworkCore;

namespace SchoolManagementApi.Repositories
{
    public interface IClassroomRepo : IGenericRepo<Classroom>
    {
        Task<List<Classroom>> GetAllWithCountAsync();
        Task<Classroom?> GetDetailsAsync(int id);
        Task<bool> NameExistsAsync(string name, int exceptId = 0);
        Task<int> CountStudentsAsync(int id);
    }

    public class ClassroomRepo : GenericRepo<Classroom>, IClassroomRepo
    {
        public ClassroomRepo(SchoolDbContext db) : base(db) { }

        public async Task<List<Classroom>> GetAllWithCountAsync() =>
            await db.Classrooms.Include(c => c.Students).OrderBy(c => c.Grade).ThenBy(c => c.Name).ToListAsync();

        public async Task<Classroom?> GetDetailsAsync(int id) =>
            await db.Classrooms
                .Include(c => c.Students)
                .Include(c => c.Subjects).ThenInclude(s => s.Subject)
                .Include(c => c.Subjects).ThenInclude(s => s.Teacher)
                .FirstOrDefaultAsync(c => c.Id == id);

        public async Task<bool> NameExistsAsync(string name, int exceptId = 0) =>
            await db.Classrooms.AnyAsync(c => c.Name == name && c.Id != exceptId);

        public async Task<int> CountStudentsAsync(int id) =>
            await db.Students.CountAsync(s => s.ClassroomId == id);
    }
}
