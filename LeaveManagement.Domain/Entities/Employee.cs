using LeaveManagement.Domain.Entities.Enums;

namespace LeaveManagement.Domain.Entities;

public class Employee
{
    public int Id { get; set; }
    public string? FullName { get; set; } 
    public string? Email { get; set; }
    public string? Password { get; set; } 
    public string? Department { get; set; }
    public UserRole Role { get; set; }
    public ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
}
