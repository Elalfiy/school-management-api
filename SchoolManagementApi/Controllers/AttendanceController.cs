using SchoolManagementApi.Dtos;
using SchoolManagementApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SchoolManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Teacher")]
    public class AttendanceController : ControllerBase
    {
        private readonly SchoolService school;

        public AttendanceController(SchoolService school)
        {
            this.school = school;
        }

        [HttpPost]
        public async Task<IActionResult> Take(AttendanceDto dto)
        {
            try
            {
                var present = await school.TakeAttendanceAsync(dto);
                return Ok(new { Present = present, Absent = dto.AbsentStudentIds.Distinct().Count() });
            }
            catch (SchoolException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
