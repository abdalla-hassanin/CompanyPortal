using AutoMapper;
using CompanyPortal.Application.Common.Response;
using CompanyPortal.Infrastructure.Context;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CompanyPortal.Application.Features.Employees.Commands;

public record UpdateEmployeeCommand(
    string Id,
    string Name,
    string Email,
    string DepartmentId,
    string? ManagerId
) : IRequest<ApiResponse<EmployeeDto>>;

public class UpdateEmployeeCommandValidator : AbstractValidator<UpdateEmployeeCommand>
{
    public UpdateEmployeeCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Employee ID is required")
            .Length(26).WithMessage("Employee ID must be a valid ULID");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(200).WithMessage("Name must not exceed 200 characters");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format")
            .MaximumLength(256).WithMessage("Email must not exceed 256 characters");

        RuleFor(x => x.DepartmentId)
            .NotEmpty().WithMessage("Department is required")
            .Length(26).WithMessage("Department ID must be a valid ULID");

        RuleFor(x => x.ManagerId)
            .Length(26).When(x => !string.IsNullOrEmpty(x.ManagerId))
            .WithMessage("Manager ID must be a valid ULID");
    }
}

public class UpdateEmployeeHandler(
    ApplicationDbContext context,
    IMapper mapper,
    ILogger<UpdateEmployeeHandler> logger) : IRequestHandler<UpdateEmployeeCommand, ApiResponse<EmployeeDto>>
{
    public async Task<ApiResponse<EmployeeDto>> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Updating employee with ID {EmployeeId}", request.Id);
        try
        {
            var employee = await context.Employees
                .Include(e => e.Department)
                .Include(e => e.Manager)
                .Include(e => e.Salary)
                .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);

            if (employee is null)
            {
                logger.LogWarning("Employee with ID {EmployeeId} not found", request.Id);
                return ApiResponse<EmployeeDto>.Factory.NotFound("Employee not found");
            }

            // Check if email is being changed and if it already exists
            if (employee.Email != request.Email)
            {
                var emailExists = await context.Employees
                    .AnyAsync(e => e.Email == request.Email && e.Id != request.Id, cancellationToken);
                
                if (emailExists)
                {
                    logger.LogWarning("Email {Email} already exists", request.Email);
                    return ApiResponse<EmployeeDto>.Factory.BadRequest("Email already exists");
                }
            }

            // Validate department exists
            var departmentExists = await context.Departments
                .AnyAsync(d => d.Id == request.DepartmentId, cancellationToken);
            
            if (!departmentExists)
            {
                logger.LogWarning("Department {DepartmentId} not found", request.DepartmentId);
                return ApiResponse<EmployeeDto>.Factory.NotFound("Department not found");
            }

            // Validate manager exists and prevent self-assignment
            if (!string.IsNullOrEmpty(request.ManagerId))
            {
                if (request.ManagerId == request.Id)
                {
                    logger.LogWarning("Employee cannot be their own manager");
                    return ApiResponse<EmployeeDto>.Factory.BadRequest("Employee cannot be their own manager");
                }

                var managerExists = await context.Employees
                    .AnyAsync(e => e.Id == request.ManagerId, cancellationToken);
                
                if (!managerExists)
                {
                    logger.LogWarning("Manager {ManagerId} not found", request.ManagerId);
                    return ApiResponse<EmployeeDto>.Factory.NotFound("Manager not found");
                }
            }

            mapper.Map(request, employee);
            await context.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Employee updated successfully with ID {EmployeeId}", employee.Id);
            return ApiResponse<EmployeeDto>.Factory.Success(mapper.Map<EmployeeDto>(employee));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while updating employee with ID {EmployeeId}", request.Id);
            throw;
        }
    }
}
