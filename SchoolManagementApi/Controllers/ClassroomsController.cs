using SchoolManagementApi.Dtos;
using SchoolManagementApi.Models;
using SchoolManagementApi.Repositories;
using SchoolManagementApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SchoolManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ClassroomsController : ControllerBase
    {
        private readonly IClassroomRepo classrooms;
        private readonly SchoolService school;

        public ClassroomsController(IClassroomRepo classrooms, SchoolService school)
        {
            this.classrooms = classrooms;
            this.school = school;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await classrooms.GetAllWithCountAsync();
            return Ok(list.Select(c => new { c.Id, c.Name, c.Grade, c.Capacity, Students = c.Students.Count, FreePlaces = c.Capacity - c.Students.Count }));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var c = await classrooms.GetDetailsAsync(id);
            if (c == null)
                return NotFound("Class not found");
            return Ok(new
            {
                c.Id,
                c.Name,
                c.Grade,
                c.Capacity,
                Students = c.Students.OrderBy(s => s.FullName).Select(s => new { s.Id, s.FullName, s.Email }),
                Subjects = c.Subjects.OrderBy(s => s.Subject!.Name).Select(s => new { s.SubjectId, Subject = s.Subject!.Name, s.TeacherId, Teacher = s.Teacher!.FullName })
            });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add(ClassroomDto dto)
        {
            var name = dto.Name.Trim().ToUpper();
            if (await classrooms.NameExistsAsync(name))
                return BadRequest("A class with this name already exists");
            var classroom = new Classroom { Name = name, Grade = dto.Grade, Capacity = dto.Capacity };
            await classrooms.AddAsync(classroom);
            await classrooms.SaveAsync();
            return CreatedAtAction(nameof(Get), new { id = classroom.Id }, new { classroom.Id, classroom.Name, classroom.Grade, classroom.Capacity });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, ClassroomDto dto)
        {
            var classroom = await classrooms.GetByIdAsync(id);
            if (classroom == null)
                return NotFound("Class not found");
            var name = dto.Name.Trim().ToUpper();
            if (await classrooms.NameExistsAsync(name, id))
                return BadRequest("A class with this name already exists");
            if (dto.Capacity < await classrooms.CountStudentsAsync(id))
                return BadRequest("Capacity can't be less than the number of students in the class");
            classroom.Name = name;
            classroom.Grade = dto.Grade;
            classroom.Capacity = dto.Capacity;
            await classrooms.SaveAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var classroom = await classrooms.GetByIdAsync(id);
            if (classroom == null)
                return NotFound("Class not found");
            if (await classrooms.CountStudentsAsync(id) > 0)
                return BadRequest("Move or remove the students of this class first");
            classrooms.Remove(classroom);
            await classrooms.SaveAsync();
            return NoContent();
        }

        [HttpPost("{id}/subjects")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AssignSubject(int id, AssignSubjectDto dto)
        {
            try
            {
                await school.AssignSubjectAsync(id, dto);
                return Ok(new { Message = "Subject assigned to the class" });
            }
            catch (KeyNotFoundException)
            {
                return NotFound("Class not found");
            }
            catch (SchoolException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
