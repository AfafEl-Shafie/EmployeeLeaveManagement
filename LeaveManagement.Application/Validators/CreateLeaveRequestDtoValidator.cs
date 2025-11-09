using FluentValidation;
using LeaveManagement.Application.DTOs;

namespace LeaveManagement.Application.Validators;

public class CreateLeaveRequestDtoValidator : AbstractValidator<CreateLeaveRequestDto>
{
    public CreateLeaveRequestDtoValidator()
    {
        _ = RuleFor(e => e.StartDate).NotEmpty().WithMessage("Start Date is required");

        _ = RuleFor(e => e.EndDate).NotEmpty().WithMessage("End Date is required")
            .GreaterThan(e => e.StartDate).WithMessage("End date must be after start date");

        _ = RuleFor(e => e.Reason).NotEmpty().WithMessage("Reason is required")
           .MaximumLength(500).WithMessage("Reason cannot exceed 500 characters");
    }
}
