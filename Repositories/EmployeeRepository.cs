using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Repositories.Interfaces;

namespace WebApplication1.Repositories;

public sealed class EmployeeRepository : IEmployeeRepository
{
    private readonly ApplicationDbContext _context;

    public EmployeeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<Employee>> GetAllAsync()
    {
        return _context.Employees
            .AsNoTracking()
            .Include(employee => employee.Department)
            .OrderBy(employee => employee.Name)
            .ToListAsync();
    }

    public Task<Employee?> GetByIdAsync(int id, bool includeDepartment = false)
    {
        IQueryable<Employee> query = _context.Employees;

        if (includeDepartment)
        {
            query = query.Include(employee => employee.Department);
        }

        return query.FirstOrDefaultAsync(employee => employee.Id == id);
    }

    public async Task AddAsync(Employee employee)
    {
        await _context.Employees.AddAsync(employee);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Employee employee)
    {
        _context.Employees.Update(employee);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Employee employee)
    {
        _context.Employees.Remove(employee);
        await _context.SaveChangesAsync();
    }

    public Task<bool> ExistsAsync(int id)
    {
        return _context.Employees.AnyAsync(employee => employee.Id == id);
    }
}
