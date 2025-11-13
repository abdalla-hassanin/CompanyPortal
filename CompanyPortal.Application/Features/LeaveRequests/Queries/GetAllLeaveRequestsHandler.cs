using System.Net;
using AutoMapper;
using CompanyPortal.Application.Common.Response;
using CompanyPortal.Infrastructure.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CompanyPortal.Application.Features.LeaveRequests.Queries;

public record GetAllLeaveRequestsQuery(
    string? EmployeeId = null,
    string? Status = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    int PageNumber = 1,
    int PageSize = 10
) : IRequest<ApiResponse<IEnumerable<LeaveRequestListDto>>>;

public class GetAllLeaveRequestsHandler(
    ApplicationDbContext context,
    IMapper mapper,
    ILogger<GetAllLeaveRequestsHandler> logger) : IRequestHandler<GetAllLeaveRequestsQuery, ApiResponse<IEnumerable<LeaveRequestListDto>>>
{
    public async Task<ApiResponse<IEnumerable<LeaveRequestListDto>>> Handle(GetAllLeaveRequestsQuery request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Getting all leave requests with filters: EmployeeId={EmployeeId}, Status={Status}, Page={PageNumber}",
            request.EmployeeId, request.Status, request.PageNumber);
        try
        {
            var query = context.LeaveRequests
                .Include(lr => lr.Employee)
                    .ThenInclude(e => e.Department)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(request.EmployeeId))
            {
                query = query.Where(lr => lr.EmployeeId == request.EmployeeId);
            }

            if (!string.IsNullOrWhiteSpace(request.Status))
            {
                query = query.Where(lr => lr.Status == request.Status);
            }

            if (request.StartDate.HasValue)
            {
                query = query.Where(lr => lr.StartDate >= request.StartDate.Value);
            }

            if (request.EndDate.HasValue)
            {
                query = query.Where(lr => lr.EndDate <= request.EndDate.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var currentPage = Math.Max(1, request.PageNumber);
            var pageSize = Math.Clamp(request.PageSize, 1, 100);

            var leaveRequests = await query
                .OrderByDescending(lr => lr.CreatedAt)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            var leaveRequestDtos = mapper.Map<List<LeaveRequestListDto>>(leaveRequests);

            var paginationMetadata = new PaginationMetadata
            {
                CurrentPage = currentPage,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                PageSize = pageSize,
                TotalCount = totalCount
            };

            logger.LogInformation("Retrieved {Count} leave requests", leaveRequests.Count);
            return ApiResponse<IEnumerable<LeaveRequestListDto>>.CreateResponse(
                HttpStatusCode.OK,
                leaveRequestDtos,
                "Leave requests retrieved successfully",
                pagination:paginationMetadata);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while getting all leave requests");
            throw;
        }
    }
}
