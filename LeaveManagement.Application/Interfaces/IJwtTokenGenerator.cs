using LeaveManagement.Domain.Entities;

namespace LeaveManagement.Application.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(Employee employee);
}
