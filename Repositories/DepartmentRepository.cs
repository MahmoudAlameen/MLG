using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Repositories.Interfaces;

namespace WebApplication1.Repositories;

public sealed class DepartmentRepository : IDepartmentRepository
{
    private readonly ApplicationDbContext _context;

    public DepartmentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<Department>> GetAllAsync()
    {
        return _context.Departments
            .AsNoTracking()
            .OrderBy(department => department.Name)
            .ToListAsync();
    }

    public Task<Department?> GetByIdAsync(int id)
    {
        return _context.Departments.FirstOrDefaultAsync(department => department.Id == id);
    }

    public async Task AddAsync(Department department)
    {
        await _context.Departments.AddAsync(department);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Department department)
    {
        _context.Departments.Update(department);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Department department)
    {
        _context.Departments.Remove(department);
        await _context.SaveChangesAsync();
    }

    public Task<bool> ExistsAsync(int id)
    {
        return _context.Departments.AnyAsync(department => department.Id == id);
    }

    public Task<bool> HasEmployeesAsync(int id)
    {
        return _context.Employees.AnyAsync(employee => employee.DepartmentId == id);
    }
}
