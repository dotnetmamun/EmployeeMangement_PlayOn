using EmployeeMangement_PlayOn.Models;
using EmployeeMangement_PlayOn.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeMangement_PlayOn.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly DapperRepository _repo;

        public AttendanceController(DapperRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAttendanceSummary([FromQuery] DateTime start, [FromQuery] DateTime end)
        {
            try
            {
                var summary = await _repo.GetAttendanceSummaryAsync(start, end);
                return Ok(summary);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error fetching attendance summary: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddAttendance([FromBody] IEnumerable<AttendanceInsertDto> attendanceList)
        {
            if (attendanceList == null || !attendanceList.Any())
                return BadRequest("Attendance data is required.");

            try
            {
                var newAtnd = await _repo.AddAttendanceAsync(attendanceList);
                //return Ok("Attendance records added successfully.");
                return Ok(new
                {
                    success = newAtnd > 0,
                    attendanceList,
                    message = newAtnd > 0 ? "Attendance records added successfully." : "No records were added."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error adding attendance: {ex.Message}");
            }
        }
    }
}
