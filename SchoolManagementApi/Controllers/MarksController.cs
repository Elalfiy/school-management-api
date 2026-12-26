using System.Security.Claims;
using SchoolManagementApi.Dtos;
using SchoolManagementApi.Repositories;
using SchoolManagementApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SchoolManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Teacher")]
    public class MarksController : ControllerBase
    {
        private readonly SchoolService school;
        private readonly IUserRepo users;

        public MarksController(SchoolService school, IUserRepo users)
        {
            this.school = school;
            this.users = users;
        }

        [HttpPost]
        public async Task<IActionResult> Save(MarkDto dto)
        {
            var user = await users.GetByIdAsync(int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!));
            if (user == null)
                return Unauthorized();
            try
            {
                var mark = await school.SaveMarkAsync(dto, user);
                return Ok(new { mark.Id, mark.StudentId, mark.SubjectId, mark.Term, mark.Score });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, ex.Message);
            }
            catch (SchoolException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
