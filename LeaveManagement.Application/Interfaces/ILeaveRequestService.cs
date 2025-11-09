using LeaveManagement.Application.DTOs;
using LeaveManagement.Domain.Entities.Enums;

namespace LeaveManagement.Application.Interfaces;

public interface ILeaveRequestService
{
    Task<LeaveRequestDto> CreateAsync(int employeeId, CreateLeaveRequestDto dto);
    Task<IEnumerable<LeaveRequestDto>> GetEmployeeLeaveAsync(int employeeId);
    Task<IEnumerable<LeaveRequestDto>> GetAllAsync(LeaveStatus? status, int? employeeId);
    Task<LeaveRequestDto> ApproveAsync(int id);
    Task<LeaveRequestDto> RejectAsync(int id);
}
