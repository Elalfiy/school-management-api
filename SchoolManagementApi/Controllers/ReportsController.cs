using SchoolManagementApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SchoolManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Teacher")]
    public class ReportsController : ControllerBase
    {
        private readonly SchoolService school;

        public ReportsController(SchoolService school)
        {
            this.school = school;
        }

        [HttpGet("classrooms/{id}/ranking")]
        public async Task<IActionResult> Ranking(int id, int term = 1)
        {
            if (term < 1 || term > 2)
                return BadRequest("Term must be 1 or 2");
            try
            {
                return Ok(await school.RankingAsync(id, term));
            }
            catch (KeyNotFoundException)
            {
                return NotFound("Class not found");
            }
        }
    }
}
