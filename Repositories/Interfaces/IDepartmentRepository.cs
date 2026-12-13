using WebApplication1.Models;

namespace WebApplication1.Repositories.Interfaces;

public interface IDepartmentRepository
{
    Task<List<Department>> GetAllAsync();
    Task<Department?> GetByIdAsync(int id);
    Task AddAsync(Department department);
    Task UpdateAsync(Department department);
    Task DeleteAsync(Department department);
    Task<bool> ExistsAsync(int id);
    Task<bool> HasEmployeesAsync(int id);
}
