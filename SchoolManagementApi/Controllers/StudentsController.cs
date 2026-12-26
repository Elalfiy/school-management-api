using SchoolManagementApi.Dtos;
using SchoolManagementApi.Repositories;
using SchoolManagementApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SchoolManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentRepo students;
        private readonly SchoolService school;

        public StudentsController(IStudentRepo students, SchoolService school)
        {
            this.students = students;
            this.school = school;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int? classroomId, string? name)
        {
            var list = await students.SearchAsync(classroomId, name);
            return Ok(list.Select(s => new { s.Id, s.FullName, s.Email, s.Phone, s.DateOfBirth, Classroom = s.Classroom!.Name }));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var s = await students.GetFullAsync(id);
            if (s == null)
                return NotFound("Student not found");
            return Ok(new
            {
                s.Id,
                s.FullName,
                s.Email,
                s.Phone,
                s.DateOfBirth,
                s.Address,
                s.ClassroomId,
                Classroom = s.Classroom!.Name,
                Subjects = s.Classroom.Subjects.Select(c => c.Subject!.Name).OrderBy(n => n)
            });
        }

        [HttpGet("{id}/report")]
        public async Task<IActionResult> Report(int id, int term = 1)
        {
            if (term < 1 || term > 2)
                return BadRequest("Term must be 1 or 2");
            try
            {
                return Ok(await school.ReportCardAsync(id, term));
            }
            catch (KeyNotFoundException)
            {
                return NotFound("Student not found");
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add(StudentDto dto)
        {
            try
            {
                var student = await school.AddStudentAsync(dto);
                return CreatedAtAction(nameof(Get), new { id = student.Id }, new { student.Id, student.FullName, student.Email });
            }
            catch (SchoolException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, StudentDto dto)
        {
            try
            {
                await school.UpdateStudentAsync(id, dto);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound("Student not found");
            }
            catch (SchoolException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await students.GetByIdAsync(id);
            if (student == null)
                return NotFound("Student not found");
            students.Remove(student);
            await students.SaveAsync();
            return NoContent();
        }
    }
}
