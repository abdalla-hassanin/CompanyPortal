using AutoMapper;
using CompanyPortal.Application.Common.Response;
using CompanyPortal.Infrastructure.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CompanyPortal.Application.Features.LeaveRequests.Queries;

public record GetLeaveRequestByIdQuery(string Id) : IRequest<ApiResponse<LeaveRequestDto>>;

public class GetLeaveRequestByIdHandler(
    ApplicationDbContext context,
    IMapper mapper,
    ILogger<GetLeaveRequestByIdHandler> logger) : IRequestHandler<GetLeaveRequestByIdQuery, ApiResponse<LeaveRequestDto>>
{
    public async Task<ApiResponse<LeaveRequestDto>> Handle(GetLeaveRequestByIdQuery request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Getting leave request with ID {LeaveRequestId}", request.Id);
        try
        {
            var leaveRequest = await context.LeaveRequests
                .Include(lr => lr.Employee)
                .ThenInclude(e => e.Department)
                .FirstOrDefaultAsync(lr => lr.Id == request.Id, cancellationToken);

            if (leaveRequest is null)
            {
                logger.LogWarning("Leave request with ID {LeaveRequestId} not found", request.Id);
                return ApiResponse<LeaveRequestDto>.Factory.NotFound("Leave request not found");
            }

            logger.LogInformation("Retrieved leave request with ID {LeaveRequestId}", request.Id);
            return ApiResponse<LeaveRequestDto>.Factory.Success(mapper.Map<LeaveRequestDto>(leaveRequest));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while getting leave request with ID {LeaveRequestId}", request.Id);
            throw;
        }
    }
}