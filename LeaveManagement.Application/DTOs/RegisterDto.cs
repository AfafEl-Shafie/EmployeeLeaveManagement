using LeaveManagement.Domain.Entities.Enums;

namespace LeaveManagement.Application.DTOs;

public class RegisterDto
{
    public string? FullName { get; set; } 
    public string? Email { get; set; } 
    public string? Password { get; set; } 
    public string? Department { get; set; } 
    public UserRole Role { get; set; }
}