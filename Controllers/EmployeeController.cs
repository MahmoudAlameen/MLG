using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
using WebApplication1.Services.Interfaces;

namespace WebApplication1.Controllers
{
    [Route("employees")]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _employeeService;

        public EmployeeController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        // GET: Employee
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            return View(await _employeeService.GetAllAsync());
        }

        // GET: Employee/Details/5
        [HttpGet("details/{id}")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _employeeService.GetByIdAsync(id.Value, includeDepartment: true);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // GET: Employee/Create
        [HttpGet("create")]
        public async Task<IActionResult> Create()
        {
            await LoadDepartmentsAsync();
            return View();
        }

        // POST: Employee/Create
        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Hiredate,Email,DepartmentId")] Employee employee)
        {
            if (!ModelState.IsValid)
            {
                await LoadDepartmentsAsync(employee.DepartmentId);
                return View(employee);
            }

            await _employeeService.CreateAsync(employee);
            return RedirectToAction(nameof(Index));
        }

        // GET: Employee/Edit/5
        [HttpGet("edit/{id}")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _employeeService.GetByIdAsync(id.Value);
            if (employee == null)
            {
                return NotFound();
            }

            await LoadDepartmentsAsync(employee.DepartmentId);
            return View(employee);
        }

        // POST: Employee/Edit/5
        [HttpPost("edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Hiredate,Email,DepartmentId")] Employee employee)
        {
            if (id != employee.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                await LoadDepartmentsAsync(employee.DepartmentId);
                return View(employee);
            }

            try
            {
                await _employeeService.UpdateAsync(employee);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _employeeService.ExistsAsync(employee.Id))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Employee/Delete/5
        [HttpGet("delete/{id}")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _employeeService.GetByIdAsync(id.Value, includeDepartment: true);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // POST: Employee/Delete/5
        [HttpPost("delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!await _employeeService.ExistsAsync(id))
            {
                return NotFound();
            }

            await _employeeService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadDepartmentsAsync(int? selectedDepartmentId = null)
        {
            var departments = await _employeeService.GetDepartmentsAsync();

            ViewData["DepartmentId"] = new SelectList(departments, "Id", "Name", selectedDepartmentId);
        }

    }
}
