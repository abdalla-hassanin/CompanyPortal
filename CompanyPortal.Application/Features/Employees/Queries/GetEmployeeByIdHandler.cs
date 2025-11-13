using AutoMapper;
using CompanyPortal.Application.Common.Response;
using CompanyPortal.Infrastructure.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CompanyPortal.Application.Features.Employees.Queries;

public record GetEmployeeByIdQuery(string Id) : IRequest<ApiResponse<EmployeeDto>>;

public class GetEmployeeByIdHandler(
    ApplicationDbContext context,
    IMapper mapper,
    ILogger<GetEmployeeByIdHandler> logger) : IRequestHandler<GetEmployeeByIdQuery, ApiResponse<EmployeeDto>>
{
    public async Task<ApiResponse<EmployeeDto>> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Getting employee with ID {EmployeeId}", request.Id);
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

            logger.LogInformation("Retrieved employee with ID {EmployeeId}", request.Id);
            return ApiResponse<EmployeeDto>.Factory.Success(mapper.Map<EmployeeDto>(employee));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while getting employee with ID {EmployeeId}", request.Id);
            throw;
        }
    }
}
