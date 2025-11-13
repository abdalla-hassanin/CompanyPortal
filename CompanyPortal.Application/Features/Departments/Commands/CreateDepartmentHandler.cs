using AutoMapper;
using CompanyPortal.Application.Common.Response;
using CompanyPortal.Infrastructure.Context;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CompanyPortal.Application.Features.Departments.Commands;

public record CreateDepartmentCommand(string Name) : IRequest<ApiResponse<DepartmentDto>>;

public class CreateDepartmentCommandValidator : AbstractValidator<CreateDepartmentCommand>
{
    public CreateDepartmentCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Department name is required")
            .MaximumLength(200).WithMessage("Department name must not exceed 200 characters");
    }
}

public class CreateDepartmentHandler(
    ApplicationDbContext context,
    IMapper mapper,
    ILogger<CreateDepartmentHandler> logger) : IRequestHandler<CreateDepartmentCommand, ApiResponse<DepartmentDto>>
{
    public async Task<ApiResponse<DepartmentDto>> Handle(CreateDepartmentCommand request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Creating new department: {DepartmentName}", request.Name);
        try
        {
            // Check if department name already exists
            var departmentExists = await context.Departments
                .AnyAsync(d => d.Name == request.Name, cancellationToken);

            if (departmentExists)
            {
                logger.LogWarning("Department name {DepartmentName} already exists", request.Name);
                return ApiResponse<DepartmentDto>.Factory.BadRequest("Department name already exists");
            }

            var department = mapper.Map<Domain.Entities.Department>(request);

            context.Departments.Add(department);
            await context.SaveChangesAsync(cancellationToken);

            logger.LogInformation("Department created successfully with ID {DepartmentId}", department.Id);
            return ApiResponse<DepartmentDto>.Factory.Created(mapper.Map<DepartmentDto>(department));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error occurred while creating department");
            throw;
        }
    }
}
