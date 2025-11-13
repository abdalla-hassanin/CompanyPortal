using AutoMapper;
using CompanyPortal.Application.Common.Response;
using CompanyPortal.Infrastructure.Context;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CompanyPortal.Application.Features.Salaries.Commands;

public record UpdateSalaryCommand(
    string EmployeeId,
    decimal Amount
) : IRequest<ApiResponse<SalaryDto>>;

public class UpdateSalaryCommandValidator : AbstractValidator<UpdateSalaryCommand>
{
    public UpdateSalaryCommandValidator()
    {
        RuleFor(x => x.EmployeeId)
            .NotEmpty().WithMessage("Employee ID is required")
            .Length(26).WithMessage("Employee ID must be a valid ULID");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Salary amount must be greater than 0")
            .LessThanOrEqualTo(9999999999.99m).WithMessage("Salary amount is too large");
    }
}

public class UpdateSalaryHandler(
    ApplicationDbContext context,
    IMapper mapper,
    ILogger<UpdateSalaryHandler> logger) : IRequestHandler<UpdateSalaryCommand, ApiResponse<SalaryDto>>
{
    public async Task<ApiResponse<SalaryDto>> Handle(UpdateSalaryCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Updating salary for employee {EmployeeId}", request.EmployeeId);
        try
        {
            var salary = await context.Salaries
                .Include(s => s.Employee)
                    .ThenInclude(e => e.Department)
                .FirstOrDefaultAsync(s => s.EmployeeId == request.EmployeeId, cancellationToken);

            if (salary is null)
            {
                logger.LogWarning("Salary for employee {EmployeeId} not found", request.EmployeeId);
                return ApiResponse<SalaryDto>.Factory.NotFound("Salary not found");
            }

            // Log salary change
            var oldAmount = salary.Amount;
            salary.Amount = request.Amount;
            salary.LastUpdated = DateTime.UtcNow;

            await context.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Salary updated for employee {EmployeeId} from {OldAmount} to {NewAmount}", 
                request.EmployeeId, oldAmount, request.Amount);
            return ApiResponse<SalaryDto>.Factory.Success(mapper.Map<SalaryDto>(salary));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while updating salary for employee {EmployeeId}", request.EmployeeId);
            throw;
        }
    }
}
