using Microsoft.AspNetCore.Mvc;
using MiniCrm.Api.Models;
using MiniCrm.Api.Repositories;

namespace MiniCrm.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeRepository _employeeRepository;

    public EmployeesController(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetEmployees([FromQuery] string? search)
    {
        var employees = await _employeeRepository.GetEmployeesAsync(search);
        return Ok(employees);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetEmployee(int id)
    {
        var employee = await _employeeRepository.GetEmployeeByIdAsync(id);
        if (employee == null) return NotFound();

        return Ok(employee);
    }

    [HttpPost]
    public async Task<IActionResult> CreateEmployee([FromBody] Employee employee)
    {
        var created = await _employeeRepository.CreateEmployeeAsync(employee);
        return CreatedAtAction(nameof(GetEmployee), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEmployee(int id, [FromBody] Employee employeeUpdate)
    {
        var employee = await _employeeRepository.GetEmployeeByIdAsync(id);
        if (employee == null) return NotFound();

        employee.FullName = employeeUpdate.FullName;
        employee.Position = employeeUpdate.Position;
        if (!string.IsNullOrEmpty(employeeUpdate.PasswordHash))
        {
            employee.PasswordHash = employeeUpdate.PasswordHash;
        }

        await _employeeRepository.UpdateEmployeeAsync(employee);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEmployee(int id)
    {
        var employee = await _employeeRepository.GetEmployeeByIdAsync(id);
        if (employee == null) return NotFound();

        await _employeeRepository.DeleteEmployeeAsync(employee);
        return NoContent();
    }
}
