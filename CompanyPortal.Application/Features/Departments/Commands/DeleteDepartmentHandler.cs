using CompanyPortal.Application.Common.Response;
using CompanyPortal.Infrastructure.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CompanyPortal.Application.Features.Departments.Commands;

public record DeleteDepartmentCommand(string Id) : IRequest<ApiResponse<bool>>;

public class DeleteDepartmentHandler(
    ApplicationDbContext context,
    ILogger<DeleteDepartmentHandler> logger) : IRequestHandler<DeleteDepartmentCommand, ApiResponse<bool>>
{
    public async Task<ApiResponse<bool>> Handle(DeleteDepartmentCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Deleting department with ID {DepartmentId}", request.Id);
        try
        {
            var department = await context.Departments
                .Include(d => d.Employees)
                .FirstOrDefaultAsync(d => d.Id == request.Id, cancellationToken);

            if (department is null)
            {
                logger.LogWarning("Department with ID {DepartmentId} not found", request.Id);
                return ApiResponse<bool>.Factory.NotFound("Department not found");
            }

            // Check if department has employees
            if (department.Employees.Any())
            {
                logger.LogWarning("Cannot delete department {DepartmentId} with employees", request.Id);
                return ApiResponse<bool>.Factory.BadRequest("Cannot delete department with employees");
            }

            context.Departments.Remove(department);
            await context.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Department deleted successfully with ID {DepartmentId}", department.Id);
            return ApiResponse<bool>.Factory.Success(true);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while deleting department with ID {DepartmentId}", request.Id);
            throw;
        }
    }
}

