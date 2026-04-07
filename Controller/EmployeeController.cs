using Employee.Employee.BL.Interfaces;
using Employee.Employee.DAL;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Employee.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _emp;

        public EmployeesController(IEmployeeService emp)
        {
            _emp = emp;
        }

        [HttpGet]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] string? search = null)
        {
            try
            {
                var employees = await _emp.GetEmployees(pageNumber, pageSize, search);
                return Ok(employees);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to fetch employees", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,User")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var employee = await _emp.GetEmployee(id);
                if (employee == null) return NotFound(new { message = "Employee not found" });
                return Ok(employee);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to fetch employee", error = ex.Message });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add(Employees employee)
        {
            try
            {
                employee.Id = Guid.NewGuid();
                await _emp.AddEmployee(employee);
                return Ok(new { message = "Employee added successfully", employee });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to add employee", error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(Guid id, Employees employee)
        {
            try
            {
                employee.Id = id;
                var rowsAffected = await _emp.UpdateEmployee(employee);
                if (rowsAffected == 0) return NotFound(new { message = "Employee not found" });
                return Ok(new { message = "Employee updated successfully", employee });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to update employee", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var rowsAffected = await _emp.DeleteEmployee(id);
                if (rowsAffected == 0) return NotFound(new { message = "Employee not found" });
                return Ok(new { message = "Employee deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to delete employee", error = ex.Message });
            }
        }
    }
}
