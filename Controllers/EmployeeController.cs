
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmployeeManagementAPI.Data;
using EmployeeManagementAPI.Models;
using EmployeeManagementAPI.DTOs;

namespace EmployeeManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmployeeController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/employee
        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _context.Employees
                .AsNoTracking()
                .ToListAsync();

            return Ok(employees);
        }

        // GET: api/employee/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var employee = await _context.Employees
                .FindAsync(id);

            if (employee == null)
                return NotFound("Employee not found");

            return Ok(employee);
        }

        // POST: api/employee
        [HttpPost]
        public async Task<IActionResult> AddEmployee(EmployeeDto dto)
        {
            // Check for duplicate email
            var emailExists = await _context.Employees
                .AnyAsync(e => e.Email == dto.Email.Trim());

            if (emailExists)
                return Conflict("Email already exists.");

            var employee = new Employee
            {
                EmpName = dto.EmpName.Trim(),
                Email = dto.Email.Trim(),
                DepartmentID = dto.DepartmentID,
                Salary = dto.Salary,
                JoiningDate = dto.JoiningDate,
                IsActive = dto.IsActive
            };

            _context.Employees.Add(employee);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetEmployeeById),
                new { id = employee.EmployeeID },
                employee
            );
        }

        // PUT: api/employee/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(
            int id, EmployeeDto dto)
        {
            var employee = await _context.Employees
                .FindAsync(id);

            if (employee == null)
                return NotFound("Employee not found");

            // Check whether another employee uses this email
            var emailExists = await _context.Employees
                .AnyAsync(e =>
                    e.Email == dto.Email.Trim() &&
                    e.EmployeeID != id);

            if (emailExists)
                return Conflict("Email already exists.");

            employee.EmpName = dto.EmpName.Trim();
            employee.Email = dto.Email.Trim();
            employee.DepartmentID = dto.DepartmentID;
            employee.Salary = dto.Salary;
            employee.JoiningDate = dto.JoiningDate;
            employee.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();

            return Ok(employee);
        }

        // DELETE: api/employee/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _context.Employees
                .FindAsync(id);

            if (employee == null)
                return NotFound("Employee not found");

            _context.Employees.Remove(employee);

            await _context.SaveChangesAsync();

            return Ok("Employee deleted successfully");
        }
    }
}
