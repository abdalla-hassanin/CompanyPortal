using CompanyPortal.Application.Common.Response;
using CompanyPortal.Infrastructure.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CompanyPortal.Application.Features.LeaveRequests.Commands;

public record DeleteLeaveRequestCommand(string Id) : IRequest<ApiResponse<bool>>;

public class DeleteLeaveRequestHandler(
    ApplicationDbContext context,
    ILogger<DeleteLeaveRequestHandler> logger) : IRequestHandler<DeleteLeaveRequestCommand, ApiResponse<bool>>
{
    public async Task<ApiResponse<bool>> Handle(DeleteLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Deleting leave request with ID {LeaveRequestId}", request.Id);
        try
        {
            var leaveRequest = await context.LeaveRequests
                .FirstOrDefaultAsync(lr => lr.Id == request.Id, cancellationToken);

            if (leaveRequest is null)
            {
                logger.LogWarning("Leave request with ID {LeaveRequestId} not found", request.Id);
                return ApiResponse<bool>.Factory.NotFound("Leave request not found");
            }

            // Can only delete pending requests
            if (leaveRequest.Status != "Pending")
            {
                logger.LogWarning("Cannot delete leave request {LeaveRequestId} that is not pending", request.Id);
                return ApiResponse<bool>.Factory.BadRequest("Can only delete pending leave requests");
            }

            context.LeaveRequests.Remove(leaveRequest);
            await context.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Leave request deleted successfully with ID {LeaveRequestId}", leaveRequest.Id);
            return ApiResponse<bool>.Factory.Success(true);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while deleting leave request with ID {LeaveRequestId}", request.Id);
            throw;
        }
    }
}

