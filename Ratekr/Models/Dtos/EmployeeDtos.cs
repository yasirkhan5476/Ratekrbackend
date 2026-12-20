using System.ComponentModel.DataAnnotations;

namespace Ratekr.Models.Dtos;
public class EmployeeCreateDto
{
    [Required, StringLength(150)] public string FullName { get; set; } = "";
    [Required, EmailAddress, StringLength(256)] public string Email { get; set; } = "";
    [Required, MinLength(8)] public string Password { get; set; } = "";
    public string? Title { get; set; }
}

public class EmployeeUpdateDto
{
    public int EmployeeId { get; set; }
    [Required, StringLength(150)] public string FullName { get; set; } = "";
    [Required, EmailAddress, StringLength(256)] public string Email { get; set; } = "";
    public string? Title { get; set; }
}
