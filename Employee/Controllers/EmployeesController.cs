using Employee.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Employee.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly ApplicationDbContext _dbContext;

        public EmployeesController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // 1. Add Employee View
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // 2. Add Employee Button Click Event
        [HttpPost]
        public async Task<IActionResult> Create(Models.Entity.Employee employee)
        {
            if (ModelState.IsValid)
            {
                employee.id = Guid.NewGuid();
                await _dbContext.Employees.AddAsync(employee);
                await _dbContext.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(employee);
        }

        // 3. READ - Display all employees
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var employees = await _dbContext.Employees.AsNoTracking().ToListAsync();
            return View(employees);
        }

        // 4. DELETE - Delete an employee
        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var employee = await _dbContext.Employees.FindAsync(id);
            if (employee != null)
            {
                _dbContext.Employees.Remove(employee);
                await _dbContext.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // 5. UPDATE - Edit an employee
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var employee = await _dbContext.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // 6. UPDATE - Save edited employee
        [HttpPost]
        public async Task<IActionResult> Edit(Guid id, Models.Entity.Employee employee)
        {
            if (id != employee.id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _dbContext.Employees.Update(employee);
                await _dbContext.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(employee);
        }
    }
}
