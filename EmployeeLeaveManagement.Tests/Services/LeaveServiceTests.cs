using AutoMapper;
using LeaveManagement.Application.DTOs;
using LeaveManagement.Application.Interfaces;
using LeaveManagement.Application.Services;
using LeaveManagement.Domain.Entities;
using LeaveManagement.Domain.Entities.Enums;
using Moq;
using NUnit.Framework;

namespace EmployeeLeaveManagement.Tests.Services
{
    [TestFixture]
    public class LeaveServiceTests
    {
        private Mock<ILeaveRequestRepository> _leaveRequestRepositoryMock;
        private Mock<IEmployeeRepository> _employeeRepositoryMock;
        private Mock<IMapper> _mapperMock;
        private LeaveService _leaveService;

        [SetUp]
        public void Setup()
        {
            _leaveRequestRepositoryMock = new Mock<ILeaveRequestRepository>();
            _employeeRepositoryMock = new Mock<IEmployeeRepository>();
            _mapperMock = new Mock<IMapper>();
            _leaveService = new LeaveService( _employeeRepositoryMock.Object, _leaveRequestRepositoryMock.Object, _mapperMock.Object);
        }

        [Test]
        public async Task CreateLeaveRequest_ValidRequest_ReturnsLeaveRequestDto()
        {
            var employeeId = 1;
            var employee = new Employee
            {
                Id = employeeId,
                FullName = "Afaf Ahmed",
                Email = "afaf@gmail.com",
                Department = "SE",
                Role = UserRole.Employee
            };

            var dto = new CreateLeaveRequestDto
            {
                StartDate = DateTime.Today.AddDays(1),
                EndDate = DateTime.Today.AddDays(5),
                Reason = "Vacation"
            };

            _employeeRepositoryMock.Setup(x => x.GetByIdAsync(employeeId))
                .ReturnsAsync(employee);
            _leaveRequestRepositoryMock.Setup(x => x.HasOverlappingLeaveAsync(employeeId, dto.StartDate, dto.EndDate, null))
                .ReturnsAsync(false);
            _leaveRequestRepositoryMock.Setup(x => x.AddAsync(It.IsAny<LeaveRequest>()))
                .ReturnsAsync((LeaveRequest lr) => { lr.Id = 1; return lr; });

            var result = await _leaveService.CreateAsync(employeeId, dto);


            Assert.That(result, Is.Not.Null);
            Assert.That(result.EmployeeId, Is.EqualTo(employeeId));
            Assert.That(result.Status, Is.EqualTo(LeaveStatus.Pending));
        }

        [Test]
        public void CreateLeaveRequest_OverlappingLeave_ThrowsException()
        {
            var employeeId = 1;
            var employee = new Employee { Id = employeeId, FullName = "Afaf Ahmed", Department = "SE" };
            var dto = new CreateLeaveRequestDto
            {
                StartDate = DateTime.Today.AddDays(1),
                EndDate = DateTime.Today.AddDays(5),
                Reason = "Vacation"
            };

            _employeeRepositoryMock.Setup(x => x.GetByIdAsync(employeeId)).ReturnsAsync(employee);
            _leaveRequestRepositoryMock.Setup(x => x.HasOverlappingLeaveAsync(employeeId, dto.StartDate, dto.EndDate, null))
                .ReturnsAsync(true);

            var ex = Assert.ThrowsAsync<InvalidOperationException>(
                async () => await _leaveService.CreateAsync(employeeId, dto));
            Assert.That(ex.Message, Does.Contain("overlapping"));
        }

        [Test]
        public async Task ApproveLeaveRequest_PendingRequest_ChangesStatusToApproved()
        {
            var leaveId = 1;
            var employee = new Employee { Id = 1, FullName = "Afaf Ahmed", Department = "SE" };
            var leaveRequest = new LeaveRequest
            {
                Id = leaveId,
                EmployeeId = 1,
                Status = LeaveStatus.Pending,
                StartDate = DateTime.Today.AddDays(1),
                EndDate = DateTime.Today.AddDays(5),
                Reason = "Vacation"
            };

            _leaveRequestRepositoryMock.Setup(x => x.GetByIdAsync(leaveId)).ReturnsAsync(leaveRequest);
            _employeeRepositoryMock.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(employee);

            var result = await _leaveService.ApproveAsync(leaveId);

            Assert.That(result.Status, Is.EqualTo(LeaveStatus.Approved));
            _leaveRequestRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<LeaveRequest>()), Times.Once);
        }
    }
}