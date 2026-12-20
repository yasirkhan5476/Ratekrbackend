using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ratekr.Models;
using Ratekr.Models.Dtos;
using Ratekr.Models.Entities;

namespace Ratekr.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly EmployeeDbContext _context;

        public EmployeesController(EmployeeDbContext context)
        {
            _context = context;
        }

        // GET: api/Employees
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EmployeeDto>>> GetEmployees()
        {
            return await _context.Employees
                .Select(e => new EmployeeDto(e.EmployeeId, e.FullName, e.Email, e.Title))
                .ToListAsync();
        }

        // GET: api/Employees/5
        [HttpGet("{id}")]
        public async Task<ActionResult<EmployeeDto>> GetEmployee(int id)
        {
            var employee = await _context.Employees
                .Where(e => e.EmployeeId == id)
                .Select(e => new EmployeeDto(e.EmployeeId, e.FullName, e.Email, e.Title))
                .FirstOrDefaultAsync();

            return employee is null ? NotFound() : employee;
        }

        // POST: api/Employees  (admin-style create; password is hashed)
        [HttpPost]
        public async Task<ActionResult<EmployeeDto>> PostEmployee(EmployeeCreateDto dto)
        {
            var email = dto.Email.Trim().ToLower();
            if (await _context.Employees.AnyAsync(e => e.Email.ToLower() == email))
                return Conflict(new { message = "An account with this email already exists." });

            var employee = new Employee
            {
                FullName = dto.FullName.Trim(),
                Email = email,
                Title = dto.Title?.Trim(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            var result = new EmployeeDto(employee.EmployeeId, employee.FullName, employee.Email, employee.Title);
            return CreatedAtAction(nameof(GetEmployee), new { id = employee.EmployeeId }, result);
        }

        // PUT: api/Employees/5  (never touches the password)
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEmployee(int id, EmployeeUpdateDto dto)
        {
            if (id != dto.EmployeeId) return BadRequest();

            var employee = await _context.Employees.FindAsync(id);
            if (employee is null) return NotFound();

            var email = dto.Email.Trim().ToLower();
            if (await _context.Employees.AnyAsync(e => e.EmployeeId != id && e.Email.ToLower() == email))
                return Conflict(new { message = "Another account already uses this email." });

            employee.FullName = dto.FullName.Trim();
            employee.Email = email;
            employee.Title = dto.Title?.Trim();

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Employees/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee is null) return NotFound();

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}