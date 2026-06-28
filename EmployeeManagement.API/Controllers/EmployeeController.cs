using EmployeeManagement.API.Models;
using EmployeeManagement.API.Sevices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;
        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _service.GetAllAsync();
            if (employees == null)
            {
                return NotFound();
            }
            return Ok(employees);
        }
        [HttpGet("id")]
        public async Task<IActionResult> GetEmployeeById(string id)
        {

            var employee = await _service.GetByIdAsync(id);
            return Ok(employee);
        }
        [HttpPost]
        public async Task<IActionResult> CreateEmployee(Employee employee)
        {
            await _service.CreateAsync(employee);
            return Ok("Employees added successfully");
        }
        [HttpPut]
        public async Task<IActionResult> UpdateEmployee(string id, Employee employee)
        {
            await _service.UpdateAsync(id, employee);
            return Ok("Employee updated successfully");
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteEmployee(string id)
        {
            await _service.DeleteAsync(id);
            return Ok("Employee deleted successfully");
        }
    }
}
