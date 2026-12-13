using WebApplication1.Models;

namespace WebApplication1.Services.Interfaces;

public interface IDepartmentService
{
    Task<List<Department>> GetAllAsync();
    Task<Department?> GetByIdAsync(int id);
    Task CreateAsync(Department department);
    Task UpdateAsync(Department department);
    Task<DepartmentDeleteResult> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}

public enum DepartmentDeleteResult
{
    Deleted,
    NotFound,
    HasEmployees
}
