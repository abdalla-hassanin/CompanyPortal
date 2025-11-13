using AutoMapper;
using CompanyPortal.Application.Common.Response;
using CompanyPortal.Infrastructure.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CompanyPortal.Application.Features.Departments.Queries;

public record GetDepartmentByIdQuery(string Id) : IRequest<ApiResponse<DepartmentDto>>;

public class GetDepartmentByIdHandler(
    ApplicationDbContext context,
    IMapper mapper,
    ILogger<GetDepartmentByIdHandler> logger) : IRequestHandler<GetDepartmentByIdQuery, ApiResponse<DepartmentDto>>
{
    public async Task<ApiResponse<DepartmentDto>> Handle(GetDepartmentByIdQuery request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Getting department with ID {DepartmentId}", request.Id);
        try
        {
            var department = await context.Departments
                .Include(d => d.Employees)
                .FirstOrDefaultAsync(d => d.Id == request.Id, cancellationToken);

            if (department is null)
            {
                logger.LogWarning("Department with ID {DepartmentId} not found", request.Id);
                return ApiResponse<DepartmentDto>.Factory.NotFound("Department not found");
            }

            logger.LogInformation("Retrieved department with ID {DepartmentId}", request.Id);
            return ApiResponse<DepartmentDto>.Factory.Success(mapper.Map<DepartmentDto>(department));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while getting department with ID {DepartmentId}", request.Id);
            throw;
        }
    }
}
