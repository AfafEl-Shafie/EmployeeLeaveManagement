using LeaveManagement.Domain.Entities.Enums;

namespace LeaveManagement.Domain.Entities;

public class LeaveRequest
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }  
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? Reason { get; set; }
    public LeaveStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public Employee? Employee { get; set; } 
}
