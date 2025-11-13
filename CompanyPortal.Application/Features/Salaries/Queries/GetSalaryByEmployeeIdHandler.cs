using AutoMapper;
using CompanyPortal.Application.Common.Response;
using CompanyPortal.Infrastructure.Context;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CompanyPortal.Application.Features.Salaries.Queries;

public record GetSalaryByEmployeeIdQuery(string EmployeeId) : IRequest<ApiResponse<SalaryDto>>;

public class GetSalaryByEmployeeIdHandler(
    ApplicationDbContext context,
    IMapper mapper,
    ILogger<GetSalaryByEmployeeIdHandler> logger) : IRequestHandler<GetSalaryByEmployeeIdQuery, ApiResponse<SalaryDto>>
{
    public async Task<ApiResponse<SalaryDto>> Handle(GetSalaryByEmployeeIdQuery request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Getting salary for employee {EmployeeId}", request.EmployeeId);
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

            logger.LogInformation("Retrieved salary for employee {EmployeeId}", request.EmployeeId);
            return ApiResponse<SalaryDto>.Factory.Success(mapper.Map<SalaryDto>(salary));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while getting salary for employee {EmployeeId}", request.EmployeeId);
            throw;
        }
    }
}
