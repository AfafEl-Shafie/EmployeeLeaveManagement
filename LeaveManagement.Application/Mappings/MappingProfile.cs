using AutoMapper;
using LeaveManagement.Application.DTOs;
using LeaveManagement.Domain.Entities;

namespace LeaveManagement.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<LeaveRequest, LeaveRequestDto>()
        .ForMember(dest => dest.EmployeeName,
         opt => opt.MapFrom(src => src.Employee.FullName));

        CreateMap<RegisterDto, Employee>()
        .ForMember(dest => dest.Password, opt => opt.Ignore());
    }
}
