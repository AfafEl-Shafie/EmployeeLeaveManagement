using AutoMapper;
using LeaveManagement.Application.DTOs;
using LeaveManagement.Application.Interfaces;
using LeaveManagement.Domain.Entities;
using LeaveManagement.Domain.Entities.Enums;


namespace LeaveManagement.Application.Services;

public class LeaveService : ILeaveRequestService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly ILeaveRequestRepository _leaveRequestRepository;
    private readonly IMapper _mapper;

    public LeaveService(IEmployeeRepository employeeRepository, ILeaveRequestRepository leaveRequestRepository, IMapper mapper)
    {
        _employeeRepository = employeeRepository;
        _leaveRequestRepository = leaveRequestRepository;
        _mapper = mapper;
    }
    public async Task<LeaveRequestDto> CreateAsync(int employeeId, CreateLeaveRequestDto dto)
    {
        var employee = await _employeeRepository.GetByIdAsync(employeeId);
        if (employee == null)
            throw new InvalidOperationException("Employee not found");

        if (await _leaveRequestRepository.HasOverlappingLeaveAsync(employeeId, dto.StartDate, dto.EndDate))
            throw new InvalidOperationException("You already have a leave request for this period");

        var leaveRequest = new LeaveRequest
        {
            EmployeeId = employeeId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Reason = dto.Reason,
            Status = LeaveStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        leaveRequest = await _leaveRequestRepository.AddAsync(leaveRequest);
        leaveRequest.Employee = employee;

        //return _mapper.Map<LeaveRequestDto>(leaveRequest);
        var response= _mapper.Map<LeaveRequestDto>(leaveRequest);
        response.EmployeeName = employee.FullName;
        return response;

    }

    public async Task<IEnumerable<LeaveRequestDto>> GetEmployeeLeaveAsync(int employeeId)
    {
        var employee = await _employeeRepository.GetByIdAsync(employeeId);
        if (employee == null)
            throw new InvalidOperationException("Employee not found");

        var leaveRequests = await _leaveRequestRepository.GetByEmployeeIdAsync(employeeId);

        return _mapper.Map<IEnumerable<LeaveRequestDto>>(leaveRequests);
    }
    public async Task<IEnumerable<LeaveRequestDto>> GetAllAsync(LeaveStatus? status, int? employeeId)
    {
        var leaveRequests = await _leaveRequestRepository.GetAllAsync(status, employeeId);
        if (leaveRequests == null || !leaveRequests.Any())
            return Enumerable.Empty<LeaveRequestDto>();

        return _mapper.Map<IEnumerable<LeaveRequestDto>>(leaveRequests);
    }
    public async Task<LeaveRequestDto> ApproveAsync(int id)
    {
        var leaveRequest = await _leaveRequestRepository.GetByIdAsync(id);
        if (leaveRequest == null)
            throw new InvalidOperationException("Leave request not found");

        if (leaveRequest.Status != LeaveStatus.Pending)
            throw new InvalidOperationException("Only pending leave requests can be approved");

        leaveRequest.Status = LeaveStatus.Approved;

        await _leaveRequestRepository.UpdateAsync(leaveRequest);


        var employee = await _employeeRepository.GetByIdAsync(leaveRequest.EmployeeId);
        leaveRequest.Employee = employee;
        return _mapper.Map<LeaveRequestDto>(leaveRequest);
    }

    public async Task<LeaveRequestDto> RejectAsync(int id)
    {
        var leaveRequest = await _leaveRequestRepository.GetByIdAsync(id);
        if (leaveRequest == null)
            throw new InvalidOperationException("Leave request not found");

        if (leaveRequest.Status != LeaveStatus.Pending)
            throw new InvalidOperationException("Only pending leave requests can be Rejected");

        leaveRequest.Status = LeaveStatus.Rejected;
        await _leaveRequestRepository.UpdateAsync(leaveRequest);

        var employee = await _employeeRepository.GetByIdAsync(leaveRequest.EmployeeId);
        leaveRequest.Employee = employee;
        return _mapper.Map<LeaveRequestDto>(leaveRequest);
    }
}
