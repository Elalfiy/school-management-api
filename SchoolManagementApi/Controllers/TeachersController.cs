using SchoolManagementApi.Dtos;
using SchoolManagementApi.Models;
using SchoolManagementApi.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SchoolManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TeachersController : ControllerBase
    {
        private readonly ITeacherRepo teachers;
        private readonly IUserRepo users;
        private readonly IGenericRepo<Subject> subjects;

        public TeachersController(ITeacherRepo teachers, IUserRepo users, IGenericRepo<Subject> subjects)
        {
            this.teachers = teachers;
            this.users = users;
            this.subjects = subjects;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await teachers.GetAllWithSubjectAsync();
            return Ok(list.Select(t => new
            {
                t.Id,
                t.FullName,
                t.Email,
                t.Phone,
                Subject = t.Subject!.Name,
                Classes = t.Classes.Select(c => c.Classroom!.Name).OrderBy(n => n)
            }));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add(TeacherDto dto)
        {
            var email = dto.Email.Trim().ToLower();
            if (await users.GetByEmailAsync(email) != null)
                return BadRequest("This email is already used");
            if (await subjects.GetByIdAsync(dto.SubjectId) == null)
                return BadRequest("Subject not found");

            var teacher = new Teacher { FullName = dto.FullName.Trim(), Email = email, Phone = dto.Phone, SubjectId = dto.SubjectId };
            await teachers.AddAsync(teacher);
            await users.AddAsync(new AppUser { FullName = teacher.FullName, Email = email, PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password), Role = "Teacher", Teacher = teacher });
            await teachers.SaveAsync();
            return Created($"/api/teachers/{teacher.Id}", new { teacher.Id, teacher.FullName, teacher.Email });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var teacher = await teachers.GetByIdAsync(id);
            if (teacher == null)
                return NotFound("Teacher not found");
            if (await teachers.HasClassesAsync(id))
                return BadRequest("This teacher still teaches classes, give them to another teacher first");
            teachers.Remove(teacher);
            await teachers.SaveAsync();
            return NoContent();
        }
    }
}
