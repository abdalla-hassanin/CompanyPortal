using AutoMapper;
using CompanyPortal.Application.Common.Response;
using CompanyPortal.Infrastructure.Context;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CompanyPortal.Application.Features.LeaveRequests.Commands;

public record CreateLeaveRequestCommand(
    string EmployeeId,
    DateTime StartDate,
    DateTime EndDate,
    string? Reason
) : IRequest<ApiResponse<LeaveRequestDto>>;

public class CreateLeaveRequestCommandValidator : AbstractValidator<CreateLeaveRequestCommand>
{
    public CreateLeaveRequestCommandValidator()
    {
        RuleFor(x => x.EmployeeId)
            .NotEmpty().WithMessage("Employee ID is required")
            .Length(26).WithMessage("Employee ID must be a valid ULID");

        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("Start date is required")
            .GreaterThanOrEqualTo(DateTime.UtcNow.Date).WithMessage("Start date cannot be in the past");

        RuleFor(x => x.EndDate)
            .NotEmpty().WithMessage("End date is required")
            .GreaterThanOrEqualTo(x => x.StartDate).WithMessage("End date must be after or equal to start date");

        RuleFor(x => x.Reason)
            .MaximumLength(1000).WithMessage("Reason must not exceed 1000 characters");
    }
}

public class CreateLeaveRequestHandler(
    ApplicationDbContext context,
    IMapper mapper,
    ILogger<CreateLeaveRequestHandler> logger) : IRequestHandler<CreateLeaveRequestCommand, ApiResponse<LeaveRequestDto>>
{
    public async Task<ApiResponse<LeaveRequestDto>> Handle(CreateLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Creating leave request for employee {EmployeeId}", request.EmployeeId);
        try
        {
            // Check if employee exists
            var employee = await context.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.Id == request.EmployeeId, cancellationToken);

            if (employee is null)
            {
                logger.LogWarning("Employee with ID {EmployeeId} not found", request.EmployeeId);
                return ApiResponse<LeaveRequestDto>.Factory.NotFound("Employee not found");
            }

            // Business Rule: Check for pending requests limit (max 3)
            var pendingCount = await context.LeaveRequests
                .CountAsync(lr => lr.EmployeeId == request.EmployeeId && lr.Status == "Pending", cancellationToken);

            if (pendingCount >= 3)
            {
                logger.LogWarning("Employee {EmployeeId} has reached the limit of 3 pending leave requests", request.EmployeeId);
                return ApiResponse<LeaveRequestDto>.Factory.BadRequest("Cannot submit more than 3 pending leave requests");
            }

            // Business Rule: Check for overlapping dates
            var hasOverlap = await context.LeaveRequests
                .AnyAsync(lr => 
                    lr.EmployeeId == request.EmployeeId &&
                    lr.Status != "Rejected" &&
                    ((lr.StartDate <= request.EndDate && lr.EndDate >= request.StartDate)),
                    cancellationToken);

            if (hasOverlap)
            {
                logger.LogWarning("Leave request for employee {EmployeeId} has overlapping dates", request.EmployeeId);
                return ApiResponse<LeaveRequestDto>.Factory.BadRequest("Leave request dates overlap with existing request");
            }

            var leaveRequest = mapper.Map<Domain.Entities.LeaveRequest>(request);

            context.LeaveRequests.Add(leaveRequest);
            await context.SaveChangesAsync(cancellationToken);

            // Load navigation properties
            await context.Entry(leaveRequest)
                .Reference(lr => lr.Employee)
                .LoadAsync(cancellationToken);
            
            await context.Entry(leaveRequest.Employee)
                .Reference(e => e.Department)
                .LoadAsync(cancellationToken);

            logger.LogInformation("Leave request created successfully with ID {LeaveRequestId}", leaveRequest.Id);
            return ApiResponse<LeaveRequestDto>.Factory.Created(mapper.Map<LeaveRequestDto>(leaveRequest));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while creating leave request for employee {EmployeeId}", request.EmployeeId);
            throw;
        }
    }
}
