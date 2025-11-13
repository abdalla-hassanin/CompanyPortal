using CompanyPortal.Application.Common.Response;
using CompanyPortal.Infrastructure.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CompanyPortal.Application.Features.Salaries.Commands;

public record DeleteSalaryCommand(string EmployeeId) : IRequest<ApiResponse<bool>>;

public class DeleteSalaryHandler(
    ApplicationDbContext context,
    ILogger<DeleteSalaryHandler> logger) : IRequestHandler<DeleteSalaryCommand, ApiResponse<bool>>
{
    public async Task<ApiResponse<bool>> Handle(DeleteSalaryCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Deleting salary for employee {EmployeeId}", request.EmployeeId);
        try
        {
            var salary = await context.Salaries
                .FirstOrDefaultAsync(s => s.EmployeeId == request.EmployeeId, cancellationToken);

            if (salary is null)
            {
                logger.LogWarning("Salary for employee {EmployeeId} not found", request.EmployeeId);
                return ApiResponse<bool>.Factory.NotFound("Salary not found");
            }

            context.Salaries.Remove(salary);
            await context.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Salary deleted successfully for employee {EmployeeId}", request.EmployeeId);
            return ApiResponse<bool>.Factory.Success(true);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while deleting salary for employee {EmployeeId}", request.EmployeeId);
            throw;
        }
    }
}
