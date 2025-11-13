using System.Net;
using AutoMapper;
using CompanyPortal.Application.Common.Response;
using CompanyPortal.Infrastructure.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CompanyPortal.Application.Features.Employees.Queries;

public record GetAllEmployeesQuery(
    string? SearchTerm = null,
    string? DepartmentId = null,
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<ApiResponse<IEnumerable<EmployeeListDto>>>;

public class GetAllEmployeesHandler(
    ApplicationDbContext context,
    IMapper mapper,
    ILogger<GetAllEmployeesHandler> logger)
    : IRequestHandler<GetAllEmployeesQuery, ApiResponse<IEnumerable<EmployeeListDto>>>
{
    public async Task<ApiResponse<IEnumerable<EmployeeListDto>>> Handle(GetAllEmployeesQuery request,
        CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Getting all employees with filters: SearchTerm={SearchTerm}, DepartmentId={DepartmentId}, Page={PageNumber}, PageSize={PageSize}",
            request.SearchTerm, request.DepartmentId, request.PageNumber, request.PageSize);
        try
        {
            var query = context.Employees
                .Include(e => e.Department)
                .Include(e => e.Manager)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                query = query.Where(e =>
                    e.Name.Contains(request.SearchTerm) ||
                    e.Email.Contains(request.SearchTerm));
            }

            if (!string.IsNullOrWhiteSpace(request.DepartmentId))
            {
                query = query.Where(e => e.DepartmentId == request.DepartmentId);
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var currentPage = Math.Max(1, request.PageNumber);
            var pageSize = Math.Clamp(request.PageSize, 1, 100);

            var employees = await query
                .OrderBy(e => e.Name)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            var employeeDtos = mapper.Map<List<EmployeeListDto>>(employees);

            var paginationMetadata = new PaginationMetadata
            {
                CurrentPage = currentPage,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                PageSize = pageSize,
                TotalCount = totalCount
            };

            logger.LogInformation("Retrieved {Count} employees", employees.Count);
            return ApiResponse<IEnumerable<EmployeeListDto>>.CreateResponse(
                HttpStatusCode.OK,
                employeeDtos,
                "Employees retrieved successfully",
                pagination:paginationMetadata);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while getting all employees");
            throw;
        }
    }
}