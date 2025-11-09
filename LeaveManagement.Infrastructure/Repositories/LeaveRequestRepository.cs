using LeaveManagement.Application.Interfaces;
using LeaveManagement.Domain.Entities;
using LeaveManagement.Domain.Entities.Enums;
using LeaveManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagement.Infrastructure.Repositories;

class LeaveRequestRepository : ILeaveRequestRepository
{
    private readonly AppDbContext _context;

    public LeaveRequestRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<LeaveRequest?> GetByIdAsync(int id)
    {
        return await _context.LeaveRequests
            .Include(e => e.Employee)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<IEnumerable<LeaveRequest>> GetByEmployeeIdAsync(int employeeId)
    {
        return await _context.LeaveRequests
             .Include(e => e.Employee)
             .Where(e => e.EmployeeId == employeeId)
             .OrderByDescending(e => e.CreatedAt)
             .ToListAsync();
    }

    public async Task<IEnumerable<LeaveRequest>> GetAllAsync(LeaveStatus? status = null, int? emplyeeId = null)
    {
        var query = _context.LeaveRequests.Include(e => e.Employee).AsQueryable();

        if (status.HasValue)
            query = query.Where(e => e.Status == status.Value);

        if (emplyeeId.HasValue)
            query = query.Where(e => e.EmployeeId == emplyeeId.Value);

        return await query.OrderByDescending(e => e.CreatedAt).ToListAsync();
    }

    public async Task<LeaveRequest> AddAsync(LeaveRequest leaveRequest)
    {
        _context.LeaveRequests.Add(leaveRequest);
        await _context.SaveChangesAsync();
        return leaveRequest;
    }

    public async Task UpdateAsync(LeaveRequest leaveRequest)
    {
        _context.LeaveRequests.Update(leaveRequest);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> HasOverlappingLeaveAsync(int employeeId, DateTime startDate, DateTime endDate, int? excludeLeaveId = null)
    {
        var leaveRequest = _context.LeaveRequests
            .Where(e => e.EmployeeId == employeeId
        && e.Status != LeaveStatus.Rejected
        && e.StartDate <= endDate && e.EndDate >= startDate);

        if (excludeLeaveId.HasValue)
            leaveRequest = leaveRequest.Where(e => e.Id != excludeLeaveId);

        return await leaveRequest.AnyAsync();
    }

}
