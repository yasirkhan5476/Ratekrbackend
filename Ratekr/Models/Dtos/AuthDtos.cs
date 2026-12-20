using System.ComponentModel.DataAnnotations;
namespace Ratekr.Models.Dtos
{
    public class AuthDtos
    {
    }
}
public class SignupDto
{
    [Required, StringLength(150)] public string FullName { get; set; } = "";
    [Required, EmailAddress, StringLength(256)] public string Email { get; set; } = "";
    [Required, MinLength(8)] public string Password { get; set; } = "";
    public string? Title { get; set; }
}

public class LoginDto
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required] public string Password { get; set; } = "";
}

public class ForgotPasswordDto
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, MinLength(8)] public string NewPassword { get; set; } = "";
}

public class ResetPasswordDto
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required] public string Token { get; set; } = "";
    [Required, MinLength(8)] public string NewPassword { get; set; } = "";
}

public record EmployeeDto(int EmployeeId, string FullName, string Email, string? Title);
public record AuthResponse(string Token, EmployeeDto User);
