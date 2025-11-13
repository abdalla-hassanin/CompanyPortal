using AutoMapper;
using CompanyPortal.Application.Features.Salaries.Commands;

namespace CompanyPortal.Application.Features.Salaries;

public class SalaryMappingProfile : Profile
{
    public SalaryMappingProfile()
    {
        CreateMap<Domain.Entities.Salary, SalaryDto>()
            .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.Employee.Name))
            .ForMember(dest => dest.EmployeeEmail, opt => opt.MapFrom(src => src.Employee.Email))
            .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Employee.Department.Name));

        CreateMap<CreateSalaryCommand, Domain.Entities.Salary>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Ulid.NewUlid().ToString()))
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(_ => DateTime.UtcNow));

        CreateMap<UpdateSalaryCommand, Domain.Entities.Salary>()
            .ForMember(dest => dest.LastUpdated, opt => opt.MapFrom(_ => DateTime.UtcNow));
    }
}