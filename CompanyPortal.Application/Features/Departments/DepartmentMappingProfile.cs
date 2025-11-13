using AutoMapper;
using CompanyPortal.Application.Features.Departments.Commands;

namespace CompanyPortal.Application.Features.Departments;

public class DepartmentMappingProfile : Profile
{
    public DepartmentMappingProfile()
    {
        CreateMap<Domain.Entities.Department, DepartmentDto>()
            .ForMember(dest => dest.EmployeeCount, opt => opt.MapFrom(src => src.Employees.Count));

        CreateMap<Domain.Entities.Department, DepartmentListDto>();

        CreateMap<CreateDepartmentCommand, Domain.Entities.Department>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(_ => Ulid.NewUlid().ToString()));

        CreateMap<UpdateDepartmentCommand, Domain.Entities.Department>();
    }
}