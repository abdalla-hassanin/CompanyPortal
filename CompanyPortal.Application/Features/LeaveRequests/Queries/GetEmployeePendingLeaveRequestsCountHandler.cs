using CompanyPortal.Application.Common.Response;
using CompanyPortal.Infrastructure.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CompanyPortal.Application.Features.LeaveRequests.Queries;

public record GetEmployeePendingLeaveRequestsCountQuery(string EmployeeId) : IRequest<ApiResponse<int>>;

public class GetEmployeePendingLeaveRequestsCountHandler(
    ApplicationDbContext context,
    ILogger<GetEmployeePendingLeaveRequestsCountHandler> logger) : IRequestHandler<GetEmployeePendingLeaveRequestsCountQuery, ApiResponse<int>>
{
    public async Task<ApiResponse<int>> Handle(GetEmployeePendingLeaveRequestsCountQuery request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Getting pending leave requests count for employee {EmployeeId}", request.EmployeeId);
        try
        {
            var count = await context.LeaveRequests
                .CountAsync(lr => lr.EmployeeId == request.EmployeeId && lr.Status == "Pending", cancellationToken);

            logger.LogInformation("Employee {EmployeeId} has {Count} pending leave requests", request.EmployeeId, count);
            return ApiResponse<int>.Factory.Success(count);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while getting pending leave requests count for employee {EmployeeId}", request.EmployeeId);
            throw;
        }
    }
}