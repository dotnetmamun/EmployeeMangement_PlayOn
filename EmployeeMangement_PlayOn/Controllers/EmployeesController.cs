using EmployeeMangement_PlayOn.Models;
using EmployeeMangement_PlayOn.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeMangement_PlayOn.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly DapperRepository _repo;

        public EmployeesController(DapperRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetEmployees()
        {
            try
            {
                var employees = await _repo.GetEmployeesAsync();
                return Ok(employees);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error fetching employees: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddEmployee([FromBody] Employee employee)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var newEmp = await _repo.AddEmployeeAsync(employee);
                //return Ok("Employee added successfully.");
                //return Ok(newEmp);
                return Ok(new { success = newEmp > 0, employee });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error adding employee: {ex.Message}");
            }
        }
    }
}
