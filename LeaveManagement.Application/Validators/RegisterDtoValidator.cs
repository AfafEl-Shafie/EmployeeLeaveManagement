using FluentValidation;
using LeaveManagement.Application.DTOs;

namespace LeaveManagement.Application.Validators;

public class RegisterDtoValidator : AbstractValidator<RegisterDto>
{
    public RegisterDtoValidator()
    {
        _ = RuleFor(e => e.FullName).NotEmpty().WithMessage("Full name is required")
            .MaximumLength(100).WithMessage("Full name cannot exceed 100 characters");

        _ = RuleFor(e => e.Password).NotEmpty().WithMessage("Password is required")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters");

        _ = RuleFor(e => e.Email).NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format");

        _ = RuleFor(e => e.Department).NotEmpty().WithMessage("Department is required")
            .MaximumLength(50).WithMessage("Department cannot exceed 50 characters");

        _ = RuleFor(e => e.Role).IsInEnum().WithMessage("Invalid role");
    }
}