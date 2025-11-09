using LeaveManagement.Application.DTOs;
using LeaveManagement.Application.Interfaces;
using LeaveManagement.Application.Services;
using LeaveManagement.Domain.Entities;
using LeaveManagement.Domain.Entities.Enums;
using Moq;
using NUnit.Framework;
using System.Data;

namespace EmployeeLeaveManagement.Tests.Services
{
    [TestFixture]
    public class AuthServiceTests
    {
        private Mock<IEmployeeRepository> _employeeRepositoryMock;
        private Mock<IJwtTokenGenerator> _tokenGeneratorMock;
        private AuthService _authService;

        [SetUp]
        public void Setup()
        {
            _employeeRepositoryMock = new Mock<IEmployeeRepository>();
            _tokenGeneratorMock = new Mock<IJwtTokenGenerator>();
            _authService = new AuthService(_employeeRepositoryMock.Object, _tokenGeneratorMock.Object);
        }

        [Test]
        public async Task Register_NewUser_ReturnsAuthResponse()
        {
            var registerDto = new RegisterDto
            {
                FullName = "Afaf Ahmed",
                Email = "afaf@gmail.com",
                Password = "password123",
                Department = "SE",
                Role = UserRole.Employee
            };

            _employeeRepositoryMock.Setup(x => x.EmailExistsAsync(registerDto.Email))
                .ReturnsAsync(false);
            _employeeRepositoryMock.Setup(x => x.AddAsync(It.IsAny<Employee>()))
                .ReturnsAsync((Employee e) => { e.Id = 1; return e; });
            _tokenGeneratorMock.Setup(x => x.GenerateToken(It.IsAny<Employee>()))
                .Returns("test_token");

            var result = await _authService.RegisterAsync(registerDto);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Email, Is.EqualTo(registerDto.Email));
            Assert.That(result.Token, Is.EqualTo("test_token"));
        }

        [Test]
        public void Register_ExistingEmail_ThrowsException()
        {
            var registerDto = new RegisterDto
            {
                Email = "existing@example.com",
                Password = "password123"
            };

            _employeeRepositoryMock.Setup(x => x.EmailExistsAsync(registerDto.Email))
                .ReturnsAsync(true);

            var ex = Assert.ThrowsAsync<InvalidOperationException>(
                async () => await _authService.RegisterAsync(registerDto));
            Assert.That(ex.Message, Does.Contain("already exists"));
        }

        [Test]
        public async Task Login_ValidCredentials_ReturnsAuthResponse()
        {
            var password = "password123";
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(password);
            var employee = new Employee
            {
                Id = 1,
                Email = "afaf@gmail.com",
                Password = passwordHash,
                FullName = "Afaf Ahmed",
                Role = UserRole.Employee
            };

            var loginDto = new LoginDto
            {
                Email = employee.Email,
                Password = password
            };

            _employeeRepositoryMock.Setup(x => x.GetByEmailAsync(loginDto.Email))
                .ReturnsAsync(employee);
            _tokenGeneratorMock.Setup(x => x.GenerateToken(employee))
                .Returns("test_token");

            var result = await _authService.LoginAsync(loginDto);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Email, Is.EqualTo(employee.Email));
            Assert.That(result.Token, Is.EqualTo("test_token"));
        }

        [Test]
        public void Login_InvalidPassword_ThrowsUnauthorizedException()
        {
            var employee = new Employee
            {
                Email = "afaf@gmail.com",
                Password = BCrypt.Net.BCrypt.HashPassword("correctpassword")
            };

            var loginDto = new LoginDto
            {
                Email = employee.Email,
                Password = "wrongpassword"
            };

            _employeeRepositoryMock.Setup(x => x.GetByEmailAsync(loginDto.Email))
                .ReturnsAsync(employee);

            Assert.ThrowsAsync<UnauthorizedAccessException>(
                async () => await _authService.LoginAsync(loginDto));
        }
    }
}