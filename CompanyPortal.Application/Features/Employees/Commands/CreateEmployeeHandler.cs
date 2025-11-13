using AutoMapper;
using CompanyPortal.Application.Common.Response;
using CompanyPortal.Infrastructure.Context;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CompanyPortal.Application.Features.Employees.Commands;

public record CreateEmployeeCommand(
    string Name,
    string Email,
    string DepartmentId,
    string? ManagerId
) : IRequest<ApiResponse<EmployeeDto>>;

public class CreateEmployeeCommandValidator : AbstractValidator<CreateEmployeeCommand>
{
    public CreateEmployeeCommandValidator()
    {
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

public class CreateEmployeeHandler(
    ApplicationDbContext context,
    IMapper mapper,
    ILogger<CreateEmployeeHandler> logger) : IRequestHandler<CreateEmployeeCommand, ApiResponse<EmployeeDto>>
{
    public async Task<ApiResponse<EmployeeDto>> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Creating new employee: {EmployeeName}", request.Name);
        try
        {
            // Check if email already exists
            var emailExists = await context.Employees
                .AnyAsync(e => e.Email == request.Email, cancellationToken);
            
            if (emailExists)
            {
                logger.LogWarning("Email {Email} already exists", request.Email);
                return ApiResponse<EmployeeDto>.Factory.BadRequest("Email already exists");
            }

            // Validate department exists
            var departmentExists = await context.Departments
                .AnyAsync(d => d.Id == request.DepartmentId, cancellationToken);
            
            if (!departmentExists)
            {
                logger.LogWarning("Department {DepartmentId} not found", request.DepartmentId);
                return ApiResponse<EmployeeDto>.Factory.NotFound("Department not found");
            }

            // Validate manager exists if provided
            if (!string.IsNullOrEmpty(request.ManagerId))
            {
                var managerExists = await context.Employees
                    .AnyAsync(e => e.Id == request.ManagerId, cancellationToken);
                
                if (!managerExists)
                {
                    logger.LogWarning("Manager {ManagerId} not found", request.ManagerId);
                    return ApiResponse<EmployeeDto>.Factory.NotFound("Manager not found");
                }
            }

            var employee = mapper.Map<Domain.Entities.Employee>(request);
            
            context.Employees.Add(employee);
            await context.SaveChangesAsync(cancellationToken);

            // Load navigation properties
            await context.Entry(employee)
                .Reference(e => e.Department)
                .LoadAsync(cancellationToken);
            
            if (!string.IsNullOrEmpty(employee.ManagerId))
            {
                await context.Entry(employee)
                    .Reference(e => e.Manager)
                    .LoadAsync(cancellationToken);
            }

            logger.LogInformation("Employee created successfully with ID {EmployeeId}", employee.Id);
            return ApiResponse<EmployeeDto>.Factory.Created(mapper.Map<EmployeeDto>(employee));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while creating employee");
            throw;
        }
    }
}