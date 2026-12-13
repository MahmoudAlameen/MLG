using WebApplication1.Models;
using WebApplication1.Repositories.Interfaces;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Services;

public sealed class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _departmentRepository;

    public DepartmentService(IDepartmentRepository departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public Task<List<Department>> GetAllAsync()
    {
        return _departmentRepository.GetAllAsync();
    }

    public Task<Department?> GetByIdAsync(int id)
    {
        return _departmentRepository.GetByIdAsync(id);
    }

    public Task CreateAsync(Department department)
    {
        return _departmentRepository.AddAsync(department);
    }

    public Task UpdateAsync(Department department)
    {
        return _departmentRepository.UpdateAsync(department);
    }

    public async Task<DepartmentDeleteResult> DeleteAsync(int id)
    {
        var department = await _departmentRepository.GetByIdAsync(id);
        if (department is null)
        {
            return DepartmentDeleteResult.NotFound;
        }

        if (await _departmentRepository.HasEmployeesAsync(id))
        {
            return DepartmentDeleteResult.HasEmployees;
        }

        await _departmentRepository.DeleteAsync(department);
        return DepartmentDeleteResult.Deleted;
    }

    public Task<bool> ExistsAsync(int id)
    {
        return _departmentRepository.ExistsAsync(id);
    }
}
