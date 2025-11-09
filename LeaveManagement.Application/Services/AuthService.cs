using LeaveManagement.Application.DTOs;
using LeaveManagement.Application.Interfaces;
using LeaveManagement.Domain.Entities;

namespace LeaveManagement.Application.Services;

public class AuthService : IAuthService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public AuthService(IEmployeeRepository employeeRepository, IJwtTokenGenerator jwtTokenGenerator)
    {
        _employeeRepository = employeeRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
    }
    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        if (await _employeeRepository.EmailExistsAsync(dto.Email))
            throw new InvalidOperationException("Email already exists");

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

        var empolyee = new Employee
        {
            FullName = dto.FullName,
            Email = dto.Email,
            Password = passwordHash,
            Department = dto.Department,
            Role = dto.Role
        };

        empolyee = await _employeeRepository.AddAsync(empolyee);
        var token = _jwtTokenGenerator.GenerateToken(empolyee);

        return new AuthResponseDto
        {
            Token = token,
            FullName = empolyee.FullName,
            Email = empolyee.Email,
            Role = empolyee.Role.ToString()
        };

    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var employee = await _employeeRepository.GetByEmailAsync(dto.Email);

        if (employee == null)
            throw new UnauthorizedAccessException("Invalid email or password");

        if (!BCrypt.Net.BCrypt.Verify(dto.Password, employee.Password))
            throw new UnauthorizedAccessException("Invalid email or password");

        var token = _jwtTokenGenerator.GenerateToken(employee);

        return new AuthResponseDto
        {
            Token = token,
            Email = employee.Email,
            FullName = employee.FullName,
            Role = employee.Role.ToString()
        };

    }


}