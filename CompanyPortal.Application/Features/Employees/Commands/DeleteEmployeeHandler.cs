using CompanyPortal.Application.Common.Response;
using CompanyPortal.Infrastructure.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CompanyPortal.Application.Features.Employees.Commands;

public record DeleteEmployeeCommand(string Id) : IRequest<ApiResponse<bool>>;

public class DeleteEmployeeHandler(
    ApplicationDbContext context,
    ILogger<DeleteEmployeeHandler> logger) : IRequestHandler<DeleteEmployeeCommand, ApiResponse<bool>>
{
    public async Task<ApiResponse<bool>> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Deleting employee with ID {EmployeeId}", request.Id);
        try
        {
            var employee = await context.Employees
                .Include(e => e.Subordinates)
                .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);

            if (employee is null)
            {
                logger.LogWarning("Employee with ID {EmployeeId} not found", request.Id);
                return ApiResponse<bool>.Factory.NotFound("Employee not found");
            }

            // Check if employee is a manager
            if (employee.Subordinates.Any())
            {
                logger.LogWarning("Cannot delete employee {EmployeeId} who is managing other employees", request.Id);
                return ApiResponse<bool>.Factory.BadRequest("Cannot delete employee who is managing other employees");
            }

            context.Employees.Remove(employee);
            await context.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Employee deleted successfully with ID {EmployeeId}", employee.Id);
            return ApiResponse<bool>.Factory.Success(true);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while deleting employee with ID {EmployeeId}", request.Id);
            throw;
        }
    }
}
