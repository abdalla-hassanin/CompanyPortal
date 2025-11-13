using System.Net;
using AutoMapper;
using CompanyPortal.Application.Common.Response;
using CompanyPortal.Infrastructure.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CompanyPortal.Application.Features.Salaries.Queries;

public record GetAllSalariesQuery(
    string? SearchTerm = null,
    string? DepartmentId = null,
    decimal? MinAmount = null,
    decimal? MaxAmount = null,
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<ApiResponse<IEnumerable<SalaryDto>>>;

public class GetAllSalariesHandler(
    ApplicationDbContext context,
    IMapper mapper,
    ILogger<GetAllSalariesHandler> logger) : IRequestHandler<GetAllSalariesQuery, ApiResponse<IEnumerable<SalaryDto>>>
{
    public async Task<ApiResponse<IEnumerable<SalaryDto>>> Handle(GetAllSalariesQuery request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Getting all salaries with filters: SearchTerm={SearchTerm}, DepartmentId={DepartmentId}, Page={PageNumber}",
            request.SearchTerm, request.DepartmentId, request.PageNumber);
        try
        {
            var query = context.Salaries
                .Include(s => s.Employee)
                    .ThenInclude(e => e.Department)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                query = query.Where(s =>
                    s.Employee.Name.Contains(request.SearchTerm) ||
                    s.Employee.Email.Contains(request.SearchTerm));
            }

            if (!string.IsNullOrWhiteSpace(request.DepartmentId))
            {
                query = query.Where(s => s.Employee.DepartmentId == request.DepartmentId);
            }

            if (request.MinAmount.HasValue)
            {
                query = query.Where(s => s.Amount >= request.MinAmount.Value);
            }

            if (request.MaxAmount.HasValue)
            {
                query = query.Where(s => s.Amount <= request.MaxAmount.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var currentPage = Math.Max(1, request.PageNumber);
            var pageSize = Math.Clamp(request.PageSize, 1, 100);

            var salaries = await query
                .OrderByDescending(s => s.Amount)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            var salaryDtos = mapper.Map<List<SalaryDto>>(salaries);

            var paginationMetadata = new PaginationMetadata
            {
                CurrentPage = currentPage,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                PageSize = pageSize,
                TotalCount = totalCount
            };

            logger.LogInformation("Retrieved {Count} salaries", salaries.Count);
            return ApiResponse<IEnumerable<SalaryDto>>.CreateResponse(
                HttpStatusCode.OK,
                salaryDtos,
                "Salaries retrieved successfully",
                pagination:paginationMetadata);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while getting all salaries");
            throw;
        }
    }
}
