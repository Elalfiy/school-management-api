using SchoolManagementApi.Data;
using SchoolManagementApi.Models;
using Microsoft.EntityFrameworkCore;

namespace SchoolManagementApi.Repositories
{
    public interface IUserRepo : IGenericRepo<AppUser>
    {
        Task<AppUser?> GetByEmailAsync(string email);
    }

    public class UserRepo : GenericRepo<AppUser>, IUserRepo
    {
        public UserRepo(SchoolDbContext db) : base(db) { }

        public async Task<AppUser?> GetByEmailAsync(string email) =>
            await db.Users.FirstOrDefaultAsync(u => u.Email == email.Trim().ToLower());
    }
}
