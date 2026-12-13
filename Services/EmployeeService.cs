using WebApplication1.Dtos;
using WebApplication1.Models;
using WebApplication1.Repositories.Interfaces;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Services;

public sealed class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IDepartmentRepository _departmentRepository;

    public EmployeeService(
        IEmployeeRepository employeeRepository,
        IDepartmentRepository departmentRepository)
    {
        _employeeRepository = employeeRepository;
        _departmentRepository = departmentRepository;
    }

    public Task<List<Employee>> GetAllAsync()
    {
        return _employeeRepository.GetAllAsync();
    }

    public Task<Employee?> GetByIdAsync(int id, bool includeDepartment = false)
    {
        return _employeeRepository.GetByIdAsync(id, includeDepartment);
    }

    public Task<List<Department>> GetDepartmentsAsync()
    {
        return _departmentRepository.GetAllAsync();
    }

    public Task CreateAsync(Employee employee)
    {
        return _employeeRepository.AddAsync(employee);
    }

    public Task UpdateAsync(Employee employee)
    {
        return _employeeRepository.UpdateAsync(employee);
    }

    public async Task DeleteAsync(int id)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);
        if (employee is not null)
        {
            await _employeeRepository.DeleteAsync(employee);
        }
    }

    public Task<bool> ExistsAsync(int id)
    {
        return _employeeRepository.ExistsAsync(id);
    }

    public async Task<List<EmployeeApiResponse>> GetApiEmployeesAsync(bool developersOnly = false)
    {
        var employees = await _employeeRepository.GetAllAsync();

        if (developersOnly)
        {
            employees = employees
                .Where(employee => string.Equals(
                    employee.Name,
                    "developer",
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        return employees
            .Select(employee => new EmployeeApiResponse
            {
                Id = employee.Id,
                Name = employee.Name,
                Hiredate = employee.Hiredate,
                Email = employee.Email,
                DepartmentId = employee.DepartmentId
            })
            .ToList();
    }
}
