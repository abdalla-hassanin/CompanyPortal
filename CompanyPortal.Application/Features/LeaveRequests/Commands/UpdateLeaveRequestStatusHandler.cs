using AutoMapper;
using CompanyPortal.Application.Common.Response;
using CompanyPortal.Infrastructure.Context;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CompanyPortal.Application.Features.LeaveRequests.Commands;

public record UpdateLeaveRequestStatusCommand(
    string Id,
    string Status // Approved or Rejected
) : IRequest<ApiResponse<LeaveRequestDto>>;

public class UpdateLeaveRequestStatusCommandValidator : AbstractValidator<UpdateLeaveRequestStatusCommand>
{
    public UpdateLeaveRequestStatusCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Leave request ID is required")
            .Length(26).WithMessage("Leave request ID must be a valid ULID");

        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Status is required")
            .Must(status => status == "Approved" || status == "Rejected")
            .WithMessage("Status must be either 'Approved' or 'Rejected'");
    }
}

public class UpdateLeaveRequestStatusHandler(
    ApplicationDbContext context,
    IMapper mapper,
    ILogger<UpdateLeaveRequestStatusHandler> logger) : IRequestHandler<UpdateLeaveRequestStatusCommand, ApiResponse<LeaveRequestDto>>
{
    public async Task<ApiResponse<LeaveRequestDto>> Handle(UpdateLeaveRequestStatusCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Updating leave request {LeaveRequestId} status to {Status}", request.Id, request.Status);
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

            // Can only update pending requests
            if (leaveRequest.Status != "Pending")
            {
                logger.LogWarning("Cannot update leave request {LeaveRequestId} that is not pending", request.Id);
                return ApiResponse<LeaveRequestDto>.Factory.BadRequest("Can only update pending leave requests");
            }

            leaveRequest.Status = request.Status;
            await context.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Leave request {LeaveRequestId} status updated to {Status}", request.Id, request.Status);
            return ApiResponse<LeaveRequestDto>.Factory.Success(mapper.Map<LeaveRequestDto>(leaveRequest));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while updating leave request {LeaveRequestId}", request.Id);
            throw;
        }
    }
}