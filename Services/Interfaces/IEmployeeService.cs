using WebApplication1.Dtos;
using WebApplication1.Models;

namespace WebApplication1.Services.Interfaces;

public interface IEmployeeService
{
    Task<List<Employee>> GetAllAsync();
    Task<Employee?> GetByIdAsync(int id, bool includeDepartment = false);
    Task<List<Department>> GetDepartmentsAsync();
    Task CreateAsync(Employee employee);
    Task UpdateAsync(Employee employee);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<List<EmployeeApiResponse>> GetApiEmployeesAsync(bool developersOnly = false);
}
