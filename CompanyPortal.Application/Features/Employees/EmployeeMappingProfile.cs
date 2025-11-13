using AutoMapper;
using CompanyPortal.Application.Features.Employees.Commands;

namespace CompanyPortal.Application.Features.Employees;

public class EmployeeMappingProfile : Profile
{
    public EmployeeMappingProfile()
    {
        CreateMap<Domain.Entities.Employee, EmployeeDto>()
            .ForMember(dest => dest.ManagerName, opt => opt.MapFrom(src => src.Manager != null ? src.Manager.Name : null))
            .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.Name))
            .ForMember(dest => dest.SalaryAmount, opt => opt.MapFrom(src => src.Salary != null ? src.Salary.Amount : (decimal?)null))
            .ForMember(dest => dest.SalaryLastUpdated, opt => opt.MapFrom(src => src.Salary != null ? src.Salary.LastUpdated : (DateTime?)null));

        CreateMap<Domain.Entities.Employee, EmployeeListDto>()
            .ForMember(dest => dest.ManagerName, opt => opt.MapFrom(src => src.Manager != null ? src.Manager.Name : null))
            .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.Name));

        CreateMap<CreateEmployeeCommand, Domain.Entities.Employee>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Ulid.NewUlid().ToString()));

        CreateMap<UpdateEmployeeCommand, Domain.Entities.Employee>();
    }
}