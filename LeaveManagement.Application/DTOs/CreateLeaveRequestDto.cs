namespace LeaveManagement.Application.DTOs;

public class CreateLeaveRequestDto
{

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? Reason { get; set; } 
}