using System.Net;
using AutoMapper;
using CompanyPortal.Application.Common.Response;
using CompanyPortal.Infrastructure.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CompanyPortal.Application.Features.Departments.Queries;

public record GetAllDepartmentsQuery(
    string? SearchTerm = null,
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<ApiResponse<IEnumerable<DepartmentDto>>>;

public class GetAllDepartmentsHandler(
    ApplicationDbContext context,
    IMapper mapper,
    ILogger<GetAllDepartmentsHandler> logger) : IRequestHandler<GetAllDepartmentsQuery, ApiResponse<IEnumerable<DepartmentDto>>>
{
    public async Task<ApiResponse<IEnumerable<DepartmentDto>>> Handle(GetAllDepartmentsQuery request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Getting all departments with filters: SearchTerm={SearchTerm}, Page={PageNumber}, PageSize={PageSize}",
            request.SearchTerm, request.PageNumber, request.PageSize);
        try
        {
            var query = context.Departments
                .Include(d => d.Employees)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                query = query.Where(d => d.Name.Contains(request.SearchTerm));
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var currentPage = Math.Max(1, request.PageNumber);
            var pageSize = Math.Clamp(request.PageSize, 1, 100);

            var departments = await query
                .OrderBy(d => d.Name)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            var departmentDtos = mapper.Map<List<DepartmentDto>>(departments);

            var paginationMetadata = new PaginationMetadata
            {
                CurrentPage = currentPage,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                PageSize = pageSize,
                TotalCount = totalCount
            };

            logger.LogInformation("Retrieved {Count} departments", departments.Count);
            return ApiResponse<IEnumerable<DepartmentDto>>.CreateResponse(
                HttpStatusCode.OK,
                departmentDtos,
                "Departments retrieved successfully",
                pagination:paginationMetadata);

        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while getting all departments");
            throw;
        }
    }
}

