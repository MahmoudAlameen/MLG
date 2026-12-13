using Microsoft.AspNetCore.Mvc;
using WebApplication1.Dtos;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/employees")]
public class EmployeeApiController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeeApiController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    // GET: api/employees
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EmployeeApiResponse>>> GetEmployees()
    {
        return Ok(await _employeeService.GetApiEmployeesAsync());
    }

    // GET: api/employees/developer
    [HttpGet("developer")]
    public async Task<ActionResult<IEnumerable<EmployeeApiResponse>>> GetDevelopers()
    {
        return Ok(await _employeeService.GetApiEmployeesAsync(developersOnly: true));
    }
}
