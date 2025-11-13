using AutoMapper;
using CompanyPortal.Application.Common.Response;
using CompanyPortal.Infrastructure.Context;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CompanyPortal.Application.Features.Departments.Commands;
public record UpdateDepartmentCommand(
    string Id,
    string Name
) : IRequest<ApiResponse<DepartmentDto>>;

public class UpdateDepartmentCommandValidator : AbstractValidator<UpdateDepartmentCommand>
{
    public UpdateDepartmentCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Department ID is required")
            .Length(26).WithMessage("Department ID must be a valid ULID");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Department name is required")
            .MaximumLength(200).WithMessage("Department name must not exceed 200 characters");
    }
}

public class UpdateDepartmentHandler(
    ApplicationDbContext context,
    IMapper mapper,
    ILogger<UpdateDepartmentHandler> logger) : IRequestHandler<UpdateDepartmentCommand, ApiResponse<DepartmentDto>>
{
    public async Task<ApiResponse<DepartmentDto>> Handle(UpdateDepartmentCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Updating department with ID {DepartmentId}", request.Id);
        try
        {
            var department = await context.Departments
                .Include(d => d.Employees)
                .FirstOrDefaultAsync(d => d.Id == request.Id, cancellationToken);

            if (department is null)
            {
                logger.LogWarning("Department with ID {DepartmentId} not found", request.Id);
                return ApiResponse<DepartmentDto>.Factory.NotFound("Department not found");
            }

            // Check if new name already exists
            if (department.Name != request.Name)
            {
                var nameExists = await context.Departments
                    .AnyAsync(d => d.Name == request.Name && d.Id != request.Id, cancellationToken);

                if (nameExists)
                {
                    logger.LogWarning("Department name {DepartmentName} already exists", request.Name);
                    return ApiResponse<DepartmentDto>.Factory.BadRequest("Department name already exists");
                }
            }

            mapper.Map(request, department);
            await context.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Department updated successfully with ID {DepartmentId}", department.Id);
            return ApiResponse<DepartmentDto>.Factory.Success(mapper.Map<DepartmentDto>(department));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while updating department with ID {DepartmentId}", request.Id);
            throw;
        }
    }
}
