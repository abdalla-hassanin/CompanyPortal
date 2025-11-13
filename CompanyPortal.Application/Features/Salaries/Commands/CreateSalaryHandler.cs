using AutoMapper;
using CompanyPortal.Application.Common.Response;
using CompanyPortal.Infrastructure.Context;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CompanyPortal.Application.Features.Salaries.Commands;

public record CreateSalaryCommand(
    string EmployeeId,
    decimal Amount
) : IRequest<ApiResponse<SalaryDto>>;

public class CreateSalaryCommandValidator : AbstractValidator<CreateSalaryCommand>
{
    public CreateSalaryCommandValidator()
    {
        RuleFor(x => x.EmployeeId)
            .NotEmpty().WithMessage("Employee ID is required")
            .Length(26).WithMessage("Employee ID must be a valid ULID");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Salary amount must be greater than 0")
            .LessThanOrEqualTo(9999999999.99m).WithMessage("Salary amount is too large");
    }
}

public class CreateSalaryHandler(
    ApplicationDbContext context,
    IMapper mapper,
    ILogger<CreateSalaryHandler> logger) : IRequestHandler<CreateSalaryCommand, ApiResponse<SalaryDto>>
{
    public async Task<ApiResponse<SalaryDto>> Handle(CreateSalaryCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Creating salary for employee {EmployeeId}", request.EmployeeId);
        try
        {
            // Check if employee exists
            var employee = await context.Employees
                .Include(e => e.Department)
                .Include(e => e.Salary)
                .FirstOrDefaultAsync(e => e.Id == request.EmployeeId, cancellationToken);

            if (employee is null)
            {
                logger.LogWarning("Employee with ID {EmployeeId} not found", request.EmployeeId);
                return ApiResponse<SalaryDto>.Factory.NotFound("Employee not found");
            }

            // Check if employee already has a salary
            if (employee.Salary is not null)
            {
                logger.LogWarning("Employee {EmployeeId} already has a salary", request.EmployeeId);
                return ApiResponse<SalaryDto>.Factory.BadRequest("Employee already has a salary. Use update instead.");
            }

            var salary = mapper.Map<Domain.Entities.Salary>(request);

            context.Salaries.Add(salary);
            await context.SaveChangesAsync(cancellationToken);

            // Load navigation properties
            await context.Entry(salary)
                .Reference(s => s.Employee)
                .LoadAsync(cancellationToken);
            
            await context.Entry(salary.Employee)
                .Reference(e => e.Department)
                .LoadAsync(cancellationToken);

            logger.LogInformation("Salary created successfully for employee {EmployeeId}", request.EmployeeId);
            return ApiResponse<SalaryDto>.Factory.Created(mapper.Map<SalaryDto>(salary));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while creating salary for employee {EmployeeId}", request.EmployeeId);
            throw;
        }
    }
}
