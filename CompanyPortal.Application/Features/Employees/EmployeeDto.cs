namespace CompanyPortal.Application.Features.Employees;

public record EmployeeDto(
    string Id,
    string Name,
    string Email,
    string? ManagerId,
    string? ManagerName,
    string DepartmentId,
    string DepartmentName,
    decimal? SalaryAmount,
    DateTime? SalaryLastUpdated
);