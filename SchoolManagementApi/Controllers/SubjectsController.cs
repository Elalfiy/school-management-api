using SchoolManagementApi.Data;
using SchoolManagementApi.Dtos;
using SchoolManagementApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace SchoolManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SubjectsController : ControllerBase
    {
        private readonly SchoolDbContext db;

        public SubjectsController(SchoolDbContext db)
        {
            this.db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await db.Subjects.Include(s => s.Teachers).OrderBy(s => s.Name).ToListAsync();
            return Ok(list.Select(s => new { s.Id, s.Name, s.Code, s.Description, s.PassMark, Teachers = s.Teachers.Count }));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add(SubjectDto dto)
        {
            var code = dto.Code.Trim().ToUpper();
            if (await db.Subjects.AnyAsync(s => s.Code == code))
                return BadRequest("A subject with this code already exists");
            var subject = new Subject { Name = dto.Name.Trim(), Code = code, Description = dto.Description.Trim(), PassMark = dto.PassMark };
            db.Subjects.Add(subject);
            await db.SaveChangesAsync();
            return Created($"/api/subjects/{subject.Id}", new { subject.Id, subject.Name, subject.Code, subject.PassMark });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var subject = await db.Subjects.FindAsync(id);
            if (subject == null)
                return NotFound("Subject not found");
            if (await db.Teachers.AnyAsync(t => t.SubjectId == id) || await db.ClassSubjects.AnyAsync(c => c.SubjectId == id))
                return BadRequest("This subject has teachers or classes, it can't be deleted");
            db.Subjects.Remove(subject);
            await db.SaveChangesAsync();
            return NoContent();
        }
    }
}
