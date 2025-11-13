namespace CompanyPortal.Application.Features.Employees;

public record EmployeeListDto(
    string Id,
    string Name,
    string Email,
    string DepartmentName,
    string? ManagerName
);
