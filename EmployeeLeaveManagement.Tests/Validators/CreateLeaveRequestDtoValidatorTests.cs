using LeaveManagement.Application.DTOs;
using LeaveManagement.Application.Validators;
using NUnit.Framework;

namespace EmployeeLeaveManagement.Tests.Validators
{
    [TestFixture]
    public class CreateLeaveRequestDtoValidatorTests
    {
        private CreateLeaveRequestDtoValidator _validator;

        [SetUp]
        public void Setup()
        {
            _validator = new CreateLeaveRequestDtoValidator();
        }

        [Test]
        public async Task Validate_ValidDto_PassesValidation()
        {
            var dto = new CreateLeaveRequestDto
            {
                StartDate = DateTime.Today.AddDays(1),
                EndDate = DateTime.Today.AddDays(5),
                Reason = "Vacation"
            };

            var result = await _validator.ValidateAsync(dto);

            Assert.That(result.IsValid, Is.True);
        }

        [Test]
        public async Task Validate_EndDateBeforeStartDate_FailsValidation()
        {
            var dto = new CreateLeaveRequestDto
            {
                StartDate = DateTime.Today.AddDays(5),
                EndDate = DateTime.Today.AddDays(1),
                Reason = "Vacation"
            };

            var result = await _validator.ValidateAsync(dto);

            Assert.That(result.IsValid, Is.False);
            Assert.That(result.Errors.Any(e => e.ErrorMessage.Contains("after start date")), Is.True);
        }

        [Test]
        public async Task Validate_EmptyReason_FailsValidation()
        {
            var dto = new CreateLeaveRequestDto
            {
                StartDate = DateTime.Today.AddDays(1),
                EndDate = DateTime.Today.AddDays(5),
                Reason = ""
            };

            var result = await _validator.ValidateAsync(dto);

            Assert.That(result.IsValid, Is.False);
            Assert.That(result.Errors.Any(e => e.ErrorMessage.Contains("required")), Is.True);
        }
    }
}