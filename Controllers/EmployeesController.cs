using EmployeeMVC.Models;
using EmployeeMVC.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeMVC.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly ApplicationDBContext _context;
        public EmployeeController(ApplicationDBContext context) => _context = context;

        // READ: Show all employees
        public async Task<IActionResult> Index()
        {
            var employees = await _context.Employees
            .OrderByDescending(e => e.Id)
            .ToListAsync();

            return View(employees);
        }

        // CREATE: Form
        public IActionResult Create()
        {
            ViewBag.Countries = new List<string> { "India", "USA", "UK" };
            ViewBag.States = new List<string> { "Maharashtra","Karnatak","Haryana","Gujrat", "Texas", "London" };
            ViewBag.Cities = new List<string> { "Pune", "Mumbai","Nagpur","Kolhapur","Satara", "New York", "London City" };
            return View();
        }

        // CREATE: Save new employee
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee emp)
        {
            if (ModelState.IsValid)
            {
                _context.Add(emp);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(emp);
        }

        // EDIT: Get employee by id
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var emp = await _context.Employees.FindAsync(id);
            if (emp == null) return NotFound();

            ViewBag.Countries = new List<string> { "India", "USA", "UK" };
            ViewBag.States = new List<string> { "Maharashtra","Karnatak","Haryana","Gujrat", "Texas", "London" };
            ViewBag.Cities = new List<string> { "Pune", "Mumbai","Nagpur","Kolhapur","Satara", "New York", "London City" };

            return View(emp);
        }

        // EDIT: Save changes
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Employee emp)
        {
            if (id != emp.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(emp);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(emp);
        }

        // DELETE: Confirm page
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var emp = await _context.Employees.FirstOrDefaultAsync(e => e.Id == id);
            if (emp == null) return NotFound();

            return View(emp);
        }

        // DELETE: Confirm delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var emp = await _context.Employees.FindAsync(id);
            if (emp != null)
            {
                _context.Employees.Remove(emp);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
