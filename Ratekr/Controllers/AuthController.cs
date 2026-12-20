using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Ratekr.Models;
using Ratekr.Models.Dtos;
using Ratekr.Models.Entities;

namespace Ratekr.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly EmployeeDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(EmployeeDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // POST: api/auth/signup
        [HttpPost("signup")]
        public async Task<ActionResult<AuthResponse>> Signup(SignupDto dto)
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

            return Ok(new AuthResponse(CreateToken(employee), ToDto(employee)));
        }

        // POST: api/auth/login
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> Login(LoginDto dto)
        {
            var email = dto.Email.Trim().ToLower();
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Email.ToLower() == email);

            if (employee is null || !VerifyPassword(dto.Password, employee.PasswordHash))
                return Unauthorized(new { message = "Invalid email or password." });

            return Ok(new AuthResponse(CreateToken(employee), ToDto(employee)));
        }

        // POST: api/auth/forgot-password  (email + new password, no email sending)
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
        {
            var email = dto.Email.Trim().ToLower();
            var employee = await _context.Employees.FirstOrDefaultAsync(e => e.Email.ToLower() == email);

            if (employee is null)
                return NotFound(new { message = "No account found with this email." });

            employee.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Password changed. You can now log in." });
        }

        // ---------- helpers ----------
        private static EmployeeDto ToDto(Employee e) => new(e.EmployeeId, e.FullName, e.Email, e.Title);

        private static bool VerifyPassword(string password, string hash)
        {
            try { return BCrypt.Net.BCrypt.Verify(password, hash); }
            catch { return false; }
        }

        private string CreateToken(Employee e)
        {
            var jwt = _config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));

            var claims = new[]
            {
                new Claim("uid", e.EmployeeId.ToString()),
                new Claim("name", e.FullName),
                new Claim("email", e.Email)
            };

            var token = new JwtSecurityToken(
                issuer: jwt["Issuer"],
                audience: jwt["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(int.Parse(jwt["ExpiresMinutes"]!)),
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}