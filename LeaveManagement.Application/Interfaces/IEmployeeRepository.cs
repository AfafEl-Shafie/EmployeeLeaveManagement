using LeaveManagement.Domain.Entities;

namespace LeaveManagement.Application.Interfaces;

public interface IEmployeeRepository
{
    Task<Employee?> GetByIdAsync(int id);
    Task<Employee?> GetByEmailAsync(string email);
    Task<Employee> AddAsync(Employee employee);
    Task<bool> EmailExistsAsync(string email);
}