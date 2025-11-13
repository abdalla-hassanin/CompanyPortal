using AutoMapper;
using CompanyPortal.Application.Common.Response;
using CompanyPortal.Infrastructure.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CompanyPortal.Application.Features.Departments.Queries;

public record GetDepartmentsDropdownQuery : IRequest<ApiResponse<List<DepartmentListDto>>>;

public class GetDepartmentsDropdownHandler(
    ApplicationDbContext context,
    IMapper mapper,
    ILogger<GetDepartmentsDropdownHandler> logger) : IRequestHandler<GetDepartmentsDropdownQuery, ApiResponse<List<DepartmentListDto>>>
{
    public async Task<ApiResponse<List<DepartmentListDto>>> Handle(GetDepartmentsDropdownQuery request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Getting all departments for dropdown");
        try
        {
            var departments = await context.Departments
                .OrderBy(d => d.Name)
                .ToListAsync(cancellationToken);

            var departmentDtos = mapper.Map<List<DepartmentListDto>>(departments);

            logger.LogInformation("Retrieved {Count} departments for dropdown", departments.Count);
            return ApiResponse<List<DepartmentListDto>>.Factory.Success(departmentDtos);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while getting departments for dropdown");
            throw;
        }
    }
}

