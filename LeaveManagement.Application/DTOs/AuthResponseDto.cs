using LeaveManagement.Domain.Entities.Enums;

namespace LeaveManagement.Application.DTOs;

public class AuthResponseDto
{
    public string? Token { get; set; } 
    public string? Email { get; set; } 
    public string? FullName { get; set; }
    public string? Role { get; set; } 
}