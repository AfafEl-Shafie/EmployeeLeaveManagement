using FluentValidation;
using LeaveManagement.Application.Interfaces;
using LeaveManagement.Application.Mappings;
using LeaveManagement.Application.Services;
using LeaveManagement.Application.Validators;
using Microsoft.Extensions.DependencyInjection;

namespace LeaveManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ILeaveRequestService, LeaveService>();
        services.AddValidatorsFromAssemblyContaining<RegisterDtoValidator>();

        services.AddAutoMapper(typeof(MappingProfile)); 

        return services;
    }
}
